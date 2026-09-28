using CenIT.CMS.Module.BackEnd.Cores.Models.Question;
using System;
using System.Collections.Generic;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.Question
{
    public class QA_QuestionsBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string QA_Questions_Get =     "QA_Question_Get";
        private const string QA_Questions_GetById = "QA_Question_GetById";
        private const string QA_Questions_Save =    "QA_Question_Save";
        private const string QA_Questions_Delete =  "QA_Question_Delete";
        
        /// <summary>
        /// Lấy toàn bộ danh sách thông báo theo giá trị lọc
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public List<QA_QuestionsModel> LoadList(out int total, QA_QuestionsSearchModel model, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var data = AppProcessor.ProcedureProvider.ExecuteTypedList<QA_QuestionsModel>(QA_Questions_Get,
                DATA_PROVIDER_NAME,
                model.LanguageKey,
                model.Show,
                model.TuKhoa,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (data != null && data.Count > 0)
                total = int.Parse(data.First()?.TotalRow.ToString() ?? "0");
            return data;
        }

        public List<QA_QuestionsModel> GetFE(string lang)
        { 
            int total = 0;
            return LoadList(out total, new QA_QuestionsSearchModel
            {
                Show = 1,
                LanguageKey = lang,
            }, null);
        }


        /// <summary>
        /// Lấy thông tin chi tiết thông báo theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        private QA_QuestionsModel LoadDetail(Guid id)
        {
            var data =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<QA_QuestionsModel>(QA_Questions_GetById, DATA_PROVIDER_NAME,
                    id);
            return data;
        }

        // Lấy thông tin chi tiết thông báo theo id
        public QA_QuestionsModel GetById(Guid id)
        {
            var tacGia = LoadDetail(id);
            return tacGia;
        }
        
        /// <summary>
        /// Lưu thông tin thông báo
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public int Save(QA_QuestionsModel model, string Username)
        {
            var id = AppProcessor.ProcedureProvider.Execute(QA_Questions_Save,
                DATA_PROVIDER_NAME,
                model.QuestionId,
                model.QuestionCateId,
                model.Title,
                model.Contents,
                model.AnswerContents,
                model.Show,
                model.LanguageKey,
                Username
            );
            return id.GetValueOrDefault(0);
        }

        /// <summary>
        /// Xóa thông báo
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public bool Delete(QA_QuestionsModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(QA_Questions_Delete, DATA_PROVIDER_NAME, model.QuestionId);
            return result == 1;
        }
    }
}