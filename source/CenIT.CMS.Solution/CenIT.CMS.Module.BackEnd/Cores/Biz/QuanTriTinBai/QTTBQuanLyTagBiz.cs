using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using System.Collections.Generic;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai
{
    public class QTTBQuanLyTagBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _tagGet = "tu_Tag_Get";
        private readonly string _tagGetByID = "tu_Tag_GetByID";
        private readonly string _tagSave = "tu_Tag_Save";
        private readonly string _tagDelete = "tu_Tag_Delete";
        //private readonly string _tagExportAll = "tu_Tag_ExportAll";
        //private readonly string _tagExportByNewsID = "tu_Tag_ExportByNewsID";
        private readonly string _tagExportByUniqueKey = "tu_Tag_ExportByUniqueKey";

        /// <summary>
        /// Lấy toàn bộ danh sách tag theo giá trị lọc
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        private List<QTTBQuanLyTagModel> LoadList(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var dataTag = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBQuanLyTagModel>(_tagGet,
                DATA_PROVIDER_NAME,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (dataTag != null && dataTag.Count > 0)
                total = int.Parse(dataTag.First()?.TotalRow.ToString() ?? "0");
            return dataTag;
        }

        /// <summary>
        /// Lấy thông tin chi tiết tag theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>

        private QTTBQuanLyTagModel LoadDetail(int Tags_ID)
        {
            var dataTag =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<QTTBQuanLyTagModel>(_tagGetByID, DATA_PROVIDER_NAME,
                    Tags_ID);
            return dataTag;
        }

        // Lấy toàn bộ danh sách tag 
        public List<QTTBQuanLyTagModel> GetList(out int total, BaseSearchModel search = null)
        {
            var listTag = LoadList(out total, search);
            return listTag;
        }

        // Lấy thông tin chi tiết tag theo id
        public QTTBQuanLyTagModel GetById(int Tags_ID)
        {
            var tags = LoadDetail(Tags_ID);
            return tags;
        }

        /// <summary>
        /// Lưu thông tin tag
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public int Save(QTTBQuanLyTagModel model, string User)
        {
            var idTag = AppProcessor.ProcedureProvider.Execute(_tagSave,
                DATA_PROVIDER_NAME,
                model.Tags_ID,
                model.TagsName,
                User
            );
            return idTag.GetValueOrDefault(0);
        }

        /// <summary>
        /// Xóa tag
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public bool Delete(QTTBQuanLyTagModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_tagDelete, DATA_PROVIDER_NAME
                , model.Tags_ID);
            return result > 0;
        }

        /// <summary>
        /// lấy ds Tag
        /// </summary>
        /// <returns></returns>
        public List<QTTBQuanLyTagModel> GetAll()
        {
            int total;
            var listTags = LoadList(out total, null);
            return listTags;
        }

        //public List<News_TagsExportModel> ExportAll()
        //{
        //    var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<News_TagsExportModel>(_tagExportAll, DATA_PROVIDER_NAME);
        //    return (lst ?? new List<News_TagsExportModel>());
        //}

        //public List<News_Tags_NewsExportModel> ExportByNewsID(string ListNewsID) // ListNewsID = "3,24,88"
        //{
        //    var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<News_Tags_NewsExportModel>(_tagExportByNewsID, DATA_PROVIDER_NAME,
        //            ListNewsID);
        //    return (lst ?? new List<News_Tags_NewsExportModel>());
        //}


        public List<News_Tags_NewsExportModel> ExportByNewsUniqueKey(string strListUniqueKey)
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<News_Tags_NewsExportModel>(_tagExportByUniqueKey, DATA_PROVIDER_NAME,
                   strListUniqueKey);
            return (lst ?? new List<News_Tags_NewsExportModel>());
        }
    }
}