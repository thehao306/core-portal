using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.DiSanVanHoa
{
    public class DSVH_DiSanVanHoaBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string DSVH_DiSanVanHoaByCat = "DSVH_DiSanVanHoaByCat";
        private readonly string DSVH_DiSanVanHoaByID = "DSVH_DiSanVanHoaByID";
        private readonly string DSVH_DiSanVanHoa_Save = "DSVH_DiSanVanHoa_Save";
        private readonly string DSVH_DiSanVanHoa_GetYear = "DSVH_DiSanVanHoa_GetYear";
        private readonly string DSVH_DiSanVanHoa_GetByYear = "DSVH_DiSanVanHoa_GetByYear";
        private readonly string DSVH_DiSanVanHoa_UpdateStatusType = "DSVH_DiSanVanHoa_UpdateStatusType";
        private readonly string News_getNewNewsByCatID = "News_getNewNewsByCatID";
        private readonly string DSVH_DiSanVanHoa_GetExport = "DSVH_DiSanVanHoa_GetExport"; // tim kiem chức năng export tin bài 
        //private readonly string DSVH_DiSanVanHoa_ExportData = "DSVH_DiSanVanHoa_ExportData"; // Export
        private readonly string DSVH_DiSanVanHoa_GetHot = "DSVH_DiSanVanHoa_GetHot"; // ds tin nổi bật
        //private readonly string DSVH_DiSanVanHoa_GetByCatID = "DSVH_DiSanVanHoa_GetByCatID"; //// ds tin theo chuyên mục
        private readonly string DSVH_DiSanVanHoa_GetByCatID = "DSVH_DiSanVanHoa_GetAllByCatIDRelates"; // ds tin theo chuyên mục
        private readonly string DSVH_DiSanVanHoa_UpdateTotalView = "DSVH_DiSanVanHoa_UpdateTotalView";
        private readonly string DSVH_DiSanVanHoa_DanhGiaBaiViet = "DSVH_DiSanVanHoa_DanhGiaBaiViet";
        private readonly string DSVH_DiSanVanHoa_SearchData = "DSVH_DiSanVanHoa_SearchData"; // tim kiem
        private readonly string DSVH_DiSanVanHoa_GetByTags = "DSVH_DiSanVanHoa_GetByTags"; // tim kiem by Tag
        private readonly string DSVH_DiSanVanHoa_Delete = "DSVH_DiSanVanHoa_Delete"; // Xoa tin bai
        private readonly string DSVH_DiSanVanHoa_CacheData = "DSVH_DiSanVanHoa_CacheData"; // Lấy 10 tin bài mới nhất mỗi chuyên mục
        //private readonly string News_DanhGia_ExportByNewsID = "News_DanhGia_ExportByNewsID"; // lấy ds đánh giá
        private readonly string DSVH_DiSanVanHoa_ImportData = "DSVH_DiSanVanHoa_ImportData";
        private readonly string News_Category_GetAllChildByID = "News_Category_GetAllChildByID";
        //private readonly string News_CapDiTich_GetAllChildByID = "News_CapDiTich_GetAllChildByID";
        private readonly string DiSanVanHoa_CapDiTich_GetAllChildByID = "DiSanVanHoa_CapDiTich_GetAllChildByID"; // lấy tin theo code chuyên mục
        private readonly string DSVH_DiSanVanHoaTraCuu = "DSVH_DiSanVanHoaTraCuu";
        private readonly string DSVH_DiSanVanHoa_GetArticleById = "DSVH_DiSanVanHoa_GetArticleById";
        private readonly string DSVH_Dashboard_GetStatistics = "DSVH_Dashboard_GetStatistics";
        private readonly string DSVH_DangKyThamQuan_GetStatistics_Month = "DSVH_DangKyThamQuan_GetStatistics_Month";
        private readonly string DSVH_DangKyThamQuan_GetStatistics = "DSVH_DangKyThamQuan_GetStatistics";
        private readonly string DSVH_GetStatistics_Level = "DSVH_GetStatistics_Level";
        private readonly string DSVH_DangKyThamQuan_GetByDate = "DSVH_DangKyThamQuan_GetByDate";

        /// <summary>
        /// Lấy toàn bộ danh bai viet theo giá trị lọc
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="newsSearchModel"></param>
        /// <returns></returns>
        private List<DSVH_DiSanVanHoaModel> LoadList(out int total, BaseSearchModel search, DSVH_DiSanVanHoaSearchModel newsSearchModel)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var dataUser = AppProcessor.ProcedureProvider.ExecuteTypedList<DSVH_DiSanVanHoaModel>(DSVH_DiSanVanHoaByCat,
                DATA_PROVIDER_NAME,
                newsSearchModel.CatID,
                newsSearchModel.CapDiTich_ID,
                newsSearchModel.DiaBan_ID,
                newsSearchModel.LoaiDiTich_ID,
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
                newsSearchModel.LanguageKey
                );

            total = 0;
            if (dataUser != null && dataUser.Count > 0)
                total = int.Parse(dataUser.First()?.TotalView.ToString() ?? "0");
            return dataUser;
        }

        /// <summary>
        /// Lấy toàn bộ danh bai viet theo giá trị lọc
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="newsSearchModel"></param>
        /// <returns></returns>
        private List<ArticleDSVHGroupByCat> LoadListTC(DSVH_TraCuuModel newsSearchModel, string culture = "")
        {
            var dataUser = AppProcessor.ProcedureProvider.ExecuteTypedList<ArticleDSVHGroupByCat>(DSVH_DiSanVanHoaTraCuu,
                DATA_PROVIDER_NAME,
                newsSearchModel.Keyword,
                newsSearchModel.CapDiTich_ID,
                newsSearchModel.DiaBan_ID,
                newsSearchModel.LoaiHinhDS_ID,
                newsSearchModel.CatID,
                culture
            );
            return dataUser;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách baif viet theo newsSearchMdoel
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="newsSearchMdoel"></param>
        /// <returns></returns>
        public List<DSVH_DiSanVanHoaModel> GetList(out int total, BaseSearchModel search = null, DSVH_DiSanVanHoaSearchModel newsSearchMdoel = null)
        {
            var listBaiViets = LoadList(out total, search, newsSearchMdoel);
            return listBaiViets;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách baif viet theo newsSearchMdoel
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="newsSearchMdoel"></param>
        /// <returns></returns>
        public List<ArticleDSVHGroupByCat> GetListTC(DSVH_TraCuuModel newsSearchMdoel = null, string culture = "")
        {
            var listBaiViets = LoadListTC(newsSearchMdoel, culture);
            return listBaiViets;
        }

        /// <summary>
        /// Lấy thông tin chi tiết tin bài theo ID
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        private DSVH_DiSanVanHoaModel LoadDetail(int ID)
        {
            var dataNews = AppProcessor.ProcedureProvider.ExecuteScalarObject<DSVH_DiSanVanHoaModel>(DSVH_DiSanVanHoaByID, DATA_PROVIDER_NAME, ID);
            return dataNews;
        }

        public DSVH_DiSanVanHoaModel GetById(int ID)
        {
            var dataNews = LoadDetail(ID);
            return dataNews;
        }

        /// <summary>
        /// Lưu thông tin bài viết 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public int Save(DSVH_DiSanVanHoaModel model, DataTable dtTags = null)
        {
            var idNews = AppProcessor.ProcedureProvider.Execute(DSVH_DiSanVanHoa_Save,
                DATA_PROVIDER_NAME,
                model.ID,
                model.CatID,
                model.CapDiTich_ID,
                model.DiaBan_IDs,
                model.LoaiDiSanVH_IDs,
                model.LanguageKey,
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
                model.Album_ID,
                model.FileAudioTMDSVH,
                model.FileAudioTMDiTich,
                dtTags,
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
            var listYears = AppProcessor.ProcedureProvider.ExecuteTypedList<YearNewsModel>(DSVH_DiSanVanHoa_GetYear,
                DATA_PROVIDER_NAME);

            return listYears;
        }

        public List<DSVH_DiSanVanHoaModel> GetNews_ByYear(int year)
        {
            var listNews = AppProcessor.ProcedureProvider.ExecuteTypedList<DSVH_DiSanVanHoaModel>(DSVH_DiSanVanHoa_GetByYear,
                DATA_PROVIDER_NAME, year);

            return listNews;
        }

        /// <summary>
        /// Cập nhật trạng thái duyệt tin 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="StatusType"></param> (0: chờ duyệt | 1: đã duyệt | 2: không duyệt)
        /// <returns></returns>
        public int UpdateStatus(DSVH_DiSanVanHoaModel model, int StatusType)
        {
            var idNews = AppProcessor.ProcedureProvider.Execute(DSVH_DiSanVanHoa_UpdateStatusType,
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
        public List<DSVH_DiSanVanHoaModel> GetHot()
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<DSVH_DiSanVanHoaModel>(DSVH_DiSanVanHoa_GetHot, DATA_PROVIDER_NAME
                            );
            return lst;
        }

        /// <summary>
        /// Lấy toàn bộ danh bai viet theo giá trị lọc
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <param name="newsSearchModel"></param>
        /// <returns></returns>
        public List<DSVH_DiSanVanHoaModel> GetByCatID(string CatID, out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<DSVH_DiSanVanHoaModel>(DSVH_DiSanVanHoa_GetByCatID, DATA_PROVIDER_NAME,
                                CatID,
                                search.Search,
                                search.Order,
                                search.OrderDir,
                                search.StartIndex,
                                search.PageSize);
            total = 0;
            if (lst != null && lst.Count > 0)
                total = int.Parse(lst.First()?.TotalRecord.ToString() ?? "0");
            return lst;
        }

        /// <summary>
        /// Add 1 luot xem tin
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public int UpdateTotalView(DSVH_DiSanVanHoaModel model)
        {
            var idNews = AppProcessor.ProcedureProvider.Execute(DSVH_DiSanVanHoa_UpdateTotalView,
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
            var idNews = AppProcessor.ProcedureProvider.Execute(DSVH_DiSanVanHoa_DanhGiaBaiViet,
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
                DSVH_DiSanVanHoa_SearchData,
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
        public List<DSVH_DiSanVanHoaModel> SearchArticleByTag(out int total, SearchArticleModel searchArticleModel, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var dataUser = AppProcessor.ProcedureProvider.ExecuteTypedList<DSVH_DiSanVanHoaModel>(DSVH_DiSanVanHoa_GetByTags,
                DATA_PROVIDER_NAME,
                searchArticleModel.tg,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (dataUser != null && dataUser.Count > 0)
                total = int.Parse(dataUser.First()?.TotalRecord.ToString() ?? "0");
            return dataUser;
        }

        public List<DSVH_DiSanVanHoaModel> SearchArticleByTagGetList(out int total, SearchArticleModel searchArticleModel, BaseSearchModel search = null)
        {
            var listBaiViets = SearchArticleByTag(out total, searchArticleModel, search);
            return listBaiViets;
        }
        #endregion

        /// <summary>
        /// xoa tin bai
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool Delete(DSVH_DiSanVanHoaModel model)
        {
            var result = Convert.ToBoolean(AppProcessor.ProcedureProvider.Execute(DSVH_DiSanVanHoa_Delete, DATA_PROVIDER_NAME, model.ID));
            return result;
        }

        #region Export - Import

        public List<DSVH_DiSanVanHoaModel> GetExport(out int total, BaseSearchModel search, ExportNewsSearchModel newsSearchModel)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<DSVH_DiSanVanHoaModel>(DSVH_DiSanVanHoa_GetExport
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
                total = int.Parse(list.First()?.TotalRecord.ToString() ?? "0");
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
            var result = AppProcessor.ProcedureProvider.Execute(DSVH_DiSanVanHoa_ImportData, DATA_PROVIDER_NAME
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
        private List<QTTBTinBaiMoiByCatModel> GetCacheNewsPrivate()
        {
            var list = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBTinBaiMoiByCatModel>(DSVH_DiSanVanHoa_CacheData,
                DATA_PROVIDER_NAME);
            return list;
        }

        /// <summary>
        /// Lấy toàn bộ tin bài mới nhất theo từng chuyên mục
        /// </summary>
        /// <returns></returns>
        public List<QTTBTinBaiMoiByCatModel> GetCacheNews()
        {
            var list = GetCacheNewsPrivate();
            return list;
        }

        /// <summary>
        /// Lấy toàn bộ tin bài mới nhất theo từng chuyên mục
        /// </summary>
        /// <returns></returns>
        public List<QTTBTinBaiMoiByCatModel> GetCacheDiSanVas()
        {
            var list = GetCacheNewsPrivate();
            return list;
        }

        public ArticleModel GetViewById(int ID)
        {
            var dataNews =
            AppProcessor.ProcedureProvider.ExecuteScalarObject<ArticleModel>(DSVH_DiSanVanHoaByID, DATA_PROVIDER_NAME,
                ID);
            return dataNews;
        }

        public List<QTTBChuyenMucModel> GetRecurByParentID(string CatID)
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBChuyenMucModel>(News_Category_GetAllChildByID, DATA_PROVIDER_NAME,
                                CatID);
            return lst;
        }

        public List<DSVH_DiSanVanHoaByCapDiTichModel> GetRecurByCapDiTichID(int CapDiTichID, int DiaBanID, int LoaiHinhID, string culture)
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<DSVH_DiSanVanHoaByCapDiTichModel>(DiSanVanHoa_CapDiTich_GetAllChildByID, DATA_PROVIDER_NAME,
                                CapDiTichID, DiaBanID, LoaiHinhID, culture);
            return lst;
        }

        /// <summary>
        /// Lấy thông tin chi tiết tin bài ra Model Article theo ID
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public ArticleModel GetViewArticleById(int ID, string culture)
        {
            var dataNews = AppProcessor.ProcedureProvider.ExecuteScalarObject<ArticleModel>(DSVH_DiSanVanHoa_GetArticleById, DATA_PROVIDER_NAME, ID, culture);
            return dataNews;
        }

        ///// <summary>
        ///// Lấy thông tin thống kê Dashboard
        ///// </summary>
        ///// <param name=""></param>
        ///// <returns></returns>
        //public List<ThongKeItem> GetStatistics(DateTime date)
        //{
        //    var data = AppProcessor.ProcedureProvider.ExecuteTypedList<ThongKeItem>(DSVH_Dashboard_GetStatistics, DATA_PROVIDER_NAME, date);
        //    return data;
        //}

        //public List<ThongKeItem> DangKyThamQuanGetStatisticsMonth(DateTime date)
        //{
        //    var data = AppProcessor.ProcedureProvider.ExecuteTypedList<ThongKeItem>(DSVH_DangKyThamQuan_GetStatistics_Month, DATA_PROVIDER_NAME, date);
        //    return data;
        //}
        //public List<ThongKeItem> DangKyThamQuanGetStatisticsYear(DateTime date)
        //{
        //    var data = AppProcessor.ProcedureProvider.ExecuteTypedList<ThongKeItem>(DSVH_DangKyThamQuan_GetStatistics, DATA_PROVIDER_NAME, date);
        //    return data;
        //}
        //public List<ThongKeItem> GetStatictisLevel(DateTime date)
        //{
        //    var data = AppProcessor.ProcedureProvider.ExecuteTypedList<ThongKeItem>(DSVH_GetStatistics_Level, DATA_PROVIDER_NAME, date);
        //    return data;
        //}

        //public List<DSVH_DangKyThamQuanModel> GetAllDangKyThamQuanByDate(DateTime date, Boolean filterByDay = false)
        //{
        //    var data = AppProcessor.ProcedureProvider.ExecuteTypedList<DSVH_DangKyThamQuanModel>(DSVH_DangKyThamQuan_GetByDate, DATA_PROVIDER_NAME, date, filterByDay);
        //    return data;
        //}

    }
}