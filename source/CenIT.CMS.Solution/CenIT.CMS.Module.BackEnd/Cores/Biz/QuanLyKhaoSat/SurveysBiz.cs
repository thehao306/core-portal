using CenIT.CMS.Module.BackEnd.Cores.Models.QuanLyKhaoSat;
using System.Collections.Generic;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanLyKhaoSat
{
    public class SurveysBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string tu_Surveys_Get = "tu_Surveys_Get";
        private const string tu_Surveys_GetByID = "tu_Surveys_GetByID";
        private const string tu_Surveys_Delete = "tu_Surveys_Delete";
        private const string tu_Survey_Save = "tu_Survey_Save";
        private const string tu_Surveys_GetAll = "tu_Surveys_GetAll";
        private const string tu_Surveys_GetToday = "tu_Surveys_GetToday";
        private const string tu_Surveys_Vote = "tu_Surveys_Vote";
        private List<SurveyModel> Get(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<SurveyModel>(tu_Surveys_Get,
                DATA_PROVIDER_NAME,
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

        public List<SurveyModel> GetList(out int total, BaseSearchModel search = null)
        {
            var list = Get(out total, search);
            return list;
        }

        public int Save(SurveyModel model, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(tu_Survey_Save
                , DATA_PROVIDER_NAME,
                model.SurveyID,
                model.Question,
                model.ViewOrder,
                model.OptionType,
                username,
                model.StartDate,
                model.EndDate,
                model.IsPublishAll
                );

            return result.GetValueOrDefault(0);
        }
        private SurveyModel LoadDetail(int ID)
        {
            var data =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<SurveyModel>(tu_Surveys_GetByID, DATA_PROVIDER_NAME,
                    ID);
            return data;
        }

        public SurveyModel GetById(int ID)
        {
            var result = LoadDetail(ID);
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool Delete(SurveyModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(tu_Surveys_Delete, DATA_PROVIDER_NAME, model.SurveyID);
            return result > 0;
        }
        //get all survey 
        public List<SurveyModel> GetAll(out int total)
        {
            var dataHeader =
                AppProcessor.ProcedureProvider.ExecuteTypedList<SurveyModel>(tu_Surveys_GetAll, DATA_PROVIDER_NAME);
            total = 0;
            if (dataHeader != null && dataHeader.Count > 0)
                total = int.Parse(dataHeader.First()?.TotalRow.ToString() ?? "0");
            return dataHeader;
        }
        // lấy khảo sát chưa hết hạn 
        public List<SurveyModel> GetToday(out int total)
        {
            var dataHeader =
                AppProcessor.ProcedureProvider.ExecuteTypedList<SurveyModel>(tu_Surveys_GetToday, DATA_PROVIDER_NAME);
            total = 0;
            if (dataHeader != null && dataHeader.Count > 0)
                total = int.Parse(dataHeader.First()?.TotalRow.ToString() ?? "0");
            return dataHeader;
        }
        // vote khao sat 
        public int Vote(int ID)
        {
            var data =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<SurveyModel>(tu_Surveys_Vote, DATA_PROVIDER_NAME,
                    ID);
            return 1;
        }

    }
}