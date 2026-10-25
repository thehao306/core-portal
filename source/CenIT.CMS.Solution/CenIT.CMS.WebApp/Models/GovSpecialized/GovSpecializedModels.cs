using System;
using System.Collections.Generic;

namespace CenIT.CMS.WebApp.Models.GovSpecialized
{
    // ==========================================
    // BASE CONFIG MODEL FOR GOV SPECIALIZED
    // ==========================================
    public class BaseGovControlConfig
    {
        public Guid? ControlId { get; set; }
        public Guid? PanelId { get; set; }
        public string ControlTitle { get; set; }
        public string ViewTemplate { get; set; }
        public string ModuleTitle { get; set; }
        public int PageSize { get; set; } = 10;
        public bool ShowHeader { get; set; } = true;
        public string CustomCssClass { get; set; }
    }

    // ==========================================
    // 1. [E8-01] CÔNG KHAI NGÂN SÁCH (BUDGET)
    // ==========================================
    public class BudgetConfigModel : BaseGovControlConfig
    {
        public int DefaultYear { get; set; } = DateTime.Now.Year;
        public int DefaultCategoryId { get; set; }
    }

    public class BudgetItemDetailModel
    {
        public int DetailId { get; set; }
        public int ReportId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string ItemType { get; set; } // THU, CHI
        public string Unit { get; set; }
        public decimal EstimateAmount { get; set; }
        public decimal ExecutionAmount { get; set; }
        public decimal ComparePercent { get; set; }
        public string Notes { get; set; }
        public int SortOrder { get; set; }
    }

    public class BudgetReportModel
    {
        public int ReportId { get; set; }
        public int YearId { get; set; }
        public int BudgetYear { get; set; }
        public int CategoryId { get; set; }
        public string CategoryCode { get; set; }
        public string CategoryName { get; set; }
        public string Title { get; set; }
        public string DocNumber { get; set; }
        public DateTime? IssueDate { get; set; }
        public string Signer { get; set; }
        public string Summary { get; set; }
        public string XmlData { get; set; }
        public string AttachFile { get; set; }
        public decimal TotalEstimate { get; set; }
        public decimal TotalExecution { get; set; }
        public bool IsPublished { get; set; }
        public DateTime? CreatedDate { get; set; }
        public List<BudgetItemDetailModel> Items { get; set; } = new List<BudgetItemDetailModel>();
    }

    public class BudgetViewModel
    {
        public BudgetConfigModel Config { get; set; }
        public List<BudgetReportModel> Reports { get; set; } = new List<BudgetReportModel>();
        public BudgetReportModel CurrentReport { get; set; }
        public int SelectedYear { get; set; }
        public int SelectedCategoryId { get; set; }
        public string SearchKeyword { get; set; }
    }

    // ==========================================
    // 2. [E8-02] BẢN ĐỒ QUY HOẠCH SỐ HÓA (GIS)
    // ==========================================
    public class PlanningConfigModel : BaseGovControlConfig
    {
        public int DefaultTypeId { get; set; }
        public bool EnableInteractiveMap { get; set; } = true;
    }

    public class PlanningZoneModel
    {
        public int ZoneId { get; set; }
        public int PlanningId { get; set; }
        public string ZoneCode { get; set; }
        public string ZoneName { get; set; }
        public string LandUseType { get; set; }
        public int MaxFloors { get; set; }
        public decimal HeightLimit { get; set; }
        public decimal DensityPercent { get; set; }
        public string PolygonGeoJson { get; set; }
        public string Notes { get; set; }
    }

    public class PlanningModel
    {
        public int PlanningId { get; set; }
        public int TypeId { get; set; }
        public string TypeCode { get; set; }
        public string TypeName { get; set; }
        public string ProjectName { get; set; }
        public string DecisionNumber { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string Approver { get; set; }
        public string Location { get; set; }
        public decimal AreaHectare { get; set; }
        public string Scale { get; set; }
        public decimal CenterLat { get; set; }
        public decimal CenterLng { get; set; }
        public int ZoomLevel { get; set; }
        public string GeoJsonData { get; set; }
        public string CadFilePath { get; set; }
        public string PdfFilePath { get; set; }
        public string Thumbnail { get; set; }
        public string Description { get; set; }
        public int Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public List<PlanningZoneModel> Zones { get; set; } = new List<PlanningZoneModel>();
    }

    public class PlanningViewModel
    {
        public PlanningConfigModel Config { get; set; }
        public List<PlanningModel> Plannings { get; set; } = new List<PlanningModel>();
        public PlanningModel CurrentPlanning { get; set; }
        public int SelectedTypeId { get; set; }
        public string SearchKeyword { get; set; }
    }

    // ==========================================
    // 3. [E8-03] DOANH NGHIỆP ĐỊA PHƯƠNG
    // ==========================================
    public class EnterpriseConfigModel : BaseGovControlConfig
    {
        public int DefaultIndustryId { get; set; }
    }

    public class EnterpriseModel
    {
        public int EnterpriseId { get; set; }
        public string TaxCode { get; set; }
        public string EnterpriseName { get; set; }
        public string ShortName { get; set; }
        public string LegalRepresentative { get; set; }
        public int IndustryId { get; set; }
        public string IndustryCode { get; set; }
        public string IndustryName { get; set; }
        public string Address { get; set; }
        public string DistrictName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public decimal CharterCapital { get; set; }
        public DateTime? EstablishedDate { get; set; }
        public string ActiveStatus { get; set; }
        public string Notes { get; set; }
        public DateTime? CreatedDate { get; set; }
    }

    public class EnterpriseViewModel
    {
        public EnterpriseConfigModel Config { get; set; }
        public List<EnterpriseModel> Enterprises { get; set; } = new List<EnterpriseModel>();
        public EnterpriseModel CurrentEnterprise { get; set; }
        public int SelectedIndustryId { get; set; }
        public string SelectedDistrict { get; set; }
        public string SearchKeyword { get; set; }
    }

    // ==========================================
    // 4. [E8-04] DỰ ÁN ĐẦU TƯ CÔNG & GIẢI NGÂN
    // ==========================================
    public class PublicProjectConfigModel : BaseGovControlConfig
    {
        public int DefaultGroupId { get; set; }
    }

    public class ProjectMilestoneModel
    {
        public int MilestoneId { get; set; }
        public int ProjectId { get; set; }
        public DateTime MilestoneDate { get; set; }
        public string MilestoneTitle { get; set; }
        public decimal PlanAmount { get; set; }
        public decimal ActualDisbursed { get; set; }
        public string ProgressNote { get; set; }
        public int SortOrder { get; set; }
    }

    public class InvestmentProjectModel
    {
        public int ProjectId { get; set; }
        public string ProjectCode { get; set; }
        public string ProjectName { get; set; }
        public int GroupId { get; set; }
        public string GroupCode { get; set; }
        public string GroupName { get; set; }
        public string InvestorName { get; set; }
        public string Location { get; set; }
        public decimal TotalInvestment { get; set; }
        public decimal StateBudgetShare { get; set; }
        public decimal OtherBudgetShare { get; set; }
        public int? StartYear { get; set; }
        public int? EndYear { get; set; }
        public decimal ProgressPercent { get; set; }
        public decimal DisbursedAmount { get; set; }
        public string CurrentPhase { get; set; }
        public string FileAttach { get; set; }
        public string Description { get; set; }
        public int Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public List<ProjectMilestoneModel> Milestones { get; set; } = new List<ProjectMilestoneModel>();
    }

    public class PublicProjectViewModel
    {
        public PublicProjectConfigModel Config { get; set; }
        public List<InvestmentProjectModel> Projects { get; set; } = new List<InvestmentProjectModel>();
        public InvestmentProjectModel CurrentProject { get; set; }
        public int SelectedGroupId { get; set; }
        public string SearchKeyword { get; set; }
    }

    // ==========================================
    // 5. [E8-05] ĐỀ TÀI KHOA HỌC CÔNG NGHỆ
    // ==========================================
    public class ScienceTopicConfigModel : BaseGovControlConfig
    {
        public int DefaultCategoryId { get; set; }
        public int DefaultFieldId { get; set; }
    }

    public class ScienceTopicModel
    {
        public int TopicId { get; set; }
        public string TopicCode { get; set; }
        public string TopicName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryCode { get; set; }
        public string CategoryName { get; set; }
        public int FieldId { get; set; }
        public string FieldCode { get; set; }
        public string FieldName { get; set; }
        public string LeaderName { get; set; }
        public string LeaderTitle { get; set; }
        public string HostOrganization { get; set; }
        public decimal TotalBudget { get; set; }
        public int DurationMonths { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string AcceptanceRating { get; set; }
        public string Abstract { get; set; }
        public string PracticalApplication { get; set; }
        public string ResultDocuments { get; set; }
        public int Status { get; set; }
        public DateTime? CreatedDate { get; set; }
    }

    public class ScienceTopicViewModel
    {
        public ScienceTopicConfigModel Config { get; set; }
        public List<ScienceTopicModel> Topics { get; set; } = new List<ScienceTopicModel>();
        public ScienceTopicModel CurrentTopic { get; set; }
        public int SelectedCategoryId { get; set; }
        public int SelectedFieldId { get; set; }
        public string SearchKeyword { get; set; }
    }

    // ==========================================
    // 6. [E8-06] THỦ TỤC HÀNH CHÍNH & DVC
    // ==========================================
    public class AdminProcedureConfigModel : BaseGovControlConfig
    {
        public int DefaultAgencyId { get; set; }
        public int DefaultFieldId { get; set; }
        public int DefaultLevelType { get; set; }
    }

    public class ProcedureFormAttachment
    {
        public string FormName { get; set; }
        public string DownloadUrl { get; set; }
    }

    public class AdminProcedureModel
    {
        public int ProcedureId { get; set; }
        public string ProcedureCode { get; set; }
        public string ProcedureName { get; set; }
        public int AgencyId { get; set; }
        public string AgencyCode { get; set; }
        public string AgencyName { get; set; }
        public int FieldId { get; set; }
        public string FieldCode { get; set; }
        public string FieldName { get; set; }
        public int LevelType { get; set; } // 1: Một phần, 2: Toàn trình
        public string ExecutionTime { get; set; }
        public string FeeText { get; set; }
        public string ApplicationFormsJson { get; set; }
        public string ProcessStepsHtml { get; set; }
        public string LegalBasisHtml { get; set; }
        public string OnlineServiceUrl { get; set; }
        public int Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public List<ProcedureFormAttachment> Attachments { get; set; } = new List<ProcedureFormAttachment>();
    }

    public class AdminProcedureViewModel
    {
        public AdminProcedureConfigModel Config { get; set; }
        public List<AdminProcedureModel> Procedures { get; set; } = new List<AdminProcedureModel>();
        public AdminProcedureModel CurrentProcedure { get; set; }
        public int SelectedAgencyId { get; set; }
        public int SelectedFieldId { get; set; }
        public int SelectedLevelType { get; set; }
        public string SearchKeyword { get; set; }
    }

    // ==========================================
    // 7. [E8-07] CÔNG BÁO ĐIỆN TỬ & FLIPBOOK
    // ==========================================
    public class OfficialGazetteConfigModel : BaseGovControlConfig
    {
        public int DefaultYear { get; set; } = DateTime.Now.Year;
    }

    public class GazetteArticleModel
    {
        public int ArticleId { get; set; }
        public int IssueId { get; set; }
        public string DocumentNumber { get; set; }
        public DateTime? IssueDate { get; set; }
        public string Signer { get; set; }
        public string Organization { get; set; }
        public string Title { get; set; }
        public string Summary { get; set; }
        public int StartPage { get; set; }
        public int SortOrder { get; set; }
    }

    public class GazetteIssueModel
    {
        public int IssueId { get; set; }
        public string IssueNumber { get; set; }
        public int Year { get; set; }
        public DateTime IssueDate { get; set; }
        public string Title { get; set; }
        public string CoverImage { get; set; }
        public string PdfFilePath { get; set; }
        public int TotalPages { get; set; }
        public string Description { get; set; }
        public DateTime? CreatedDate { get; set; }
        public List<GazetteArticleModel> Articles { get; set; } = new List<GazetteArticleModel>();
    }

    public class OfficialGazetteViewModel
    {
        public OfficialGazetteConfigModel Config { get; set; }
        public List<GazetteIssueModel> Issues { get; set; } = new List<GazetteIssueModel>();
        public GazetteIssueModel CurrentIssue { get; set; }
        public int SelectedYear { get; set; }
        public string SearchKeyword { get; set; }
    }
}
