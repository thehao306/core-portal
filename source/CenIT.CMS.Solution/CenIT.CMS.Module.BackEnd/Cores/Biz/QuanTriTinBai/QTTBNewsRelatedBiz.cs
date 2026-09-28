using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using System.Collections.Generic;
using System.Linq;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai
{
    public class QTTBNewsRelatedBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _News_NewsRelated_Get = "News_NewsRelated_Get";
        private readonly string _News_NewsRelated_Save = "News_NewsRelated_Save";
        private readonly string _News_NewsRelated_Get_ByNewsID = "News_NewsRelated_Get_ByNewsID";
        //private readonly string _News_NewsRelated_ExportByNewsID = "News_NewsRelated_ExportByNewsID";
        
        private readonly string News_News_GetNewsOther = "News_News_GetNewsOther";

        #region DS bai viet da duoc chon
        /// <summary>
        /// Lấy toàn bộ danh tin lien quan theo ID bai viet
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="newsID"></param>
        /// <returns></returns>
        private List<QTTBNewsModel> LoadList(out int total, QTTBNewsRelatedSearchModel qTTBNewsRelatedSearchModel, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var dataNews = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBNewsModel>(_News_NewsRelated_Get,
                DATA_PROVIDER_NAME,
                qTTBNewsRelatedSearchModel.NewsID,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (dataNews != null && dataNews.Count > 0)
                total = int.Parse(dataNews.First()?.TotalRow.ToString() ?? "0");
            return dataNews;
        }
        public List<QTTBNewsModel> GetList(out int total, QTTBNewsRelatedSearchModel qTTBNewsRelatedSearchModel, BaseSearchModel search = null)
        {
            var listBaiViets = LoadList(out total, qTTBNewsRelatedSearchModel, search);
            return listBaiViets;
        }

        /// <summary>
        /// Add/Delete bai biet khoi ds tin lien quan
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public int Save(QTTBNewsRelatedModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_News_NewsRelated_Save,
                DATA_PROVIDER_NAME,
                model.HanhDong,
                model.NewsID,
                model.NewsIDMap
            );
            return result.GetValueOrDefault(0);
        }
        #endregion

        #region DS bai viet chua duoc chon
        /// <summary>
        /// Lấy toàn bộ danh tin lien quan theo ID bai viet
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="newsID"></param>
        /// <returns></returns>
        private List<QTTBNewsModel> LoadListTinLienQuan(out int total, QTTBNewsRelatedSearchModel qTTBNewsRelatedSearchModel, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var dataNews = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBNewsModel>(_News_NewsRelated_Get_ByNewsID,
                DATA_PROVIDER_NAME,
                qTTBNewsRelatedSearchModel.NewsID,
                qTTBNewsRelatedSearchModel.CatID,
                qTTBNewsRelatedSearchModel.TieuDe,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (dataNews != null && dataNews.Count > 0)
                total = int.Parse(dataNews.First()?.TotalRow.ToString() ?? "0");
            return dataNews;
        }
        public List<QTTBNewsModel> GetListTinLienQuan(out int total, QTTBNewsRelatedSearchModel qTTBNewsRelatedSearchModel, BaseSearchModel search = null)
        {
            var listBaiViets = LoadListTinLienQuan(out total, qTTBNewsRelatedSearchModel, search);
            return listBaiViets;
        }
        #endregion

        //public List<News_MapExportModel> ExportByNewsID(string ListNewsID) // ListNewsID = "3,24,88"
        //{
        //    var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<News_MapExportModel>(_News_NewsRelated_ExportByNewsID, DATA_PROVIDER_NAME,
        //            ListNewsID);
        //    return (lst ?? new List<News_MapExportModel>());
        //}

        /// <summary>
        /// DS 10 tin cùng chuyên mục (5 tin mới nhật + 5 tin cũ nhất)
        /// </summary>
        /// <param name="NewsID"></param>
        /// <returns></returns>
        public List<QTTBNewsModel> DS10TinCungChuyenMuc(int NewsID)
        {
            var dataNews = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBNewsModel>(News_News_GetNewsOther,
                DATA_PROVIDER_NAME,
                NewsID
            );
            return dataNews;
        }
    }
}