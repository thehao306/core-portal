using System.Collections.Generic;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai
{
    public class QTTBQuanLyRSSBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _qttbRSSGet = "tb_RSS_Module_Get";
        private readonly string _qttbRSSGetByID = "tb_RSS_Module_GetByID"; 
        private readonly string _qttbRSSSave = "tb_RSS_Module_Save";
        private readonly string _qttbRSSDelete = "tb_RSS_Module_Delete";
        private readonly string _qttbCatGet = "News_getCat";
        //private readonly string _news_GetAll = "News_GetAll";
        private readonly string _news_RSS_GetByCategoryID = "News_RSS_GetByCategoryID";
        private readonly string _News_News_GetByParentCategoryID = "News_News_GetByParentCategoryID";

        /// <summary>
        /// Lấy toàn bộ danh sách RSS theo giá trị lọc
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        private List<QTTBQuanLyRSSModel> LoadList(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var dataRSS = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBQuanLyRSSModel>(_qttbRSSGet,
                DATA_PROVIDER_NAME,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (dataRSS != null && dataRSS.Count > 0)
                total = int.Parse(dataRSS.First()?.TotalRow.ToString() ?? "0");
            return dataRSS;
        }

        /// <summary>
        /// Lấy thông tin chi tiết RSS theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>

        private QTTBQuanLyRSSModel LoadDetail(int RSS_ID)
        {
            var dataRSS =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<QTTBQuanLyRSSModel>(_qttbRSSGetByID, DATA_PROVIDER_NAME,
                    RSS_ID);
            return dataRSS;
        }

        // Lấy toàn bộ danh sách RSS
        public List<QTTBQuanLyRSSModel> GetList(out int total, BaseSearchModel search = null)
        {
            var listRSS = LoadList(out total, search);
            return listRSS;
        }

        // Lấy thông tin chi tiết RSS theo id
        public QTTBQuanLyRSSModel GetById(int RSS_ID)
        {
            var rss = LoadDetail(RSS_ID);
            return rss;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách category
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public List<QTTBDanhSachCategoryModel> GetListCat()
        {
            var dataRSS = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBDanhSachCategoryModel>(_qttbCatGet,
                DATA_PROVIDER_NAME);
            return dataRSS;
        }

        /// <summary>
        /// Lưu thông tin RSS
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public int Save(QTTBQuanLyRSSModel model, string User)
        {
            var idRSS = AppProcessor.ProcedureProvider.Execute(_qttbRSSSave,
                DATA_PROVIDER_NAME,
                model.RSS_ID,
                model.URL_RSS,
                model.News_Category_ID,
                User
            );

            return idRSS.GetValueOrDefault(0);
        }

        /// <summary>
        /// Xóa RSS
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public bool Delete(QTTBQuanLyRSSModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_qttbRSSDelete, DATA_PROVIDER_NAME, model.RSS_ID);
            return result > 0;
        }

        /// <summary>
        /// Lấy danh sach tin bài theo thể loại id
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public List<QTTBNewsModel> GetNews_byCategoryId(string Id)
        {
            var dataUser =
                AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBNewsModel>(_news_RSS_GetByCategoryID, DATA_PROVIDER_NAME,
                    Id);
            return dataUser;
        }

        /// <summary>
        /// lấy ds tin bài thuộc bằng chuyên mục cha truyên vao 
        /// </summary>
        /// <param name="CatId"></param>
        /// <returns></returns>
        public List<QTTBNewsModel> GetAllNews_byCategoryIdParennt(string CatId)
        {
            var dataNews =
                AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBNewsModel>(_News_News_GetByParentCategoryID, DATA_PROVIDER_NAME,
                    CatId);
            return dataNews;
        }
    }
}