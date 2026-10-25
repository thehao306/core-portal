using System.Collections.Generic;

namespace CenIT.CMS.WebApp.Models.Navigation
{
    /// <summary>
    /// [P4 NAV-04..05] Phần tử Breadcrumb đơn lẻ phục vụ hiển thị thanh điều hướng và Schema.org.
    /// </summary>
    public class BreadcrumbItem
    {
        public string Title { get; set; }
        public string Url { get; set; }
        public bool IsActive { get; set; }
        public int Position { get; set; }
        public string Icon { get; set; }
    }

    /// <summary>
    /// [P4 NAV-04..05] Kết quả sinh Breadcrumb gồm cả HTML và Schema.org JSON-LD.
    /// </summary>
    public class BreadcrumbResult
    {
        public BreadcrumbResult()
        {
            Items = new List<BreadcrumbItem>();
            Html = string.Empty;
            JsonLd = string.Empty;
        }

        public List<BreadcrumbItem> Items { get; set; }
        public string Html { get; set; }
        public string JsonLd { get; set; }
    }
}
