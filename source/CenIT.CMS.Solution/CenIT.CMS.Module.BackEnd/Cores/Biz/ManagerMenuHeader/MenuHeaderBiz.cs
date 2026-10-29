using System.Collections.Generic;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Models.ManagerMenuHeader;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.ManagerMenuHeader
{
    public class MenuHeaderBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _headerGet = "tu_MenuHeader_Get";
        private readonly string _headerGetByID = "tu_MenuHeader_GetByID";
        private readonly string _headerSave = "tu_MenuHeader_Save";
        private readonly string _headerDelete = "tu_MenuHeader_Delete";
        private readonly string _headerGetAll = "tu_MenuHeader_GetAll";
        private readonly string _tuMenuHeaderGetForMenu = "tu_MenuHeader_GetForMenu";
        private readonly string tu_MenuHeader_GetByUseFor = "tu_MenuHeader_GetByUseFor";
        /// <summary>
        /// Lấy toàn bộ danh sách menu header theo giá trị lọc
        /// </summary>
        /// <param name="total"></param>
        /// <param name="parenId"></param>
        /// <param name="statusShow"></param>
        /// <param name="userFor"></param>
        /// <param name="search"></param>
        /// <returns></returns>
        private List<MenuHeaderModel> LoadList(out int total, int? parenId, string userFor, int? statusShow, BaseSearchModel search = null)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var dataHeadMenus = AppProcessor.ProcedureProvider.ExecuteTypedList<MenuHeaderModel>(_headerGet,
                DATA_PROVIDER_NAME,
                parenId, userFor, statusShow,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (dataHeadMenus != null && dataHeadMenus.Count > 0)
                total = int.Parse(dataHeadMenus.First()?.TotalRow.ToString() ?? "0");
            return dataHeadMenus;
        }

        /// <summary>
        /// Lấy thông tin chi tiết menu header theo id
        /// </summary>
        /// <returns></returns>

        private MenuHeaderModel LoadDetail(int menuID)
        {
            var dataHeadMenu =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<MenuHeaderModel>(_headerGetByID, DATA_PROVIDER_NAME,
                    menuID);
            return dataHeadMenu;
        }

        // Lấy toàn bộ danh sách menu header
        public List<MenuHeaderModel> GetList(out int total, int? parenId, string userFor, int? statusShow, BaseSearchModel search = null)
        {
            var listHeadMenus = LoadList(out total, parenId, userFor, statusShow, search);
            return listHeadMenus;
        }

        // Lấy toàn bộ danh sách menu header
        public List<MenuHeaderModel> GetAll(int? parenId = null, string userFor = null, int? statusShow = null)
        {
            int total;
            var listHeadMenus = LoadList(out total, parenId, userFor, statusShow);
            return listHeadMenus;
        }

        public List<MenuHeaderModel> GetMenuViaType(int? parenId = null, string userFor = null, string languageKey = "vi-VN", int portalId = 0)
        {
            var dataHeadMenus = AppProcessor.ProcedureProvider.ExecuteTypedList<MenuHeaderModel>(_tuMenuHeaderGetForMenu,
                DATA_PROVIDER_NAME, parenId, userFor, languageKey, portalId);
            return dataHeadMenus;
        }

        // Lấy thông tin chi tiết menu header theo id
        public MenuHeaderModel GetById(int menuID)
        {
            var headMenuDetail = LoadDetail(menuID);
            return headMenuDetail;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách menu
        /// </summary>
        /// <returns></returns>
        public List<MenuHeaderGetAllModel> GetAllMenu()
        {
            var dataHeadMenus = AppProcessor.ProcedureProvider.ExecuteTypedList<MenuHeaderGetAllModel>(_headerGetAll,
                DATA_PROVIDER_NAME);
            return dataHeadMenus;
        }

        /// <summary>
        /// Lưu thông tin menu header
        /// </summary>
        /// <returns></returns>
        public int Save(MenuHeaderModel model)
        {
            var idHeader = AppProcessor.ProcedureProvider.Execute(_headerSave,
                DATA_PROVIDER_NAME,
                model.Menu_ID,
                model.Icon,
                model.NameMenu,
                model.ParentID,
                model.IsShowIcon,
                model.LinkURL,
                model.Position,
                model.UseFor,
                model.LanguageKey,
                model.PortalId ?? 0
            );

            return idHeader.GetValueOrDefault(0);
        }

        /// <summary>
        /// Xóa menu header
        /// </summary>
        /// <returns></returns>
        public bool Delete(MenuHeaderModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_headerDelete, DATA_PROVIDER_NAME, model.Menu_ID);
            return result > 0;
        }

        // Lấy danh sách menu nằm dọc  theo UserFor
        public List<MenuHeaderModel> GetMenuVertical(string UserFor)
        {
            var dataHeader =
                AppProcessor.ProcedureProvider.ExecuteTypedList<MenuHeaderModel>(tu_MenuHeader_GetByUseFor, DATA_PROVIDER_NAME,
                    UserFor);
            return dataHeader;
        }
/*
        public List<MenuHeaderModel> GetByParentID(out int total, string UserFor)
        {
            var dataHeader =
                AppProcessor.ProcedureProvider.ExecuteTypedList<MenuHeaderModel>(tu_MenuHeader_GetByUseFor, DATA_PROVIDER_NAME,
                    UserFor);
            total = 0;
            if (dataHeader != null && dataHeader.Count > 0)
                total = int.Parse(dataHeader.First()?.TotalRow.ToString() ?? "0");
            return dataHeader;
        }*/
    }
}