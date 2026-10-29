using System;
using System.Collections.Generic;

namespace CenIT.CMS.WebApp.Models.Navigation
{
    /// <summary>
    /// [P4 NAV-01] Mô hình phần tử Menu đa cấp chuẩn DotNetNuke.
    /// Hỗ trợ cả Page động (Sys_Pages) và Menu tuỳ biến (TU_Menu_Header).
    /// </summary>
    public class MenuItemModel
    {
        public MenuItemModel()
        {
            Children = new List<MenuItemModel>();
            Target = "_self";
        }

        public string Id { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public string Icon { get; set; }
        /// <summary>
        /// 1: Only Icon, 2: Only Text (ẩn icon), 3: Both Icon & Text
        /// </summary>
        public int? IsShowIcon { get; set; } = 2;
        public string Target { get; set; } = "_self";
        public double Position { get; set; }
        public int Level { get; set; }
        public string ParentId { get; set; }
        public Guid? PageId { get; set; }
        public byte PageType { get; set; } = 0; // 0: Content, 1: Redirect, 2: Group Header
        public bool IsActive { get; set; }
        public bool HasChildren => Children != null && Children.Count > 0;
        public List<MenuItemModel> Children { get; set; }
        public string MenuLocation { get; set; } = "HORIZONTAL"; // HORIZONTAL, VERTICAL, FOOTER, MOBILE
        public string CssClass { get; set; }
        public bool IsExternal { get; set; }
        public bool ShowInMenu { get; set; } = true;
        public int PortalId { get; set; } = 0;
    }
}
