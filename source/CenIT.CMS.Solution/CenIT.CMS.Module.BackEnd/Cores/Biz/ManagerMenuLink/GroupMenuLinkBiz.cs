using System.Collections.Generic;
using System.Linq;
using CenIT.CMS.Module.BackEnd.Cores.Models.ManagerMenuLink;
using TSFramework.App.Models;
using TSFramework.App.Processors;

namespace CenIT.CMS.Module.BackEnd.Cores.Biz.ManagerMenuLink
{
    public class GroupMenuLinkBiz
    {
        private const string DATA_PROVIDER_NAME = "CenITProvider";
        private readonly string _groupGet = "tu_GroupMenuLink_Get";
        private readonly string _groupGetByID = "tu_GroupMenuLink_GetByID";
        private readonly string _groupSave = "tu_GroupMenuLink_Save";
        private readonly string _groupDelete = "tu_GroupMenuLink_Delete";

        /// <summary>
        /// Lấy toàn bộ danh sách group menu theo giá trị lọc
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        private List<GroupMenuLinkModel> LoadList(out int total, BaseSearchModel search)
        {
            search = search ?? new BaseSearchModel
            {
                Search = null,
                Order = "1",
                OrderDir = "ASC",
                StartIndex = 0,
                PageSize = -1
            };

            var dataGroupMenu = AppProcessor.ProcedureProvider.ExecuteTypedList<GroupMenuLinkModel>(_groupGet,
                DATA_PROVIDER_NAME,
                search.Search,
                search.Order,
                search.OrderDir,
                search.StartIndex,
                search.PageSize);

            total = 0;
            if (dataGroupMenu != null && dataGroupMenu.Count > 0)
                total = int.Parse(dataGroupMenu.First()?.TotalRow.ToString() ?? "0");
            return dataGroupMenu;
        }

        /// <summary>
        /// Lấy thông tin chi tiết group menu theo id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>

        private GroupMenuLinkModel LoadDetail(int MenuGroup_ID)
        {
            var dataGroupMenu =
                AppProcessor.ProcedureProvider.ExecuteScalarObject<GroupMenuLinkModel>(_groupGetByID, DATA_PROVIDER_NAME,
                    MenuGroup_ID);
            return dataGroupMenu;
        }

        // Lấy toàn bộ danh sách group menu
        public List<GroupMenuLinkModel> GetList(out int total, BaseSearchModel search = null)
        {
            var listGroupMenus = LoadList(out total, search);
            return listGroupMenus;
        }

        // Lấy thông tin chi tiết nội dung HTML theo id
        public GroupMenuLinkModel GetById(int MenuGroup_ID)
        {
            var groupMenu = LoadDetail(MenuGroup_ID);
            return groupMenu;
        }

        /// <summary>
        /// Lưu thông tin group menu
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public int Save(GroupMenuLinkModel model)
        {
            var idGroupMenu = AppProcessor.ProcedureProvider.Execute(_groupSave,
                DATA_PROVIDER_NAME,
                model.MenuGroup_ID,
                model.Icon,
                model.NameGroup,
                model.IsShow
            );

            return idGroupMenu.GetValueOrDefault(0);
        }

        /// <summary>
        /// Xóa group menu
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public bool Delete(GroupMenuLinkModel model)
        {
            var result = AppProcessor.ProcedureProvider.Execute(_groupDelete, DATA_PROVIDER_NAME, model.MenuGroup_ID);
            return result > 0;
        }
    }
}