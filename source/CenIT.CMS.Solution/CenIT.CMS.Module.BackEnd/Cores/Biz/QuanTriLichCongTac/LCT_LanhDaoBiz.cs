using CenIT.CMS.Module.BackEnd.Cores.Models;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz
{
    public class LCT_LanhDaoBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";

        public List<LCT_LanhDao> GetSearch(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<LCT_LanhDao>("LCT_LanhDao_GetSearch", DATA_PROVIDER_NAME,
                        search.Search,
                        search.Order,
                        search.OrderDir,
                        search.StartIndex,
                        search.PageSize
            );
            total = 0;
            if (list != null && list.Count > 0) total = list.FirstOrDefault().TotalRow.Value;
            return list;
        }

        public List<LCT_LanhDao> GetList(bool HienThi = true)
        {
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<LCT_LanhDao>("LCT_LanhDao_GetList", DATA_PROVIDER_NAME,
                        HienThi
            );
            return list;
        }

        public LCT_LanhDao GetById(int id)
        {
            var obj = AppProcessor.ProcedureProvider.ExecuteScalarObject<LCT_LanhDao>("LCT_LanhDao_GetById", DATA_PROVIDER_NAME,
                        id);
            return obj;
        }

        public int Save(LCT_LanhDao model)
        {
            var result = AppProcessor.ProcedureProvider.Execute("LCT_LanhDao_Save", DATA_PROVIDER_NAME,
                            model.LanhDaoId,
                            model.Ten,
                            model.HienThi
                            );
            return result.GetValueOrDefault(0);
        }

        public int Delete(LCT_LanhDao model)
        {
            var result = AppProcessor.ProcedureProvider.Execute("LCT_LanhDao_Delete", DATA_PROVIDER_NAME,
                            model.LanhDaoId);
            return result.GetValueOrDefault(0);
        }

    }
}