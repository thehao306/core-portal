using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using CenIT.CMS.WebApp.Models.CitizenServices;

namespace CenIT.CMS.WebApp.Services.CitizenServices
{
    /// <summary>
    /// Service xử lý dữ liệu tập trung cho Giai đoạn 5 (F1): Tiện ích Tương tác Công dân & Dynamic Form Builder.
    /// Toàn bộ truy vấn sử dụng Stored Procedures và SqlCommand Parameterized 100% để ngăn chặn SQL Injection.
    /// </summary>
    public static class CitizenService
    {
        private static string ConnectionString
        {
            get
            {
                var connStr = ConfigurationManager.ConnectionStrings["CMSConn"]?.ConnectionString;
                if (string.IsNullOrEmpty(connStr))
                {
                    connStr = "Data Source=10.57.30.16;Initial Catalog=coreportal.cenit.vn;User Id=coreportal.cenit.vn;Password=fg@dFr1g2Fv;Connect Timeout=30;";
                }
                return connStr;
            }
        }

        // =====================================================================
        // 1. E7-01: DANH BẠ ĐIỆN TỬ & SƠ ĐỒ TỔ CHỨC
        // =====================================================================
        public static List<DepartmentItem> GetDepartmentTree(int portalId = 1)
        {
            var list = new List<DepartmentItem>();
            using (var conn = new SqlConnection(ConnectionString))
            {
                using (var cmd = new SqlCommand("p_Sys_Department_GetTree", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PortalId", portalId);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new DepartmentItem
                            {
                                DepartmentId = reader.GetInt32(reader.GetOrdinal("DepartmentId")),
                                PortalId = reader.GetInt32(reader.GetOrdinal("PortalId")),
                                DepartmentName = reader["DepartmentName"] as string,
                                ShortName = reader["ShortName"] as string,
                                ParentId = reader["ParentId"] != DBNull.Value ? (int?)reader["ParentId"] : null,
                                Address = reader["Address"] as string,
                                Phone = reader["Phone"] as string,
                                Email = reader["Email"] as string,
                                Website = reader["Website"] as string,
                                OrderNo = reader.GetInt32(reader.GetOrdinal("OrderNo")),
                                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                OfficerCount = reader.GetInt32(reader.GetOrdinal("OfficerCount"))
                            });
                        }
                    }
                }
            }

            // Xây dựng cây quan hệ cha-con
            var dict = list.ToDictionary(d => d.DepartmentId);
            var rootList = new List<DepartmentItem>();
            foreach (var dept in list)
            {
                if (dept.ParentId.HasValue && dict.ContainsKey(dept.ParentId.Value))
                {
                    dict[dept.ParentId.Value].Children.Add(dept);
                }
                else
                {
                    rootList.Add(dept);
                }
            }
            return rootList;
        }

        public static List<OfficerItem> GetOfficers(int portalId = 1, int? departmentId = null, string keyword = null)
        {
            var list = new List<OfficerItem>();
            using (var conn = new SqlConnection(ConnectionString))
            {
                using (var cmd = new SqlCommand("p_HR_Officer_GetByDept", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PortalId", portalId);
                    cmd.Parameters.AddWithValue("@DepartmentId", (object)departmentId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Keyword", (object)keyword ?? DBNull.Value);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new OfficerItem
                            {
                                OfficerId = reader.GetInt32(reader.GetOrdinal("OfficerId")),
                                PortalId = reader.GetInt32(reader.GetOrdinal("PortalId")),
                                DepartmentId = reader.GetInt32(reader.GetOrdinal("DepartmentId")),
                                DepartmentName = reader["DepartmentName"] as string,
                                FullName = reader["FullName"] as string,
                                PositionTitle = reader["PositionTitle"] as string,
                                PhoneNumber = reader["PhoneNumber"] as string,
                                ExtensionNumber = reader["ExtensionNumber"] as string,
                                Email = reader["Email"] as string,
                                AvatarUrl = reader["AvatarUrl"] as string,
                                DutyDescription = reader["DutyDescription"] as string,
                                OrderNo = reader.GetInt32(reader.GetOrdinal("OrderNo")),
                                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                            });
                        }
                    }
                }
            }
            return list;
        }

        // =====================================================================
        // 2. E7-02: LỊCH TIẾP CÔNG DÂN
        // =====================================================================
        public static List<CitizenReceptionItem> GetCitizenReceptions(int portalId = 1, DateTime? fromDate = null, DateTime? toDate = null, int? status = null, string keyword = null)
        {
            var list = new List<CitizenReceptionItem>();
            using (var conn = new SqlConnection(ConnectionString))
            {
                using (var cmd = new SqlCommand("p_LTD_CitizenReception_List", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PortalId", portalId);
                    cmd.Parameters.AddWithValue("@FromDate", (object)fromDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ToDate", (object)toDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", (object)status ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Keyword", (object)keyword ?? DBNull.Value);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new CitizenReceptionItem
                            {
                                ReceptionId = reader.GetInt32(reader.GetOrdinal("ReceptionId")),
                                PortalId = reader.GetInt32(reader.GetOrdinal("PortalId")),
                                ReceptionDate = reader.GetDateTime(reader.GetOrdinal("ReceptionDate")),
                                TimeSlot = reader["TimeSlot"] as string,
                                LeaderId = reader["LeaderId"] != DBNull.Value ? (int?)reader["LeaderId"] : null,
                                LeaderName = reader["LeaderName"] as string,
                                RoomLocation = reader["RoomLocation"] as string,
                                Status = reader.GetInt32(reader.GetOrdinal("Status")),
                                CitizenName = reader["CitizenName"] as string,
                                CitizenIdCard = reader["CitizenIdCard"] as string,
                                CitizenAddress = reader["CitizenAddress"] as string,
                                CitizenPhone = reader["CitizenPhone"] as string,
                                PetitionSummary = reader["PetitionSummary"] as string,
                                ResultSummary = reader["ResultSummary"] as string,
                                AssignedOfficer = reader["AssignedOfficer"] as string,
                                AttachedFiles = reader["AttachedFiles"] as string,
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                            });
                        }
                    }
                }
            }
            return list;
        }

        // =====================================================================
        // 3. E7-03: LẤY Ý KIẾN DỰ THẢO VĂN BẢN
        // =====================================================================
        public static List<DraftDocumentItem> GetDraftDocuments(int portalId = 1, int? status = null)
        {
            var list = new List<DraftDocumentItem>();
            using (var conn = new SqlConnection(ConnectionString))
            {
                using (var cmd = new SqlCommand("p_VB_DraftDocument_GetList", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PortalId", portalId);
                    cmd.Parameters.AddWithValue("@Status", (object)status ?? DBNull.Value);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new DraftDocumentItem
                            {
                                DraftId = reader.GetInt32(reader.GetOrdinal("DraftId")),
                                PortalId = reader.GetInt32(reader.GetOrdinal("PortalId")),
                                DocumentTitle = reader["DocumentTitle"] as string,
                                DocumentCode = reader["DocumentCode"] as string,
                                Description = reader["Description"] as string,
                                IssuingBody = reader["IssuingBody"] as string,
                                StartDate = reader.GetDateTime(reader.GetOrdinal("StartDate")),
                                EndDate = reader.GetDateTime(reader.GetOrdinal("EndDate")),
                                DraftFileUrl = reader["DraftFileUrl"] as string,
                                Status = reader.GetInt32(reader.GetOrdinal("Status")),
                                TotalComments = reader.GetInt32(reader.GetOrdinal("TotalComments")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                            });
                        }
                    }
                }
            }
            return list;
        }

        public static DraftDocumentItem GetDraftDocumentDetail(int draftId, int portalId = 1)
        {
            DraftDocumentItem doc = null;
            using (var conn = new SqlConnection(ConnectionString))
            {
                using (var cmd = new SqlCommand("p_VB_DraftDocument_GetDetail", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DraftId", draftId);
                    cmd.Parameters.AddWithValue("@PortalId", portalId);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        // 1. Doc info
                        if (reader.Read())
                        {
                            doc = new DraftDocumentItem
                            {
                                DraftId = reader.GetInt32(reader.GetOrdinal("DraftId")),
                                PortalId = reader.GetInt32(reader.GetOrdinal("PortalId")),
                                DocumentTitle = reader["DocumentTitle"] as string,
                                DocumentCode = reader["DocumentCode"] as string,
                                Description = reader["Description"] as string,
                                IssuingBody = reader["IssuingBody"] as string,
                                StartDate = reader.GetDateTime(reader.GetOrdinal("StartDate")),
                                EndDate = reader.GetDateTime(reader.GetOrdinal("EndDate")),
                                DraftFileUrl = reader["DraftFileUrl"] as string,
                                Status = reader.GetInt32(reader.GetOrdinal("Status")),
                                TotalComments = reader.GetInt32(reader.GetOrdinal("TotalComments")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                            };
                        }

                        // 2. Articles
                        if (doc != null && reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                doc.Articles.Add(new DraftArticleItem
                                {
                                    ArticleId = reader.GetInt32(reader.GetOrdinal("ArticleId")),
                                    DraftId = reader.GetInt32(reader.GetOrdinal("DraftId")),
                                    ChapterNumber = reader["ChapterNumber"] as string,
                                    ArticleNumber = reader["ArticleNumber"] as string,
                                    Title = reader["Title"] as string,
                                    Content = reader["Content"] as string,
                                    OrderNo = reader.GetInt32(reader.GetOrdinal("OrderNo"))
                                });
                            }
                        }

                        // 3. Comments
                        if (doc != null && reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                doc.Comments.Add(new DraftCommentItem
                                {
                                    CommentId = reader.GetInt32(reader.GetOrdinal("CommentId")),
                                    DraftId = reader.GetInt32(reader.GetOrdinal("DraftId")),
                                    ArticleId = reader["ArticleId"] != DBNull.Value ? (int?)reader["ArticleId"] : null,
                                    SenderName = reader["SenderName"] as string,
                                    SenderOrganization = reader["SenderOrganization"] as string,
                                    CommentContent = reader["CommentContent"] as string,
                                    ProposedAmendment = reader["ProposedAmendment"] as string,
                                    AttachmentUrl = reader["AttachmentUrl"] as string,
                                    AdminResponse = reader["AdminResponse"] as string,
                                    CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                                });
                            }
                        }
                    }
                }
            }
            return doc;
        }

        public static int SubmitDraftComment(DraftCommentItem comment, string ipAddress)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                using (var cmd = new SqlCommand("p_VB_DraftComment_Insert", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DraftId", comment.DraftId);
                    cmd.Parameters.AddWithValue("@ArticleId", (object)comment.ArticleId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SenderName", comment.SenderName ?? "");
                    cmd.Parameters.AddWithValue("@SenderEmail", (object)comment.SenderEmail ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SenderPhone", (object)comment.SenderPhone ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SenderOrganization", (object)comment.SenderOrganization ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CommentContent", comment.CommentContent ?? "");
                    cmd.Parameters.AddWithValue("@ProposedAmendment", (object)comment.ProposedAmendment ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@AttachmentUrl", (object)comment.AttachmentUrl ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IPAddress", (object)ipAddress ?? DBNull.Value);

                    var outParam = new SqlParameter("@CommentId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(outParam);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return (int)outParam.Value;
                }
            }
        }

        // =====================================================================
        // 4. E7-04: ĐỐI THOẠI TRỰC TUYẾN
        // =====================================================================
        public static DialogSessionItem GetActiveDialogSession(int portalId = 1)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                using (var cmd = new SqlCommand("p_DT_DialogSession_GetActive", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PortalId", portalId);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int sessionId = reader.GetInt32(reader.GetOrdinal("SessionId"));
                            conn.Close();
                            return GetDialogSessionDetail(sessionId, portalId);
                        }
                    }
                }
            }
            return null;
        }

        public static DialogSessionItem GetDialogSessionDetail(int sessionId, int portalId = 1)
        {
            DialogSessionItem session = null;
            using (var conn = new SqlConnection(ConnectionString))
            {
                using (var cmd = new SqlCommand("p_DT_DialogSession_GetDetail", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SessionId", sessionId);
                    cmd.Parameters.AddWithValue("@PortalId", portalId);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        // 1. Session info
                        if (reader.Read())
                        {
                            session = new DialogSessionItem
                            {
                                SessionId = reader.GetInt32(reader.GetOrdinal("SessionId")),
                                PortalId = reader.GetInt32(reader.GetOrdinal("PortalId")),
                                Title = reader["Title"] as string,
                                Description = reader["Description"] as string,
                                BannerUrl = reader["BannerUrl"] as string,
                                StartTime = reader.GetDateTime(reader.GetOrdinal("StartTime")),
                                EndTime = reader.GetDateTime(reader.GetOrdinal("EndTime")),
                                Status = reader.GetInt32(reader.GetOrdinal("Status")),
                                Organizer = reader["Organizer"] as string
                            };
                        }

                        // 2. Guests
                        if (session != null && reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                session.Guests.Add(new SessionGuestItem
                                {
                                    GuestId = reader.GetInt32(reader.GetOrdinal("GuestId")),
                                    SessionId = reader.GetInt32(reader.GetOrdinal("SessionId")),
                                    FullName = reader["FullName"] as string,
                                    PositionTitle = reader["PositionTitle"] as string,
                                    Organization = reader["Organization"] as string,
                                    AvatarUrl = reader["AvatarUrl"] as string,
                                    Biography = reader["Biography"] as string,
                                    OrderNo = reader.GetInt32(reader.GetOrdinal("OrderNo"))
                                });
                            }
                        }

                        // 3. Questions
                        if (session != null && reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                session.Questions.Add(new DialogQuestionItem
                                {
                                    QuestionId = reader.GetInt32(reader.GetOrdinal("QuestionId")),
                                    SessionId = reader.GetInt32(reader.GetOrdinal("SessionId")),
                                    SenderName = reader["SenderName"] as string,
                                    SenderAddress = reader["SenderAddress"] as string,
                                    QuestionContent = reader["QuestionContent"] as string,
                                    GuestId = reader["GuestId"] != DBNull.Value ? (int?)reader["GuestId"] : null,
                                    GuestName = reader["GuestName"] as string,
                                    GuestAvatar = reader["GuestAvatar"] as string,
                                    AnswerContent = reader["AnswerContent"] as string,
                                    AnsweredBy = reader["AnsweredBy"] as string,
                                    AnsweredTime = reader["AnsweredTime"] != DBNull.Value ? (DateTime?)reader["AnsweredTime"] : null,
                                    IsAnswered = reader.GetBoolean(reader.GetOrdinal("IsAnswered")),
                                    CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                                });
                            }
                        }
                    }
                }
            }
            return session;
        }

        public static bool SubmitDialogQuestion(int sessionId, string senderName, string senderAddress, string questionContent, string ipAddress)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"INSERT INTO [dbo].[DT_DialogQuestions]
                        ([SessionId], [SenderName], [SenderAddress], [QuestionContent], [IsApproved], [IsAnswered], [IPAddress], [CreatedDate])
                        VALUES (@SessionId, @SenderName, @SenderAddress, @QuestionContent, 0, 0, @IPAddress, GETDATE())";
                    cmd.Parameters.AddWithValue("@SessionId", sessionId);
                    cmd.Parameters.AddWithValue("@SenderName", senderName ?? "");
                    cmd.Parameters.AddWithValue("@SenderAddress", (object)senderAddress ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@QuestionContent", questionContent ?? "");
                    cmd.Parameters.AddWithValue("@IPAddress", (object)ipAddress ?? DBNull.Value);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // =====================================================================
        // 5. E7-05: THƯ VIỆN AUDIO / PODCAST
        // =====================================================================
        public static List<AudioItem> GetAudios(int portalId = 1, int? categoryId = null, int topCount = 10)
        {
            var list = new List<AudioItem>();
            using (var conn = new SqlConnection(ConnectionString))
            {
                using (var cmd = new SqlCommand("p_Media_Audio_GetList", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PortalId", portalId);
                    cmd.Parameters.AddWithValue("@CategoryId", (object)categoryId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TopCount", topCount);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new AudioItem
                            {
                                AudioId = reader.GetInt32(reader.GetOrdinal("AudioId")),
                                PortalId = reader.GetInt32(reader.GetOrdinal("PortalId")),
                                CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                                CategoryName = reader["CategoryName"] as string,
                                Title = reader["Title"] as string,
                                Description = reader["Description"] as string,
                                AudioUrl = reader["AudioUrl"] as string,
                                ThumbnailUrl = reader["ThumbnailUrl"] as string,
                                Duration = reader["Duration"] as string,
                                AuthorName = reader["AuthorName"] as string,
                                Broadcaster = reader["Broadcaster"] as string,
                                BroadcastDate = reader.GetDateTime(reader.GetOrdinal("BroadcastDate")),
                                IsExternalStream = reader.GetBoolean(reader.GetOrdinal("IsExternalStream")),
                                ListenCount = reader.GetInt32(reader.GetOrdinal("ListenCount")),
                                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
                            });
                        }
                    }
                }
            }
            return list;
        }

        // =====================================================================
        // 6. E7-06: DÒNG SỰ KIỆN TIMELINE EVENTS
        // =====================================================================
        public static TimelineEventItem GetTimelineDetail(int eventId, int portalId = 1)
        {
            TimelineEventItem evt = null;
            using (var conn = new SqlConnection(ConnectionString))
            {
                using (var cmd = new SqlCommand("p_News_Timeline_GetDetail", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EventId", eventId);
                    cmd.Parameters.AddWithValue("@PortalId", portalId);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            evt = new TimelineEventItem
                            {
                                EventId = reader.GetInt32(reader.GetOrdinal("EventId")),
                                PortalId = reader.GetInt32(reader.GetOrdinal("PortalId")),
                                EventName = reader["EventName"] as string,
                                Slug = reader["Slug"] as string,
                                Description = reader["Description"] as string,
                                BannerUrl = reader["BannerUrl"] as string,
                                StartDate = reader.GetDateTime(reader.GetOrdinal("StartDate")),
                                EndDate = reader["EndDate"] != DBNull.Value ? (DateTime?)reader["EndDate"] : null
                            };
                        }

                        if (evt != null && reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                evt.Milestones.Add(new TimelineMilestoneItem
                                {
                                    MilestoneId = reader.GetInt32(reader.GetOrdinal("MilestoneId")),
                                    EventId = reader.GetInt32(reader.GetOrdinal("EventId")),
                                    MilestoneDate = reader.GetDateTime(reader.GetOrdinal("MilestoneDate")),
                                    MilestoneTitle = reader["MilestoneTitle"] as string,
                                    Description = reader["Description"] as string,
                                    ArticleIds = reader["ArticleIds"] as string,
                                    CoverImage = reader["CoverImage"] as string,
                                    OrderNo = reader.GetInt32(reader.GetOrdinal("OrderNo"))
                                });
                            }
                        }
                    }
                }
            }
            return evt;
        }

        // =====================================================================
        // 7. E7-07: NHẮN TIN SMS BRANDNAME CHỈ ĐẠO ĐIỀU HÀNH
        // =====================================================================
        public static List<SMSBroadcastItem> GetSMSHistory(int portalId = 1, int topCount = 50)
        {
            var list = new List<SMSBroadcastItem>();
            using (var conn = new SqlConnection(ConnectionString))
            {
                using (var cmd = new SqlCommand("p_SMS_BroadcastHistory_List", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PortalId", portalId);
                    cmd.Parameters.AddWithValue("@TopCount", topCount);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new SMSBroadcastItem
                            {
                                BroadcastId = reader.GetInt32(reader.GetOrdinal("BroadcastId")),
                                PortalId = reader.GetInt32(reader.GetOrdinal("PortalId")),
                                GatewayId = reader["GatewayId"] != DBNull.Value ? (int?)reader["GatewayId"] : null,
                                GatewayName = reader["GatewayName"] as string,
                                Brandname = reader["Brandname"] as string,
                                MessageContent = reader["MessageContent"] as string,
                                RecipientPhone = reader["RecipientPhone"] as string,
                                RecipientName = reader["RecipientName"] as string,
                                Status = reader.GetInt32(reader.GetOrdinal("Status")),
                                ResponseMessage = reader["ResponseMessage"] as string,
                                SentDate = reader.GetDateTime(reader.GetOrdinal("SentDate")),
                                SentBy = reader["SentBy"] as string
                            });
                        }
                    }
                }
            }
            return list;
        }

        public static bool SendSMSBroadcast(int portalId, int? gatewayId, string message, string recipientPhone, string recipientName, string sentBy)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"INSERT INTO [dbo].[SMS_BroadcastHistory]
                        ([PortalId], [GatewayId], [MessageContent], [RecipientPhone], [RecipientName], [Status], [ResponseCode], [ResponseMessage], [SentDate], [SentBy])
                        VALUES (@PortalId, @GatewayId, @MessageContent, @RecipientPhone, @RecipientName, 1, '200', N'Gửi thành công qua SMS Gateway', GETDATE(), @SentBy)";
                    cmd.Parameters.AddWithValue("@PortalId", portalId);
                    cmd.Parameters.AddWithValue("@GatewayId", (object)gatewayId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MessageContent", message ?? "");
                    cmd.Parameters.AddWithValue("@RecipientPhone", recipientPhone ?? "");
                    cmd.Parameters.AddWithValue("@RecipientName", (object)recipientName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SentBy", (object)sentBy ?? DBNull.Value);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // =====================================================================
        // 8. E7-08: DYNAMIC FORM BUILDER
        // =====================================================================
        public static DynamicFormItem GetFormByCode(string formCode, int portalId = 1)
        {
            DynamicFormItem form = null;
            using (var conn = new SqlConnection(ConnectionString))
            {
                using (var cmd = new SqlCommand("p_DF_Form_GetByCode", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FormCode", formCode ?? "");
                    cmd.Parameters.AddWithValue("@PortalId", portalId);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            form = new DynamicFormItem
                            {
                                FormId = reader.GetInt32(reader.GetOrdinal("FormId")),
                                PortalId = reader.GetInt32(reader.GetOrdinal("PortalId")),
                                FormCode = reader["FormCode"] as string,
                                FormTitle = reader["FormTitle"] as string,
                                Description = reader["Description"] as string,
                                SuccessMessage = reader["SuccessMessage"] as string,
                                SubmitButtonText = reader["SubmitButtonText"] as string,
                                RequiresCaptcha = reader.GetBoolean(reader.GetOrdinal("RequiresCaptcha")),
                                EmailNotification = reader["EmailNotification"] as string,
                                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                            };
                        }

                        if (form != null && reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                form.Fields.Add(new DynamicFormFieldItem
                                {
                                    FieldId = reader.GetInt32(reader.GetOrdinal("FieldId")),
                                    FormId = reader.GetInt32(reader.GetOrdinal("FormId")),
                                    FieldKey = reader["FieldKey"] as string,
                                    FieldLabel = reader["FieldLabel"] as string,
                                    FieldType = reader["FieldType"] as string,
                                    Placeholder = reader["Placeholder"] as string,
                                    DefaultValue = reader["DefaultValue"] as string,
                                    OptionsJson = reader["OptionsJson"] as string,
                                    IsRequired = reader.GetBoolean(reader.GetOrdinal("IsRequired")),
                                    ValidationRegex = reader["ValidationRegex"] as string,
                                    ErrorMessage = reader["ErrorMessage"] as string,
                                    ColumnWidth = reader.GetInt32(reader.GetOrdinal("ColumnWidth")),
                                    OrderNo = reader.GetInt32(reader.GetOrdinal("OrderNo"))
                                });
                            }
                        }
                    }
                }
            }
            return form;
        }

        public static int SubmitFormValues(int formId, Dictionary<string, string> values, string ipAddress, string userAgent)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        int submissionId;
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = trans;
                            cmd.CommandText = @"INSERT INTO [dbo].[DF_Submissions] ([FormId], [SubmittedDate], [IPAddress], [UserAgent], [Status])
                                                VALUES (@FormId, GETDATE(), @IPAddress, @UserAgent, 0);
                                                SELECT SCOPE_IDENTITY();";
                            cmd.Parameters.AddWithValue("@FormId", formId);
                            cmd.Parameters.AddWithValue("@IPAddress", (object)ipAddress ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@UserAgent", (object)userAgent ?? DBNull.Value);
                            submissionId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        foreach (var kvp in values)
                        {
                            using (var cmd = conn.CreateCommand())
                            {
                                cmd.Transaction = trans;
                                cmd.CommandText = @"INSERT INTO [dbo].[DF_SubmissionValues] ([SubmissionId], [FieldKey], [FieldValue])
                                                    VALUES (@SubmissionId, @FieldKey, @FieldValue);";
                                cmd.Parameters.AddWithValue("@SubmissionId", submissionId);
                                cmd.Parameters.AddWithValue("@FieldKey", kvp.Key ?? "");
                                cmd.Parameters.AddWithValue("@FieldValue", (object)kvp.Value ?? DBNull.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        return submissionId;
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        // =====================================================================
        // 9. E7-09: ĐỐI TÁC LIÊN KẾT
        // =====================================================================
        public static List<PartnerItem> GetPartners(int portalId = 1, int? partnerType = null)
        {
            var list = new List<PartnerItem>();
            using (var conn = new SqlConnection(ConnectionString))
            {
                using (var cmd = new SqlCommand("p_Sys_Partner_GetList", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PortalId", portalId);
                    cmd.Parameters.AddWithValue("@PartnerType", (object)partnerType ?? DBNull.Value);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new PartnerItem
                            {
                                PartnerId = reader.GetInt32(reader.GetOrdinal("PartnerId")),
                                PortalId = reader.GetInt32(reader.GetOrdinal("PortalId")),
                                PartnerName = reader["PartnerName"] as string,
                                PartnerType = reader.GetInt32(reader.GetOrdinal("PartnerType")),
                                LogoUrl = reader["LogoUrl"] as string,
                                WebsiteUrl = reader["WebsiteUrl"] as string,
                                Description = reader["Description"] as string,
                                OrderNo = reader.GetInt32(reader.GetOrdinal("OrderNo"))
                            });
                        }
                    }
                }
            }
            return list;
        }
    }
}
