using System.Collections.Generic;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Models.ManagerMenuLink;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.ManagerMenuLink
{
    public class MenuLinkBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _linkGetByGroupID = "tu_MenuLink_GetByGroupID";
        private readonly string _linkGetAll = "tu_MenuLink_GetAll";
        private readonly string _linkGetByID = "tu_MenuLink_GetByID";
        private readonly string _linkSave = "tu_MenuLink_Save";
        private readonly string _linkDelete = "tu_MenuLink_Delete";

        /// <summary>
        /// Lấy toàn bộ danh sách menu theo group menu và giá trị lọc
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        private List<MenuLinkModel> LoadList(out int total, BaseSearchModel search, int Group_ID)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var dataMenu = AppProcessor.ProcedureProvider.ExecuteTypedList<MenuLinkModel>(_linkGetByGroupID,
                DATA_PROVIDER_NAME,
                Group_ID,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (dataMenu != null && dataMenu.Count > 0)
                total = int.Parse(dataMenu.First()?.TotalRow.ToString() ?? "0");
            return dataMenu;
        }

        /// <summary>
        /// Lấy thông tin chi tiết menu link theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>

        private MenuLinkModel LoadDetail(int menuId)
        {
            var dataMenu =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<MenuLinkModel>(_linkGetByID, DATA_PROVIDER_NAME,
                    menuId);
            return dataMenu;
        }

        // Lấy toàn bộ danh sách menu link
        public List<MenuLinkModel> GetList(out int total, int Group_ID, BaseSearchModel search = null)
        {
            var listMenu = LoadList(out total, search, Group_ID);
            return listMenu;
        }

        // Lấy thông tin chi tiết menu link theo id
        public MenuLinkModel GetById(int menuId)
        {
            var menu = LoadDetail(menuId);
            return menu;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách menu
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public List<MenuLinkGetAllModel> GetAllMenu()
        {
            var dataMenu = AppProcessor.ProcedureProvider.ExecuteTypedList<MenuLinkGetAllModel>(_linkGetAll,
                DATA_PROVIDER_NAME);
            return dataMenu;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public List<MenuLinkModel> GetAll()
        {
            var dataMenu = AppProcessor.ProcedureProvider.ExecuteTypedList<MenuLinkModel>(_linkGetAll,
                DATA_PROVIDER_NAME);
            return dataMenu;
        }

        /// <summary>
        /// Lưu thông tin menu link
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public int Save(MenuLinkModel model)
        {
            var idMenu = AppProcessor.ProcedureProvider.Execute(_linkSave,
                DATA_PROVIDER_NAME,
                model.Menu_ID,
                model.Icon,
                model.NameMenu,
                model.ParentID,
                model.IsShowIcon,
                model.LinkURL,
                model.Position,
                model.MenuGroup_ID
            );

            return idMenu.GetValueOrDefault(0);
        }

        /// <summary>
        /// Xóa menu link
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public bool Delete(MenuLinkModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_linkDelete, DATA_PROVIDER_NAME, model.Menu_ID);
            return result > 0;
        }
    }
}