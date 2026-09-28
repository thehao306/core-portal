using System.Collections.Generic;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Models.ManagerHTML;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.ManagerHTML
{
    public class ManagerHTMLBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _htmlGet = "TU_Module_HTML_Get";
        private readonly string _htmlGetByID = "TU_Module_HTML_GetByID";
        private readonly string _htmlSave = "TU_Module_HTML_Save";
        private readonly string _htmlDelete = "TU_Module_HTML_Delete";
        private readonly string _htmlGetByKey = "TU_Module_HTML_GetByKey";
        private readonly string _htmlGetAllKey = "TU_Module_HTML_GetAllKey";

        /// <summary>
        /// Lấy toàn bộ danh sách nội dung HTML theo giá trị lọc
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        private List<ManagerHTMLModel> LoadList(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var dataHTML = AppProcessor.ProcedureProvider.ExecuteTypedList<ManagerHTMLModel>(_htmlGet,
                DATA_PROVIDER_NAME,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (dataHTML != null && dataHTML.Count > 0)
                total = int.Parse(dataHTML.First()?.TotalRow.ToString() ?? "0");
            return dataHTML;
        }

        /// <summary>
        /// Lấy thông tin chi tiết nội dung HTML theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>

        private ManagerHTMLModel LoadDetail(int htmlId)
        {
            var dataHTML =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<ManagerHTMLModel>(_htmlGetByID, DATA_PROVIDER_NAME,
                    htmlId);
            return dataHTML;
        }

        // Lấy toàn bộ danh sách nội dung HTML 
        public List<ManagerHTMLModel> GetList(out int total, BaseSearchModel search = null)
        {
            var listHTML = LoadList(out total, search);
            return listHTML;
        }

        // Lấy thông tin chi tiết nội dung HTML theo id
        public ManagerHTMLModel GetById(int htmlId)
        {
            var html = LoadDetail(htmlId);
            return html;
        }

        /// <summary>
        /// Lưu thông tin nội dung HTML
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public int Save(ManagerHTMLModel model, string User)
        {
            var idHTML = AppProcessor.ProcedureProvider.Execute(_htmlSave, DATA_PROVIDER_NAME
                , model.HTML_ID
                , model.KeyHTML
                , User
                , model.ContentHTML
                , model.LanguageKey
            );

            return idHTML.GetValueOrDefault(0);
        }

        /// <summary>
        /// Xóa nội dung HTML
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public bool Delete(ManagerHTMLModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_htmlDelete, DATA_PROVIDER_NAME, model.HTML_ID);
            return result > 0;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách KeyHTML
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public List<ManagerHTMLModel> GetAllKeyHTML()
        {
            var dataKeyHTML = AppProcessor.ProcedureProvider.ExecuteTypedList<ManagerHTMLModel>(_htmlGetAllKey,
                DATA_PROVIDER_NAME);
            return dataKeyHTML;
        }

        /// <summary>
        /// Lấy thông tin chi tiết nội dung HTML theo KeyHTML
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>

        private ManagerHTMLModel LoadKeyDetail(string keyHTML)
        {
            var dataHTML =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<ManagerHTMLModel>(_htmlGetByKey, DATA_PROVIDER_NAME,
                    keyHTML);
            return dataHTML;
        }

        public ManagerHTMLModel GetByKey(string keyHTML)
        {
            var html = LoadKeyDetail(keyHTML);
            return html;
        }
    }
}