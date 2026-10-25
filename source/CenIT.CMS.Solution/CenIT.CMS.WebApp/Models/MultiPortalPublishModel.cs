using System;
using System.Collections.Generic;

namespace CenIT.CMS.WebApp.Models
{
    public class MultiPortalPublishItemModel
    {
        public int PortalId { get; set; }
        public string PortalCode { get; set; }
        public string PortalName { get; set; }
        public string DefaultLanguage { get; set; }
        public string HomeDirectory { get; set; }
        public string PrimaryHttpAlias { get; set; }
        public bool IsSelected { get; set; }
        public int ApprovalStatus { get; set; } = 1;
        public int? TargetCatId { get; set; }
        public bool IsPrimaryPortal { get; set; }
        public DateTime? PublishedDate { get; set; }
    }

    public class MultiPortalPublishWidgetModel
    {
        public string ContentType { get; set; } = "News";
        public long ContentId { get; set; }
        public int ScopeMode { get; set; } = 1; // 0: CurrentPortal, 1: SelectedPortals, 2: AllPortals
        public string SelectedPortalIdsCsv { get; set; } = "0";
        public List<MultiPortalPublishItemModel> Portals { get; set; } = new List<MultiPortalPublishItemModel>();
    }
}
