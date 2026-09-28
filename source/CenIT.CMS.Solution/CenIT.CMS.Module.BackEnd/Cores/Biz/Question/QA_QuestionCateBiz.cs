using CenIT.CMS.Module.BackEnd.Cores.Models.Question;
using System;
using System.Collections.Generic;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.Question
{
    public class QA_QuestionCateBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private const string QA_QuestionCate_Get =     "QA_QuestionCate_Get";
        private const string QA_QuestionCate_GetById = "QA_QuestionCate_GetByID";
        private const string QA_QuestionCate_Save =    "QA_QuestionCate_Save";
        private const string QA_QuestionCate_Delete =  "QA_QuestionCate_Delete";
        
        /// <summary>
        /// Lấy toàn bộ danh sách thông báo theo giá trị lọc
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public List<QA_QuestionCateModel> LoadList(out int total, QA_QuestionCateModel model, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var data = AppProcessor.ProcedureProvider.ExecuteTypedList<QA_QuestionCateModel>(QA_QuestionCate_Get,
                DATA_PROVIDER_NAME,
                model.LanguageKey,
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

        public List<QA_QuestionCateModel> GetAll(string lang)
        { 
            int total = 0;
            return LoadList(out total, new QA_QuestionCateModel
            {
                LanguageKey = lang,
            }, null);
        }


        /// <summary>
        /// Lấy thông tin chi tiết thông báo theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        private QA_QuestionCateModel LoadDetail(int id)
        {
            var data =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<QA_QuestionCateModel>(QA_QuestionCate_GetById, DATA_PROVIDER_NAME,
                    id);
            return data;
        }

        // Lấy thông tin chi tiết thông báo theo id
        public QA_QuestionCateModel GetById(int id)
        {
            var tacGia = LoadDetail(id);
            return tacGia;
        }
        
        /// <summary>
        /// Lưu thông tin thông báo
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public int Save(QA_QuestionCateModel model, string Username)
        {
            var id = AppProcessor.ProcedureProvider.Execute(QA_QuestionCate_Save,
                DATA_PROVIDER_NAME,
                model.QuestionCateId,
                model.QuestionCateName,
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
        public bool Delete(QA_QuestionCateModel model, string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(QA_QuestionCate_Delete, DATA_PROVIDER_NAME, model.QuestionCateId, username);
            return result == 1;
        }
    }
}