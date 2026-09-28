using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyKhaoSat;
using System.Collections.Generic;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanLyKhaoSat
{
    public class SurveyOptionsBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string tu_SurveyOptions_Get = "tu_SurveyOptions_Get";
        private const string tu_OptionSurvey_GetbyID = "tu_OptionSurvey_GetbyID";
        private const string tu_SurveyOptions_Delete = "tu_SurveyOptions_Delete";
        private const string tu_SurveyOption_Save = "tu_SurveyOption_Save";
        private const string tu_SurveyOptions_GetbyID = "tu_SurveyOptions_GetbyID";
        private List<SurveyOptionsModel> Get(out int total,int id, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<SurveyOptionsModel>(tu_SurveyOptions_Get,
                DATA_PROVIDER_NAME,
                id,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (list != null && list.Count > 0)
                total = int.Parse(list.First()?.TotalRow.ToString() ?? "0");
            return list;
        }

        public List<SurveyOptionsModel> GetList(out int total,int id, BaseSearchModel search = null)
        {
            var list = Get(out total,id, search);
            return list;
        }
        public List<SurveyOptionsModel> GetOptionsByIdSurvey(out int total,int IdSurvey)
        {
            var ListOptions = AppProcessor.ProcedureProvider.ExecuteTypedList<SurveyOptionsModel>(tu_SurveyOptions_GetbyID, DATA_PROVIDER_NAME, IdSurvey);
            total = 0;
            if (ListOptions != null && ListOptions.Count > 0)
                total = int.Parse(ListOptions.First()?.TotalRow.ToString() ?? "0");
            return ListOptions;
        }

        public int Save(SurveyOptionsModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(tu_SurveyOption_Save
                , DATA_PROVIDER_NAME,
                model.SurveyOptionID,
                model.SurveyID,
                model.OptionName,
                model.ViewOrder,
                model.IsCorrect
                );

            return result.GetValueOrDefault(0);
        }
        private SurveyOptionsModel LoadDetail(int ID)
        {
            var data =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<SurveyOptionsModel>(tu_OptionSurvey_GetbyID, DATA_PROVIDER_NAME,
                    ID);
            return data;
        }

        public SurveyOptionsModel GetById(int ID)
        {
            var result = LoadDetail(ID);
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool Delete(SurveyOptionsModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(tu_SurveyOptions_Delete, DATA_PROVIDER_NAME, model.SurveyOptionID);
            return result > 0;
        }
    }
}