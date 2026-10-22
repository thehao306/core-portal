using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CenIT.CMS.WebApp.Models.Navigation;

namespace CenIT.CMS.WebApp.Areas.Controls.Models
{
    /// <summary>
    /// [P4 NAV-02 / MOD-10] Cấu hình Module NavigationControl (Menu cây, Accordion, Liên kết nhanh, Footer Links).
    /// </summary>
    public class NavigationConfigModel
    {
        public NavigationConfigModel()
        {
            ListMenuItems = new List<MenuItemModel>();
        }

        public Guid? PanelId { get; set; }
        public Guid? ControlId { get; set; }

        [Display(Name = "Nguồn dữ liệu Menu")]
        public string SourceType { get; set; } = "Pages"; // Pages, Categories, CustomMenu, QuickLinks

        [Display(Name = "Vị trí / Kiểu Menu")]
        public string MenuLocation { get; set; } = "VERTICAL"; // VERTICAL, HORIZONTAL, FOOTER

        [Display(Name = "Mục cha gốc (Root Parent ID)")]
        public string RootParentId { get; set; } = "";

        [Display(Name = "Độ sâu phân cấp tối đa (0 = Không giới hạn)")]
        public int MaxDepth { get; set; } = 3;

        [Display(Name = "Mẫu giao diện (ViewTemplate)")]
        public string ViewTemplate { get; set; } = "_TreeMenu"; // _TreeMenu, _AccordionMenu, _QuickLinks, _FooterLinks

        [Display(Name = "Tiêu đề tùy biến")]
        public string CustomTitle { get; set; } = "Danh mục";

        [Display(Name = "CSS Class bổ sung")]
        public string CssClass { get; set; } = "";

        [Display(Name = "Hiển thị biểu tượng Icon")]
        public bool ShowIcons { get; set; } = true;

        public List<MenuItemModel> ListMenuItems { get; set; }
    }
}
