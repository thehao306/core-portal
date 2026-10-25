using System;
using System.Collections.Generic;
using CenIT.CMS.WebApp.Areas.Controls.Models;

namespace CenIT.CMS.WebApp.Models.CitizenServices
{
    public class BaseCitizenControlConfig
    {
        public Guid? ControlId { get; set; }
        public Guid? PanelId { get; set; }
        public string ControlTitle { get; set; }
        public string ViewTemplate { get; set; }
    }

    // -------------------------------------------------------------
    // E7-01: DANH BẠ ĐIỆN TỬ & SƠ ĐỒ TỔ CHỨC
    // -------------------------------------------------------------
    public class DepartmentItem
    {
        public int DepartmentId { get; set; }
        public int PortalId { get; set; }
        public string DepartmentName { get; set; }
        public string ShortName { get; set; }
        public int? ParentId { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public int OrderNo { get; set; }
        public bool IsActive { get; set; }
        public int OfficerCount { get; set; }
        public List<DepartmentItem> Children { get; set; } = new List<DepartmentItem>();
        public List<OfficerItem> Officers { get; set; } = new List<OfficerItem>();
    }

    public class OfficerItem
    {
        public int OfficerId { get; set; }
        public int PortalId { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string FullName { get; set; }
        public string PositionTitle { get; set; }
        public string PhoneNumber { get; set; }
        public string ExtensionNumber { get; set; }
        public string Email { get; set; }
        public string AvatarUrl { get; set; }
        public string DutyDescription { get; set; }
        public int OrderNo { get; set; }
        public bool IsActive { get; set; }
    }

    public class OrganizationConfigModel : BaseCitizenControlConfig
    {
        public int? RootDeptId { get; set; }
        public bool ShowOfficers { get; set; } = true;
        public string Keyword { get; set; }
    }

    // -------------------------------------------------------------
    // E7-02: LỊCH TIẾP CÔNG DÂN ĐỊNH KỲ
    // -------------------------------------------------------------
    public class CitizenReceptionItem
    {
        public int ReceptionId { get; set; }
        public int PortalId { get; set; }
        public DateTime ReceptionDate { get; set; }
        public string TimeSlot { get; set; }
        public int? LeaderId { get; set; }
        public string LeaderName { get; set; }
        public string RoomLocation { get; set; }
        public int Status { get; set; } // 0=Chờ tiếp, 1=Đang tiếp, 2=Đã hoàn thành, 3=Hoãn
        public string CitizenName { get; set; }
        public string CitizenIdCard { get; set; }
        public string CitizenAddress { get; set; }
        public string CitizenPhone { get; set; }
        public string PetitionSummary { get; set; }
        public string ResultSummary { get; set; }
        public string AssignedOfficer { get; set; }
        public string AttachedFiles { get; set; }
        public DateTime CreatedDate { get; set; }

        public string StatusText
        {
            get
            {
                switch (Status)
                {
                    case 0: return "Chờ tiếp";
                    case 1: return "Đang tiếp";
                    case 2: return "Đã hoàn thành";
                    case 3: return "Tạm hoãn";
                    default: return "Chưa xác định";
                }
            }
        }
    }

    public class CitizenReceptionConfigModel : BaseCitizenControlConfig
    {
        public int? DefaultMonth { get; set; }
        public int? DefaultYear { get; set; }
        public int? FilterStatus { get; set; }
    }

    // -------------------------------------------------------------
    // E7-03: LẤY Ý KIẾN DỰ THẢO VĂN BẢN
    // -------------------------------------------------------------
    public class DraftDocumentItem
    {
        public int DraftId { get; set; }
        public int PortalId { get; set; }
        public string DocumentTitle { get; set; }
        public string DocumentCode { get; set; }
        public string Description { get; set; }
        public string IssuingBody { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string DraftFileUrl { get; set; }
        public int Status { get; set; } // 0=Nháp, 1=Đang lấy ý kiến, 2=Đã kết thúc, 3=Lưu trữ
        public int TotalComments { get; set; }
        public DateTime CreatedDate { get; set; }
        public List<DraftArticleItem> Articles { get; set; } = new List<DraftArticleItem>();
        public List<DraftCommentItem> Comments { get; set; } = new List<DraftCommentItem>();

        public bool IsExpired => DateTime.Now > EndDate;
    }

    public class DraftArticleItem
    {
        public int ArticleId { get; set; }
        public int DraftId { get; set; }
        public string ChapterNumber { get; set; }
        public string ArticleNumber { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int OrderNo { get; set; }
    }

    public class DraftCommentItem
    {
        public int CommentId { get; set; }
        public int DraftId { get; set; }
        public int? ArticleId { get; set; }
        public string SenderName { get; set; }
        public string SenderEmail { get; set; }
        public string SenderPhone { get; set; }
        public string SenderOrganization { get; set; }
        public string CommentContent { get; set; }
        public string ProposedAmendment { get; set; }
        public string AttachmentUrl { get; set; }
        public bool IsApproved { get; set; }
        public string AdminResponse { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class DraftDocumentConfigModel : BaseCitizenControlConfig
    {
        public int? DraftId { get; set; }
        public int PageSize { get; set; } = 10;
        public bool AllowAnonymousComments { get; set; } = true;
    }

    // -------------------------------------------------------------
    // E7-04: ĐỐI THOẠI TRỰC TUYẾN
    // -------------------------------------------------------------
    public class DialogSessionItem
    {
        public int SessionId { get; set; }
        public int PortalId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string BannerUrl { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int Status { get; set; } // 0=Sắp diễn ra, 1=Đang diễn ra, 2=Đã kết thúc
        public string Organizer { get; set; }
        public List<SessionGuestItem> Guests { get; set; } = new List<SessionGuestItem>();
        public List<DialogQuestionItem> Questions { get; set; } = new List<DialogQuestionItem>();

        public string StatusBadge
        {
            get
            {
                switch (Status)
                {
                    case 0: return "badge-warning";
                    case 1: return "badge-success";
                    case 2: return "badge-secondary";
                    default: return "badge-info";
                }
            }
        }

        public string StatusText
        {
            get
            {
                switch (Status)
                {
                    case 0: return "Sắp diễn ra";
                    case 1: return "Đang trực tiếp";
                    case 2: return "Đã kết thúc";
                    default: return "";
                }
            }
        }
    }

    public class SessionGuestItem
    {
        public int GuestId { get; set; }
        public int SessionId { get; set; }
        public string FullName { get; set; }
        public string PositionTitle { get; set; }
        public string Organization { get; set; }
        public string AvatarUrl { get; set; }
        public string Biography { get; set; }
        public int OrderNo { get; set; }
    }

    public class DialogQuestionItem
    {
        public int QuestionId { get; set; }
        public int SessionId { get; set; }
        public string SenderName { get; set; }
        public string SenderAddress { get; set; }
        public string QuestionContent { get; set; }
        public int? GuestId { get; set; }
        public string GuestName { get; set; }
        public string GuestAvatar { get; set; }
        public string AnswerContent { get; set; }
        public string AnsweredBy { get; set; }
        public DateTime? AnsweredTime { get; set; }
        public bool IsAnswered { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class OnlineDialogConfigModel : BaseCitizenControlConfig
    {
        public int? SessionId { get; set; }
        public int AutoRefreshSeconds { get; set; } = 30;
    }

    // -------------------------------------------------------------
    // E7-05: THƯ VIỆN AUDIO / PODCAST
    // -------------------------------------------------------------
    public class AudioItem
    {
        public int AudioId { get; set; }
        public int PortalId { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string AudioUrl { get; set; }
        public string ThumbnailUrl { get; set; }
        public string Duration { get; set; }
        public string AuthorName { get; set; }
        public string Broadcaster { get; set; }
        public DateTime BroadcastDate { get; set; }
        public bool IsExternalStream { get; set; }
        public int ListenCount { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class AudioPlayerConfigModel : BaseCitizenControlConfig
    {
        public int? CategoryId { get; set; }
        public int TopCount { get; set; } = 10;
        public bool AutoPlay { get; set; } = false;
    }

    // -------------------------------------------------------------
    // E7-06: DÒNG SỰ KIỆN TIMELINE EVENTS
    // -------------------------------------------------------------
    public class TimelineEventItem
    {
        public int EventId { get; set; }
        public int PortalId { get; set; }
        public string EventName { get; set; }
        public string Slug { get; set; }
        public string Description { get; set; }
        public string BannerUrl { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<TimelineMilestoneItem> Milestones { get; set; } = new List<TimelineMilestoneItem>();
    }

    public class TimelineMilestoneItem
    {
        public int MilestoneId { get; set; }
        public int EventId { get; set; }
        public DateTime MilestoneDate { get; set; }
        public string MilestoneTitle { get; set; }
        public string Description { get; set; }
        public string ArticleIds { get; set; }
        public string CoverImage { get; set; }
        public int OrderNo { get; set; }
    }

    public class TimelineConfigModel : BaseCitizenControlConfig
    {
        public int? EventId { get; set; }
    }

    // -------------------------------------------------------------
    // E7-07: NHẮN TIN SMS BRANDNAME CHỈ ĐẠO ĐIỀU HÀNH
    // -------------------------------------------------------------
    public class SMSGatewayItem
    {
        public int GatewayId { get; set; }
        public int PortalId { get; set; }
        public string GatewayName { get; set; }
        public string Brandname { get; set; }
        public string ApiEndpoint { get; set; }
        public string ApiKey { get; set; }
        public string ApiSecret { get; set; }
        public bool IsSandbox { get; set; }
        public bool IsActive { get; set; }
    }

    public class SMSBroadcastItem
    {
        public int BroadcastId { get; set; }
        public int PortalId { get; set; }
        public int? GatewayId { get; set; }
        public string GatewayName { get; set; }
        public string Brandname { get; set; }
        public string MessageContent { get; set; }
        public string RecipientPhone { get; set; }
        public string RecipientName { get; set; }
        public int Status { get; set; } // 0=Chờ gửi, 1=Thành công, 2=Thất bại
        public string ResponseMessage { get; set; }
        public DateTime SentDate { get; set; }
        public string SentBy { get; set; }
    }

    public class SMSBrandnameConfigModel : BaseCitizenControlConfig
    {
        public int TopCount { get; set; } = 5;
    }

    // -------------------------------------------------------------
    // E7-08: DYNAMIC FORM BUILDER
    // -------------------------------------------------------------
    public class DynamicFormItem
    {
        public int FormId { get; set; }
        public int PortalId { get; set; }
        public string FormCode { get; set; }
        public string FormTitle { get; set; }
        public string Description { get; set; }
        public string SuccessMessage { get; set; }
        public string SubmitButtonText { get; set; }
        public bool RequiresCaptcha { get; set; }
        public string EmailNotification { get; set; }
        public bool IsActive { get; set; }
        public List<DynamicFormFieldItem> Fields { get; set; } = new List<DynamicFormFieldItem>();
    }

    public class DynamicFormFieldItem
    {
        public int FieldId { get; set; }
        public int FormId { get; set; }
        public string FieldKey { get; set; }
        public string FieldLabel { get; set; }
        public string FieldType { get; set; } // text, textarea, select, radio, checkbox, date, file, email, number
        public string Placeholder { get; set; }
        public string DefaultValue { get; set; }
        public string OptionsJson { get; set; }
        public bool IsRequired { get; set; }
        public string ValidationRegex { get; set; }
        public string ErrorMessage { get; set; }
        public int ColumnWidth { get; set; }
        public int OrderNo { get; set; }

        public string[] GetOptions()
        {
            if (string.IsNullOrWhiteSpace(OptionsJson)) return new string[0];
            return OptionsJson.Split(new[] { '|', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        }
    }

    public class DynamicFormConfigModel : BaseCitizenControlConfig
    {
        public string FormCode { get; set; }
    }

    // -------------------------------------------------------------
    // E7-09: ĐỐI TÁC LIÊN KẾT
    // -------------------------------------------------------------
    public class PartnerItem
    {
        public int PartnerId { get; set; }
        public int PortalId { get; set; }
        public string PartnerName { get; set; }
        public int PartnerType { get; set; } // 0=Cơ quan nhà nước, 1=Đối tác chiến lược, 2=Đơn vị thành viên, 3=Nhà tài trợ
        public string LogoUrl { get; set; }
        public string WebsiteUrl { get; set; }
        public string Description { get; set; }
        public int OrderNo { get; set; }

        public string PartnerTypeName
        {
            get
            {
                switch (PartnerType)
                {
                    case 0: return "Cơ quan Nhà nước";
                    case 1: return "Đối tác Chiến lược";
                    case 2: return "Đơn vị Thành viên";
                    case 3: return "Nhà Tài trợ";
                    default: return "Khác";
                }
            }
        }
    }

    public class PartnerConfigModel : BaseCitizenControlConfig
    {
        public int? PartnerType { get; set; }
        public int MaxItems { get; set; } = 20;
        public bool AutoPlay { get; set; } = true;
    }
}
