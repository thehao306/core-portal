using System.Collections.Generic;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.App.Models;
using TSFramework.App.Portal;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai
{
    public class QTTBChuyenMucBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";

        private readonly string _qttbChuyenMucGet = "News_Category_Get";
        private readonly string _qttbChuyenMucGetByID = "News_Category_GetByID";
        private readonly string _qttbChuyenMucSave = "News_Category_Save";
        private readonly string _qttbChuyenMucDelete = "News_Category_Delete";
        private readonly string _qttbChuyenMucGetRecurByID = "News_Category_GetRecurByID";
        private readonly string _qttbCatPublicGet = "News_Category_PublicRss_Get";
        private readonly string _qttbChuyenMucExportAll = "News_Category_ExportAll";

        private static string GetPortalShortLabel(int portalId)
        {
            switch (portalId)
            {
                case 1:
                    return "Sở KH&CN";
                case 2:
                    return "UBND Phường TT";
                default:
                    return "Cổng Trung Tâm";
            }
        }

        /// <summary>
        /// Lấy toàn bộ danh sách chuyên mục theo giá trị lọc
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <returns></returns>
        private List<QTTBChuyenMucModel> LoadList(out int total, BaseSearchModel search = null)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var dataCat = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBChuyenMucModel>(_qttbChuyenMucGet,
                DATA_PROVIDER_NAME,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (dataCat != null && dataCat.Count > 0)
                total = int.Parse(dataCat.First()?.TotalRow.ToString() ?? "0");
            return dataCat;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách chuyên mục được chia sẻ theo giá trị lọc
        /// </summary>
        /// <param name="total"></param>
        /// <param name="search"></param>
        /// <returns></returns>
        private List<QTTBChuyenMucModel> LoadListRssPublic(out int total, string culture, BaseSearchModel search = null)
        {
            AppProcessor.Logger.Message("Go to biz");
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var dataCat = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBChuyenMucModel>(_qttbCatPublicGet,
                DATA_PROVIDER_NAME,
                culture,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (dataCat != null && dataCat.Count > 0)
                total = int.Parse(dataCat.First()?.TotalRow.ToString() ?? "0");
            AppProcessor.Logger.Message($"Result count = {(dataCat == null ? 0 : dataCat.Count)}");
            return dataCat;
        }

        /// <summary>
        /// Lấy thông tin chi tiết chuyên mục theo id
        /// </summary>
        /// <param name="catID"></param>
        /// <returns></returns>
        private QTTBChuyenMucModel LoadDetail(string catID)
        {
            var dataCat = AppProcessor.ProcedureProvider.ExecuteScalarObject<QTTBChuyenMucModel>(_qttbChuyenMucGetByID, DATA_PROVIDER_NAME, catID);
            return dataCat;
        }

        // Lấy toàn bộ danh sách Chuyên mục
        public List<QTTBChuyenMucModel> GetList(out int total, BaseSearchModel search = null)
        {
            var listCat = LoadList(out total, search);
            return listCat;
        }

        // Lấy thông tin chi tiết chuyên mục theo id
        public QTTBChuyenMucModel GetById(string catID)
        {
            var cat = LoadDetail(catID);
            return cat;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách category (phân nhóm & gắn nhãn theo Portal cho Dropdown cấu hình Control / Chuyên mục cha)
        /// </summary>
        /// <returns></returns>
        public List<QTTBChuyenMucModel> GetListCat()
        {
            int iTotal;
            var dataCats = LoadList(out iTotal) ?? new List<QTTBChuyenMucModel>();
            int currentPortalId = 0;
            try
            {
                if (PortalContext.Current != null)
                {
                    currentPortalId = PortalContext.Current.PortalId;
                }
            }
            catch { }

            return dataCats
                .OrderBy(c => c.PortalID == currentPortalId ? 0 : 1)
                .ThenBy(c => c.PortalID)
                .ThenBy(c => c.OrderNumber)
                .Select(c =>
                {
                    var label = GetPortalShortLabel(c.PortalID);
                    var prefix = $"[{label}] ";
                    if (!string.IsNullOrEmpty(c.CatName) && !c.CatName.StartsWith("["))
                    {
                        c.CatName = prefix + c.CatName;
                    }
                    if (!string.IsNullOrEmpty(c.CatView) && !c.CatView.StartsWith("["))
                    {
                        c.CatView = prefix + c.CatView;
                    }
                    return c;
                })
                .ToList();
        }

        /// <summary>
        /// Lưu thông tin Chuyên mục (bao gồm PortalID)
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public int Save(QTTBChuyenMucModel model)
        {
            var idCat = AppProcessor.ProcedureProvider.Execute(_qttbChuyenMucSave,
                DATA_PROVIDER_NAME,
                model.CatID,
                model.CatName,
                model.ParentID,
                model.CategoryCode,
                model.Description,
                model.OrderNumber,
                model.DesktopListID,
                model.DesktopViewID,
                model.NewsID,
                model.PortalID,
                model.PublicRss,
                model.Visible
            );

            return idCat.GetValueOrDefault(0);
        }

        /// <summary>
        /// Xóa chuyên mục
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool Delete(QTTBChuyenMucModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_qttbChuyenMucDelete, DATA_PROVIDER_NAME, model.CatID);
            return result > 0;
        }

        /// <summary>
        /// Lấy tất cả chuyen muc
        /// </summary>
        /// <returns></returns>
        public List<QTTBChuyenMucModel> GetAll()
        {
            int total;
            var listChuyenMucs = LoadList(out total, null);
            return listChuyenMucs;
        }

        /// <summary>
        /// Lấy tất cả chuyen muc public Rss
        /// </summary>
        /// <returns></returns>
        public List<QTTBChuyenMucModel> GetAllPublicRss(string culture)
        {
            int total;
            var listChuyenMucs = LoadListRssPublic(out total, culture, null);
            return listChuyenMucs;
        }

        /// <summary>
        /// Lấy ds chuyên mục đa cấp theo CatID
        /// </summary>
        /// <param name="CatID"></param>
        /// <returns></returns>
        public List<QTTBChuyenMucModel> GetRecurByID(string CatID)
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<QTTBChuyenMucModel>(_qttbChuyenMucGetRecurByID, DATA_PROVIDER_NAME,
                                CatID);
            return lst;
        }

        public List<News_CategoryExportModel> ExportAll()
        {
            var lst = AppProcessor.ProcedureProvider.ExecuteTypedList<News_CategoryExportModel>(_qttbChuyenMucExportAll, DATA_PROVIDER_NAME);
            return (lst ?? new List<News_CategoryExportModel>());
        }

    }
}
