using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using TiSun;
using TSFramework.Plugable.Extensions;
using TSFramework.Plugable.Interfaces;
using TSFramework.Plugable.Models;

namespace Plugable.SQLStoreProcedure
{
    public class SQLStoreProcedure : IStoreProcedure
    {
        private const string PROCEDURE_QUERY = @"SELECT p.name        AS ProcedureName,
                                               p2.PARAMETER_NAME     AS ParameterName,
                                               p2.DATA_TYPE          AS DataType,
                                               p2.NUMERIC_PRECISION  AS NumberPrecision,
                                               p2.NUMERIC_SCALE      AS NumberScale
                                       FROM   sys.procedures AS p
                                               LEFT OUTER JOIN INFORMATION_SCHEMA.PARAMETERS AS p2
                                                    ON  p.name = p2.SPECIFIC_NAME
                                       WHERE p.name IS NOT NULL 
                                       ORDER BY p2.ORDINAL_POSITION";

        public SQLStoreProcedure()
        {
            MappingProcedure = new Dictionary<string, string>();
            SPProvider = null;
            ProviderName = null;
            SchemaName = null;
        }

        public SQLStoreProcedure(string providerName, Dictionary<string, string> mappingSp, string schemaName = "dbo")
        {
            MappingProcedure = mappingSp;
            SPProvider = DataService.GetInstance(providerName);
            ProviderName = providerName;
            SchemaName = schemaName;
        }

        private readonly object _procLock = new object();
        private Dictionary<string, string> MappingProcedure { get; set; }

        private Dictionary<string, ProcedureModel> DicProcedures { get; set; }
        public Type ProviderType => typeof(SqlDataProvider);
        public DataProvider SPProvider { get; set; }
        public string SchemaName { get; set; }
        public string ProviderName { get; set; }

        public Dictionary<string, ProcedureModel> ListProcedures
        {
            get
            {
                if (DicProcedures != null && DicProcedures.Count > 0)
                    return DicProcedures;

                lock (_procLock)
                {
                    if (DicProcedures == null || DicProcedures.Count == 0)
                    {
                        var loaded = GetProcedures();
                        if (loaded != null && loaded.Count > 0)
                        {
                            DicProcedures = loaded;
                        }
                    }
                    return DicProcedures ?? new Dictionary<string, ProcedureModel>();
                }
            }
        }

        public IStoreProcedure Instance(string providerName, Dictionary<string, string> mappingSp,
            string schemaName = "dbo")
        {
            return new SQLStoreProcedure
            {
                ProviderName = providerName,
                MappingProcedure = mappingSp,
                SPProvider = DataService.GetInstance(providerName),
                SchemaName = schemaName
            };
        }

        public Dictionary<string, ProcedureModel> GetProcedures()
        {
            try
            {
                var qCommand = new QueryCommand(PROCEDURE_QUERY, ProviderName);
                var dtSPs = new DataTable();
                using (var spReader = SPProvider.GetReader(qCommand))
                {
                    dtSPs.Load(spReader);
                }

                var lstProcedures = dtSPs.AsEnumerable()
                    .GroupBy(row => row.Field<string>("ProcedureName"))
                    .ToDictionary(
                        g => g.Key.ToString(),
                        g => new ProcedureModel
                        {
                            Name = g.Key.ToString(),
                            Params = g.Select(p => new ProcedureParamModel
                            {
                                Name = p.Field<string>("ParameterName"),
                                DataType = SPProvider.GetDbType(p.Field<string>("DataType")),
                                NumberPrecision = p.Field<byte?>("NumberPrecision"),
                                NumberScale = p.Field<int?>("NumberScale")
                            }).ToList()
                        });

                return lstProcedures;
            }
            catch
            {
                return new Dictionary<string, ProcedureModel>();
            }
        }

        public ProcedureModel GetProcedureInfoByName(string spName)
        {
            if (string.IsNullOrEmpty(spName) || ListProcedures == null) return null;
            return ListProcedures.ContainsKey(spName) ? ListProcedures[spName] : null;
        }

        public DataTable ExecuteProcedureDataTable(string spName, params object[] parameters)
        {
            try
            {
                var sp = InitStoreProcedure(spName, parameters);
                if (sp == null) return new DataTable();
                var dtSPs = new DataTable();
                using (var spReader = sp.Provider.GetReader(sp.Command))
                {
                    dtSPs.Load(spReader);
                }
                return dtSPs;
            }
            catch
            {
                return new DataTable();
            }
        }

        public int? ExecuteProcedure(string spName, params object[] parameters)
        {
            try
            {
                var sp = InitStoreProcedure(spName, parameters);
                if (sp == null) return -1;
                sp.Execute();
                var outputSp = sp.OutputValues != null && sp.OutputValues.Count > 0 ? (int?)sp.OutputValues[0] : -1;
                return outputSp ?? -1;
            }
            catch
            {
                return -1;
            }
        }

        public List<T> ExecuteQueryTypedList<T>(string sQuery) where T : new()
        {
            try
            {
                var cmd = new QueryCommand(sQuery, ProviderName);
                var ds = SPProvider.GetDataSet(cmd);
                var dataQuery = ds != null && ds.Tables.Count > 0 ? ds.Tables[0] : null;
                if (dataQuery == null) return new List<T>();
                var lstObject = dataQuery.ToList<T>();
                return lstObject ?? new List<T>();
            }
            catch
            {
                return new List<T>();
            }
        }

        public object ExecuteQueryScalar<T>(string sQuery)
        {
            try
            {
                var cmd = new QueryCommand(sQuery, ProviderName);
                var lstObject = SPProvider.ExecuteScalar(cmd);
                return lstObject;
            }
            catch
            {
                return default(T);
            }
        }

        public object ExecuteProcedureScalar(string spName, params object[] parameters)
        {
            try
            {
                var sp = InitStoreProcedure(spName, parameters);
                return sp?.ExecuteScalar();
            }
            catch
            {
                return null;
            }
        }

        public object ExecuteProcedureScalar<T>(string spName, params object[] parameters)
        {
            try
            {
                var sp = InitStoreProcedure(spName, parameters);
                if (sp == null) return default(T);
                return (T)sp.ExecuteScalar<T>();
            }
            catch
            {
                return default(T);
            }
        }

        public List<T> ExecuteProcedureTypedList<T>(string spName, params object[] parameters) where T : new()
        {
            try
            {
                var sp = InitStoreProcedure(spName, parameters);
                return sp != null ? (sp.ExecuteTypedList<T>() ?? new List<T>()) : new List<T>();
            }
            catch
            {
                return new List<T>();
            }
        }

        private StoredProcedure InitStoreProcedure(string keySpName, params object[] parameters)
        {
            if (MappingProcedure == null || string.IsNullOrEmpty(keySpName) || !MappingProcedure.ContainsKey(keySpName))
                return null;
            var spName = MappingProcedure[keySpName];
            if (string.IsNullOrEmpty(spName)) return null;
            if (ListProcedures == null || !ListProcedures.ContainsKey(spName)) return null;
            var spInfo = ListProcedures[spName];
            if (spInfo == null) return null;
            var sp = new StoredProcedure(spName, SPProvider);
            if (parameters == null) return sp;
            var pIdx = 0;
            spInfo.Params?.ForEach(p =>
            {
                if (pIdx >= parameters.Length) return;
                if (!string.IsNullOrEmpty(p.Name))
                {
                    sp.Command.AddParameter(p.Name, parameters[pIdx], p.DataType, p.NumberScale, p.NumberPrecision);
                }
                pIdx++;
            });
            sp.Command.AddReturnParameter();
            return sp;
        }
    }
}
