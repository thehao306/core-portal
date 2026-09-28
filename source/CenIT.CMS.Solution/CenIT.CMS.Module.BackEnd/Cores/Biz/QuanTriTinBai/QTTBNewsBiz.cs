using System.Collections.Generic;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using System.Data;
using System;
using System.Text.RegularExpressions;
using System.Windows.Markup;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai
{
    public class QTTBNewsBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string News_NewsByCat = "News_NewsByCat";
        private readonly string News_NewsByID = "News_NewsByID";
        private readonly string News_News_Save = "News_News_Save";
        private readonly string News_News_GetYear = "News_News_GetYear";
        private readonly string News_News_GetByYear = "News_News_GetByYear";
        private readonly string News_News_UpdateStatusType = "News_News_UpdateStatusType";
        private readonly string News_getNewNewsByCatID = "News_getNewNewsByCatID";
        private readonly string News_News_GetExport = "News_News_GetExport"; // tim kiem chức năng export tin bài 
        private readonly string News_News_ExportData = "News_News_ExportData"; // Export
        private readonly string News_News_GetHot = "News_News_GetHot"; // ds tin nổi bật
        private readonly string News_News_TinTuyenTruyenQuangBa_GetHot = "News_News_TinTuyenTruyenQuangBa_GetHot"; // ds tin tuyên truyền quảng bá nổi bật
        private readonly string News_News_GetAllWithoutNotification = "News_News_GetAllWithoutNotification"; // ds tin khong phai thong bao
        private readonly string News_News_TinTucHienThiDangLuoi = "News_News_TinTucHienThiDangLuoi"; // ds tin khong phai thong bao
        private readonly string News_News_GetByCatID = "News_News_GetAllByCatIDRelates"; // ds tin theo chuyên mục
        private readonly string News_News_UpdateTotalView = "News_News_UpdateTotalView";
        private readonly string News_News_DanhGiaBaiViet = "News_News_DanhGiaBaiViet";
        private readonly string News_News_SearchData = "News_News_SearchData"; // tim kiem
        private readonly string News_News_GetByTags = "News_News_GetByTags"; // tim kiem by Tag
        private readonly string News_News_Delete = "News_News_Delete"; // Xoa tin bai
        private readonly string News_News_CacheData = "News_News_CacheData"; // Lấy 10 tin bài mới nhất mỗi chuyên mục
        private readonly string News_News_ThongBaoNew = "News_News_ThongBaoNew"; // Lấy 10 tin bài mới nhất mỗi chuyên mục
        //private readonly string News_DanhGia_ExportByNewsID = "News_DanhGia_ExportByNewsID"; // lấy ds đánh giá
        private readonly string News_News_ImportData = "News_News_ImportData";
        private readonly string News_Category_GetAllChildByID = "News_Category_GetAllChildByID";
        private readonly string News_News_GetByCatCode = "News_News_GetByCatCode"; // lấy tin theo code chuyên mục
        private readonly string News_GetThongBao = "News_GetThongBao"; // lấy tin thong báo
		private readonly string News_GetTinXemNhieu = "News_GetTinXemNhieu"; // lấy tin bài theo lượt xem
 		private readonly string News_GetRelatedNews = "News_GetRelatedNews"; // lấy tin liên quan
        private readonly string News_News_GetTinMoi = "News_News_GetTinMoi"; // ds tin nổi bật

        /// <summary>
        /// Lấy toàn bộ danh bai viet theo giá trị lọc
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="newsSearchModel"></param>
        /// <returns></returns>
        private List<QTTBNewsModel> LoadList(out int total, BaseSearchModel search, QTTBNewsSearchMdoel newsSearchModel)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var dataUser = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBNewsModel>(News_NewsByCat,
                DATA_PROVIDER_NAME,
                newsSearchModel.CatID,
                newsSearchModel.TrangThai,
                newsSearchModel.TieuDe,
                newsSearchModel.FromNgayTao,
                newsSearchModel.ToNgayTao,
                newsSearchModel.FromNgayDang,
                newsSearchModel.ToNgayDang,
                newsSearchModel.TuKhoa,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize,
                newsSearchModel.LanguageKey,
                newsSearchModel.NewsType
                );

            total = 0;
            if (dataUser != null && dataUser.Count > 0)
                total = int.Parse(dataUser.First()?.TotalRow.ToString() ?? "0");
            return dataUser;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách baif viet theo newsSearchMdoel
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="newsSearchMdoel"></param>
        /// <returns></returns>
        public List<QTTBNewsModel> GetList(out int total, BaseSearchModel search = null, QTTBNewsSearchMdoel newsSearchMdoel = null)
        {
            var listBaiViets = LoadList(out total, search, newsSearchMdoel);
            return listBaiViets;
        }

        /// <summary>
        /// Lấy thông tin chi tiết tin bài theo ID
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        private QTTBNewsModel LoadDetail(int ID)
        {
            var dataNews = AppProcessor.ProcedureProvider.ExecuteScalarObject<QTTBNewsModel>(News_NewsByID, DATA_PROVIDER_NAME, ID);
            return dataNews;
        }

        public QTTBNewsModel GetById(int ID)
        {
            var dataNews = LoadDetail(ID);
            return dataNews;
        }

        /// <summary>
        /// Lưu thông tin bài viết 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public int Save(QTTBNewsModel model, DataTable dtTags = null)
        {
            var idNews = AppProcessor.ProcedureProvider.Execute(News_News_Save,
                DATA_PROVIDER_NAME,
                model.ID,
                model.CatID,
                model.Headline,
                model.Description,
                model.ImageUrl,
                model.ImageFbUrl,
                model.Source,
                model.AllowComment,
                model.Published,
                model.CreateID,
                model.Content,
                model.KeyWords,
                model.Feature,
                model.Writer,
                model.DonVi,
                model.FromOuter,
                model.PostFace,
                model.AllowShare,
                model.ImageDesc,
                model.StatusType,
                model.ScheduleDate,
                model.IsSetAlarm,
                model.TheLoai_ID,
                model.UniqueKey,
                model.Infographic,
                model.ToiUuAnhDaiDien,
                dtTags,
                model.NewsType,
                model.LanguageKey,
                model.FileAttach
            );
            return idNews.GetValueOrDefault(0);
        }

        /// <summary>
        /// Lấy danh sách năm có tin bài
        /// </summary>
        /// <returns></returns>
        public List<YearNewsModel> GetYear()
        {
            var listYears = AppProcessor.ProcedureProvider.ExecuteTypedList<YearNewsModel>(News_News_GetYear,
                DATA_PROVIDER_NAME);

            return listYears;
        }

        public List<QTTBNewsModel> GetNews_ByYear(int year)
        {
            var listNews = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBNewsModel>(News_News_GetByYear,
                DATA_PROVIDER_NAME, year);

            return listNews;
        }

        /// <summary>
        /// Cập nhật trạng thái duyệt tin 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="StatusType"></param> (0: chờ duyệt | 1: đã duyệt | 2: không duyệt)
        /// <returns></returns>
        public int UpdateStatus(QTTBNewsModel model, int StatusType)
        {
            var idNews = AppProcessor.ProcedureProvider.Execute(News_News_UpdateStatusType,
                DATA_PROVIDER_NAME,
                model.ID,
                StatusType,
                model.Reason
            );
            return idNews.GetValueOrDefault(0);
        }

        /// <summary>
        /// Lấy toàn bộ tin bài mới nhất theo chuyên mục
        /// </summary>
        /// <param name="CatID"></param>
        /// /// <param name="DisplayNumber">Số lượng ảnh hiển thị</param>
        /// <returns></returns>
        private List<QTTBTinBaiMoiByCatModel> LoadNewByCat(string CatID, int DisplayNumber)
        {
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBTinBaiMoiByCatModel>(News_getNewNewsByCatID,
                DATA_PROVIDER_NAME,
                CatID,
                DisplayNumber);
            return list;
        }

        /// <summary>
        /// Lấy toàn bộ tin bài mới nhất theo chuyên mục
        /// </summary>
        /// <param name="CatID"></param>
        /// <param name="DisplayNumber">Số lượng ảnh hiển thị</param>
        /// <returns></returns>
        public List<QTTBTinBaiMoiByCatModel> GetNewByCat(string CatID, int DisplayNumber)
        {
            var list = LoadNewByCat(CatID, DisplayNumber);
            return list;
        }

        /// <summary>
        /// lấy tin nổi bật
        /// </summary>
        /// <returns></returns>
        public List<QTTBNewsModel> GetHot(string culture)
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBNewsModel>(News_News_GetHot, DATA_PROVIDER_NAME, culture
                            );
            return lst;
        }

        /// <summary>
        /// lấy tin tổng hợp
        /// </summary>
        /// <returns></returns>
        public List<QTTBNewsModel> GetTinMoi(string culture)
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBNewsModel>(News_News_GetTinMoi, DATA_PROVIDER_NAME, culture
                            );
            return lst;
        }

        /// <summary>
        /// lấy tin tuc khong phai thong bao
        /// </summary>
        /// <returns></returns>
        public List<QTTBNewsModel> GetNewWithoutNotification(string ChuyenMucIDs, string culture)
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBNewsModel>(News_News_GetAllWithoutNotification, DATA_PROVIDER_NAME,
                ChuyenMucIDs, culture);
            return lst;
        }
        /// <summary>
        /// lấy tin tuc dang luoi
        /// </summary>
        /// <returns></returns>
        public List<QTTBNewsModel> GetTinTucHienThiDangLuoi(string ChuyenMucIDs, string culture, int SoLuong = 0)
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBNewsModel>(News_News_TinTucHienThiDangLuoi, DATA_PROVIDER_NAME,
                ChuyenMucIDs, culture, SoLuong);
            return lst;
        }
        /// <summary>
        /// lấy tin tuyên truyền quảng bá nổi bật
        /// </summary>
        /// <returns></returns>
        public List<QTTBNewsModel> GetHotTuyenTruyenQuangBa(string culture)
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBNewsModel>(News_News_TinTuyenTruyenQuangBa_GetHot, DATA_PROVIDER_NAME, culture
                            );
            return lst;
        }

        /// <summary>
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="newsSearchModel"></param>
        /// <returns></returns>
        public List<QTTBNewsModel> GetByCatID(string CatID, out int total, BaseSearchModel search, string culture)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBNewsModel>(News_News_GetByCatID, DATA_PROVIDER_NAME,
                                CatID,
                                search.Search,
                                search.Order,
                                search.OrderDir,
                                search.StartIndex,
                                search.PageSize,
                                culture);
            total = 0;
            if (lst != null && lst.Count > 0)
                total = int.Parse(lst.First()?.TotalRow.ToString() ?? "0");
            return lst;
        }

        /// <summary>
        /// Add 1 luot xem tin
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public int UpdateTotalView(QTTBNewsModel model)
        {
            var idNews = AppProcessor.ProcedureProvider.Execute(News_News_UpdateTotalView,
                DATA_PROVIDER_NAME,
                model.ID);
            return idNews.GetValueOrDefault(0);
        }

        /// <summary>
        /// Danh gia bai viet
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public int DanhGia(int ID, int DiemDanhGia)
        {
            var idNews = AppProcessor.ProcedureProvider.Execute(News_News_DanhGiaBaiViet,
                DATA_PROVIDER_NAME,
                ID,
                DiemDanhGia
            );
            return idNews.GetValueOrDefault(0);
        }

        /// <summary>
        /// Tim kiem tin bai [font-end]
        /// </summary>
        /// <param name="SearchData"></param>
        /// <returns></returns>
        public List<ArticleGroupByCat> SearchArticle(string SearchData, string CatId)
        {
            string catConvert = null;
            if (CatId.Length != 0) catConvert = CatId;
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<ArticleGroupByCat>(
                News_News_SearchData,
                DATA_PROVIDER_NAME,
                SearchData,
                catConvert
            );
            return lst;
        }

        #region tim-kiem/tags/{id}
        /// <summary>
        /// SEARCH BY TAG
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="TagID"></param>
        /// <returns></returns>
        public List<QTTBNewsModel> SearchArticleByTag(out int total, SearchArticleModel searchArticleModel, BaseSearchModel search, string culture = "vi-vn")
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var dataUser = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBNewsModel>(News_News_GetByTags,
                DATA_PROVIDER_NAME,
                searchArticleModel.tg,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize,
                culture
                );

            total = 0;
            if (dataUser != null && dataUser.Count > 0)
                total = int.Parse(dataUser.First()?.TotalRow.ToString() ?? "0");
            return dataUser;
        }

        public List<QTTBNewsModel> SearchArticleByTagGetList(out int total, SearchArticleModel searchArticleModel, BaseSearchModel search = null, string culture = "vi-vn")
        {
            var listBaiViets = SearchArticleByTag(out total, searchArticleModel, search, culture);
            return listBaiViets;
        }
        #endregion

        /// <summary>
        /// xoa tin bai
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool Delete(QTTBNewsModel model)
        {
            var result = Convert.ToBoolean(AppProcessor.ProcedureProvider.Execute(News_News_Delete, DATA_PROVIDER_NAME, model.ID));
            return result;
        }

        #region Export - Import

        public List<QTTBNewsModel> GetExport(out int total, BaseSearchModel search, ExportNewsSearchModel newsSearchModel)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBNewsModel>(News_News_GetExport
                , DATA_PROVIDER_NAME,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize,
                newsSearchModel.DateStart,
                newsSearchModel.DateEnd
            );

            total = 0;
            if (list != null && list.Count > 0)
                total = int.Parse(list.First()?.TotalRow.ToString() ?? "0");
            return list;
        }

        public List<News_NewsExportModel> ExportData(ExportNewsSearchModel newsSearchModel)
        {
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<News_NewsExportModel>(News_News_ExportData, DATA_PROVIDER_NAME,
                newsSearchModel.DateStart,
                newsSearchModel.DateEnd
            );
            return list;
        }

        //public List<News_DanhGiaExportModel> DanhGia_ExportByNewsID(string ListNewsID) // ListNewsID = "3,359,12711"
        //{
        //    var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<News_DanhGiaExportModel>(News_DanhGia_ExportByNewsID, DATA_PROVIDER_NAME,
        //            ListNewsID);
        //    return (lst ?? new List<News_DanhGiaExportModel>());
        //}

        public int ImportData(DataTable tbChuyenMuc, DataTable tbTheLoai, /* DataTable tbTacGia, DataTable tbTag,*/ DataTable tbTinBai, /*DataTable tbTinBai_TinLienQuan,*/ DataTable tbTinBai_MucLuc, DataTable tbTinBai_Tag, /*DataTable tbTinBai_DanhGia,*/ string username)
        {
            var result = AppProcessor.ProcedureProvider.Execute(News_News_ImportData, DATA_PROVIDER_NAME
                , tbChuyenMuc
                , tbTheLoai
                //, tbTacGia
                //, tbTag
                , tbTinBai
                //, tbTinBai_TinLienQuan
                , tbTinBai_MucLuc
                , tbTinBai_Tag
                //, tbTinBai_DanhGia
                , username
                );
            return result.GetValueOrDefault(0);
        }

        #endregion

        /// <summary>
        /// Lấy toàn bộ tin bài mới nhất theo từng chuyên mục
        /// </summary>
        /// <returns></returns>
        private List<QTTBTinBaiMoiByCatModel> GetCacheNewsPrivate(string culture = "vi-VN")
        {
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBTinBaiMoiByCatModel>(News_News_CacheData, DATA_PROVIDER_NAME
                    , culture);
            return list;
        }

        private List<QTTBTinBaiMoiByCatModel> GetThongBaoNewsPrivate(string culture = "vi-vn")
        {
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBTinBaiMoiByCatModel>(News_News_ThongBaoNew,
                DATA_PROVIDER_NAME, culture);
            return list;
        }

        /// <summary>
        /// Lấy toàn bộ tin bài mới nhất theo từng chuyên mục
        /// </summary>
        /// <returns></returns>
        public List<QTTBTinBaiMoiByCatModel> GetCacheNews(string culture = "vi-VN")
        {
            var list = GetCacheNewsPrivate(culture);
            return list;
        }

        /// <summary>
        /// Lấy toàn bộ tin bài mới nhất theo từng chuyên mục
        /// </summary>
        /// <returns></returns>
        public List<QTTBTinBaiMoiByCatModel> GetThongBaoNews(string culture = "vi-vn")
        {
            var list = GetThongBaoNewsPrivate(culture);
            return list;
        }

        /// <summary>
        /// Lấy tin bài mới nhất theo code chuyên mục
        /// </summary>
        /// <returns></returns>
        public List<QTTBTinBaiMoiByCatModel> GetNewsByCatCode(string CatCode)
        {
            var search = new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = 50
            };

            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBTinBaiMoiByCatModel>(News_News_GetByCatCode, DATA_PROVIDER_NAME,
                                CatCode,
                                search.Search,
                                search.Order,
                                search.OrderDir,
                                search.StartIndex,
                                search.PageSize);
            //total = 0;
            //if (lst != null && lst.Count > 0)
            //    total = int.Parse(lst.First()?.TotalRow.ToString() ?? "0");
            return lst;
        }

        public ArticleModel GetViewById(int ID, string culture)
        {
            var dataNews =
            AppProcessor.ProcedureProvider.ExecuteScalarObject<ArticleModel>(News_NewsByID, DATA_PROVIDER_NAME,
                ID, culture);
            return dataNews;
        }

        public List<QTTBChuyenMucModel> GetRecurByParentID(string CatID)
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBChuyenMucModel>(News_Category_GetAllChildByID, DATA_PROVIDER_NAME,
                                CatID);
            return lst;
        }

        /// <summary>
        /// Lấy tin thông báo mới nhất
        /// </summary>
        /// <returns></returns>
        public List<QTTBNewsModel> GetThongBao(int pageSize, string cultrue = "vi-vn")
        {
            var search = new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = pageSize
            };

            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBNewsModel>(News_GetThongBao, DATA_PROVIDER_NAME,
                                search.Search,
                                search.Order,
                                search.OrderDir,
                                search.StartIndex,
                                search.PageSize,
                                cultrue
                                );
            return lst;
        }

        /// <summary>
        /// Lấy danh sách tin bài theo lượt xem
        /// </summary>
        /// <returns></returns>
        public List<QTTBNewsModel> GetTinXemNhieu(string culture, BaseSearchModel search = null)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = 10
            };

            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBNewsModel>(News_GetTinXemNhieu, DATA_PROVIDER_NAME,
                                search.Search,
                                search.Order,
                                search.OrderDir,
                                search.StartIndex,
                                search.PageSize,
                                culture);
            return lst;
        }
		/// <summary>
        /// lấy tin liene
        /// </summary>
        /// <returns></returns>
        public List<QTTBNewsModel> GetRelatedNews(int newsId, string newsType, int limit = 10, string culture = "vi-VN")
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBNewsModel>(News_GetRelatedNews, DATA_PROVIDER_NAME, newsId, newsType, limit, culture);
            return lst;
        }
        
    }
}