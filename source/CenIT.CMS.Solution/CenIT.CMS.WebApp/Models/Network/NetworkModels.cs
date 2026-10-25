using System;
using System.Collections.Generic;

namespace CenIT.CMS.WebApp.Models.Network
{
    // =========================================================================================
    // 1. EMAGAZINE / LONG-FORM VISUAL STORYTELLING MODELS (E10-01)
    // =========================================================================================
    public class EmagazineArticleModel
    {
        public int ArticleId { get; set; }
        public int PortalId { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string CoverImageUrl { get; set; }
        public string CoverVideoUrl { get; set; }
        public string ThemeColor { get; set; } = "#1e293b";
        public string LayoutType { get; set; } = "ParallaxStory";
        public string AudioSoundtrackUrl { get; set; }
        public string ContentHtml { get; set; }
        public string Author { get; set; }
        public string Photographer { get; set; }
        public string Designer { get; set; }
        public int ViewCount { get; set; }
        public bool IsPublished { get; set; } = true;
        public DateTime PublishedDate { get; set; } = DateTime.Now;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }

    public class EmagazineConfigModel
    {
        public Guid? ControlId { get; set; }
        public string ModuleTitle { get; set; } = "Ấn Phẩm Tạp Chí Số (Emagazine)";
        public string ViewTemplate { get; set; } = "_EmagazineGrid";
        public int PageSize { get; set; } = 6;
        public string CustomCssClass { get; set; }
    }

    public class EmagazineViewModel
    {
        public EmagazineConfigModel Config { get; set; }
        public List<EmagazineArticleModel> Articles { get; set; } = new List<EmagazineArticleModel>();
        public EmagazineArticleModel CurrentArticle { get; set; }
        public int TotalRows { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 6;
    }

    // =========================================================================================
    // 2. NETWORK PORTALS & HUB-AND-SPOKE SYNC MODELS (E10-02, E10-03, E10-07)
    // =========================================================================================
    public class NetworkPortalModel
    {
        public int PortalNodeId { get; set; }
        public string PortalCode { get; set; }
        public string PortalName { get; set; }
        public string PortalType { get; set; } = "SO_BAN_NGANH"; // SO_BAN_NGANH, QUAN_HUYEN, DON_VI_TRUC_THUOC
        public string EndpointUrl { get; set; }
        public string ApiToken { get; set; }
        public bool IsSyncEnabled { get; set; } = true;
        public string SyncMode { get; set; } = "AUTO_PULL";
        public int TotalArticlesPublished { get; set; }
        public int MonthlyVisitors { get; set; }
        public decimal ApprovalRatePercent { get; set; } = 95.0m;
        public DateTime? LastSyncDate { get; set; }
        public string Status { get; set; } = "CONNECTED";
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }

    public class NetworkSyncLogModel
    {
        public long SyncLogId { get; set; }
        public int PortalNodeId { get; set; }
        public string PortalCode { get; set; }
        public string PortalName { get; set; }
        public string SyncDirection { get; set; } // PULL_FROM_NODE, PUSH_TO_HUB
        public int ArticlesCount { get; set; }
        public string Status { get; set; } // SUCCESS, FAILED
        public string Message { get; set; }
        public DateTime ExecutedDate { get; set; } = DateTime.Now;
    }

    public class NetworkDashboardViewModel
    {
        public int TotalNodes { get; set; }
        public int TotalNetworkArticles { get; set; }
        public int TotalNetworkVisitors { get; set; }
        public decimal AvgApprovalRate { get; set; }
        public int ActiveNodes { get; set; }
        public List<NetworkPortalModel> TopActivePortals { get; set; } = new List<NetworkPortalModel>();
        public List<NetworkPortalModel> AllPortals { get; set; } = new List<NetworkPortalModel>();
    }

    public class NetworkHubConfigModel
    {
        public Guid? ControlId { get; set; }
        public string ModuleTitle { get; set; } = "Mạng Lưới Cổng Thành Viên & Sơ Đồ Cổng";
        public string ViewTemplate { get; set; } = "_NetworkDashboard";
        public string FilterPortalType { get; set; }
        public string CustomCssClass { get; set; }
    }

    // =========================================================================================
    // 3. ROYALTY MANAGEMENT 3-TIER APPROVAL MODELS (E10-04)
    // =========================================================================================
    public class RoyaltyCategoryModel
    {
        public int CategoryId { get; set; }
        public string CategoryCode { get; set; }
        public string CategoryName { get; set; }
        public decimal BaseRateAmount { get; set; }
        public decimal MinCoefficient { get; set; }
        public decimal MaxCoefficient { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class RoyaltyRecordModel
    {
        public int RecordId { get; set; }
        public int PortalId { get; set; }
        public int ArticleId { get; set; }
        public string ArticleTitle { get; set; }
        public string AuthorName { get; set; }
        public string AuthorBankAccount { get; set; }
        public string AuthorBankName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public decimal BaseRateAmount { get; set; }
        public decimal CoefficientK { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "DRAFT"; // DRAFT, EDITOR_APPROVED, ACCOUNTANT_PAID, REJECTED
        public string ProposedBy { get; set; }
        public DateTime ProposedDate { get; set; } = DateTime.Now;
        public string ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string PaidBy { get; set; }
        public DateTime? PaidDate { get; set; }
        public string Notes { get; set; }
    }

    public class RoyaltyViewModel
    {
        public List<RoyaltyRecordModel> Records { get; set; } = new List<RoyaltyRecordModel>();
        public List<RoyaltyCategoryModel> Categories { get; set; } = new List<RoyaltyCategoryModel>();
        public string FilterStatus { get; set; }
        public decimal TotalPendingAmount { get; set; }
        public decimal TotalApprovedAmount { get; set; }
        public decimal TotalPaidAmount { get; set; }
    }

    // =========================================================================================
    // 4. DIGITAL SIGNATURE USB TOKEN / SMARTCA MODELS (E10-05)
    // =========================================================================================
    public class DigitalSignatureModel
    {
        public int SignatureId { get; set; }
        public int PortalId { get; set; }
        public string TargetType { get; set; } = "ARTICLE";
        public int TargetId { get; set; }
        public string TargetTitle { get; set; }
        public string SignMethod { get; set; } = "USB_TOKEN"; // USB_TOKEN, SMART_CA
        public string SignerName { get; set; }
        public string SignerTitle { get; set; }
        public string SignerOrg { get; set; }
        public string CertificateSerial { get; set; }
        public string CertificateIssuer { get; set; }
        public string ContentHashSha256 { get; set; }
        public string SignatureData { get; set; }
        public DateTime SignedDate { get; set; } = DateTime.Now;
        public bool IsValid { get; set; } = true;
        public string VerificationMessage { get; set; }
    }

    public class SignActionRequest
    {
        public string TargetType { get; set; }
        public int TargetId { get; set; }
        public string TargetTitle { get; set; }
        public string SignMethod { get; set; }
        public string SignerName { get; set; }
        public string SignerTitle { get; set; }
        public string SignerOrg { get; set; }
        public string CertificateSerial { get; set; }
        public string CertificateIssuer { get; set; }
        public string ContentToSign { get; set; }
    }

    public class SignActionResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public DigitalSignatureModel Signature { get; set; }
    }

    // =========================================================================================
    // 5. RSS CRAWLER 2.0 MODELS (E10-06)
    // =========================================================================================
    public class CrawlerFeedModel
    {
        public int FeedId { get; set; }
        public string FeedName { get; set; }
        public string FeedUrl { get; set; }
        public string SourceOrg { get; set; }
        public string TargetCategory { get; set; }
        public int CheckIntervalMinutes { get; set; } = 60;
        public bool AutoPublish { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? LastCrawlDate { get; set; }
        public int TotalItemsFetched { get; set; }
    }

    public class CrawlerItemModel
    {
        public long ItemId { get; set; }
        public int FeedId { get; set; }
        public string FeedName { get; set; }
        public string SourceOrg { get; set; }
        public string OriginalTitle { get; set; }
        public string OriginalUrl { get; set; }
        public string Summary { get; set; }
        public string ContentHtml { get; set; }
        public string ThumbnailUrl { get; set; }
        public string Author { get; set; }
        public DateTime? OriginalPublishedDate { get; set; }
        public string Status { get; set; } = "PENDING"; // PENDING, APPROVED, REJECTED
        public DateTime ImportedDate { get; set; } = DateTime.Now;
        public DateTime? ApprovedDate { get; set; }
        public string ApprovedBy { get; set; }
    }

    // =========================================================================================
    // 6. VISUAL SITEMAP MODELS (E10-07)
    // =========================================================================================
    public class VisualSitemapNodeModel
    {
        public string NodeId { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public string Category { get; set; } // HUB, SO_BAN_NGANH, QUAN_HUYEN, CHUYEN_NGANH, TIEN_ICH
        public string IconClass { get; set; }
        public string BadgeText { get; set; }
        public List<VisualSitemapNodeModel> Children { get; set; } = new List<VisualSitemapNodeModel>();
    }
}
