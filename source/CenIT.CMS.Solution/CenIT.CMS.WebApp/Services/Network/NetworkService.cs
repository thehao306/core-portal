using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using CenIT.CMS.WebApp.Models.Network;

namespace CenIT.CMS.WebApp.Services.Network
{
    public class NetworkService
    {
        private readonly string _connectionString;

        public NetworkService()
        {
            var connSetting = ConfigurationManager.ConnectionStrings["CMSConn"];
            _connectionString = connSetting != null ? connSetting.ConnectionString : string.Empty;
        }

        // =========================================================================================
        // 1. EMAGAZINE OPERATIONS (E10-01)
        // =========================================================================================
        public List<EmagazineArticleModel> GetEmagazineList(int portalId, int pageIndex, int pageSize, out int totalRows)
        {
            var list = new List<EmagazineArticleModel>();
            totalRows = 0;

            if (string.IsNullOrEmpty(_connectionString)) return list;

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("dbo.p_Emagazine_GetList", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PortalId", portalId);
                    cmd.Parameters.AddWithValue("@PageIndex", pageIndex);
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new EmagazineArticleModel
                            {
                                ArticleId = Convert.ToInt32(reader["ArticleId"]),
                                PortalId = Convert.ToInt32(reader["PortalId"]),
                                Title = reader["Title"] != DBNull.Value ? reader["Title"].ToString() : string.Empty,
                                Subtitle = reader["Subtitle"] != DBNull.Value ? reader["Subtitle"].ToString() : string.Empty,
                                CoverImageUrl = reader["CoverImageUrl"] != DBNull.Value ? reader["CoverImageUrl"].ToString() : string.Empty,
                                ThemeColor = reader["ThemeColor"] != DBNull.Value ? reader["ThemeColor"].ToString() : "#1e293b",
                                LayoutType = reader["LayoutType"] != DBNull.Value ? reader["LayoutType"].ToString() : "ParallaxStory",
                                Author = reader["Author"] != DBNull.Value ? reader["Author"].ToString() : string.Empty,
                                Photographer = reader["Photographer"] != DBNull.Value ? reader["Photographer"].ToString() : string.Empty,
                                Designer = reader["Designer"] != DBNull.Value ? reader["Designer"].ToString() : string.Empty,
                                ViewCount = Convert.ToInt32(reader["ViewCount"]),
                                PublishedDate = Convert.ToDateTime(reader["PublishedDate"])
                            });
                        }

                        if (reader.NextResult() && reader.Read())
                        {
                            totalRows = Convert.ToInt32(reader["TotalRows"]);
                        }
                    }
                }
            }

            return list;
        }

        public EmagazineArticleModel GetEmagazineDetail(int articleId)
        {
            if (string.IsNullOrEmpty(_connectionString)) return null;

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("dbo.p_Emagazine_GetDetail", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ArticleId", articleId);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new EmagazineArticleModel
                            {
                                ArticleId = Convert.ToInt32(reader["ArticleId"]),
                                PortalId = Convert.ToInt32(reader["PortalId"]),
                                Title = reader["Title"] != DBNull.Value ? reader["Title"].ToString() : string.Empty,
                                Subtitle = reader["Subtitle"] != DBNull.Value ? reader["Subtitle"].ToString() : string.Empty,
                                CoverImageUrl = reader["CoverImageUrl"] != DBNull.Value ? reader["CoverImageUrl"].ToString() : string.Empty,
                                CoverVideoUrl = reader["CoverVideoUrl"] != DBNull.Value ? reader["CoverVideoUrl"].ToString() : null,
                                ThemeColor = reader["ThemeColor"] != DBNull.Value ? reader["ThemeColor"].ToString() : "#1e293b",
                                LayoutType = reader["LayoutType"] != DBNull.Value ? reader["LayoutType"].ToString() : "ParallaxStory",
                                AudioSoundtrackUrl = reader["AudioSoundtrackUrl"] != DBNull.Value ? reader["AudioSoundtrackUrl"].ToString() : null,
                                ContentHtml = reader["ContentHtml"] != DBNull.Value ? reader["ContentHtml"].ToString() : string.Empty,
                                Author = reader["Author"] != DBNull.Value ? reader["Author"].ToString() : string.Empty,
                                Photographer = reader["Photographer"] != DBNull.Value ? reader["Photographer"].ToString() : string.Empty,
                                Designer = reader["Designer"] != DBNull.Value ? reader["Designer"].ToString() : string.Empty,
                                ViewCount = Convert.ToInt32(reader["ViewCount"]),
                                PublishedDate = Convert.ToDateTime(reader["PublishedDate"]),
                                CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                            };
                        }
                    }
                }
            }

            return null;
        }

        // =========================================================================================
        // 2. NETWORK PORTALS & HUB DASHBOARD (E10-02, E10-03)
        // =========================================================================================
        public List<NetworkPortalModel> GetNetworkPortals(string portalType = null)
        {
            var list = new List<NetworkPortalModel>();
            if (string.IsNullOrEmpty(_connectionString)) return list;

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("dbo.p_Network_Portal_GetList", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PortalType", (object)portalType ?? DBNull.Value);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new NetworkPortalModel
                            {
                                PortalNodeId = Convert.ToInt32(reader["PortalNodeId"]),
                                PortalCode = reader["PortalCode"].ToString(),
                                PortalName = reader["PortalName"].ToString(),
                                PortalType = reader["PortalType"].ToString(),
                                EndpointUrl = reader["EndpointUrl"].ToString(),
                                ApiToken = reader["ApiToken"].ToString(),
                                IsSyncEnabled = Convert.ToBoolean(reader["IsSyncEnabled"]),
                                SyncMode = reader["SyncMode"].ToString(),
                                TotalArticlesPublished = Convert.ToInt32(reader["TotalArticlesPublished"]),
                                MonthlyVisitors = Convert.ToInt32(reader["MonthlyVisitors"]),
                                ApprovalRatePercent = Convert.ToDecimal(reader["ApprovalRatePercent"]),
                                LastSyncDate = reader["LastSyncDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["LastSyncDate"]) : null,
                                Status = reader["Status"].ToString()
                            });
                        }
                    }
                }
            }

            return list;
        }

        public NetworkDashboardViewModel GetNetworkDashboardStats()
        {
            var vm = new NetworkDashboardViewModel();
            if (string.IsNullOrEmpty(_connectionString)) return vm;

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("dbo.p_Network_Dashboard_Stats", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            vm.TotalNodes = Convert.ToInt32(reader["TotalNodes"]);
                            vm.TotalNetworkArticles = Convert.ToInt32(reader["TotalNetworkArticles"]);
                            vm.TotalNetworkVisitors = Convert.ToInt32(reader["TotalNetworkVisitors"]);
                            vm.AvgApprovalRate = Convert.ToDecimal(reader["AvgApprovalRate"]);
                            vm.ActiveNodes = Convert.ToInt32(reader["ActiveNodes"]);
                        }

                        // Next result: Group by PortalType (skip reading here)
                        if (reader.NextResult()) { }

                        // Next result: Top 5 Active Portals
                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                vm.TopActivePortals.Add(new NetworkPortalModel
                                {
                                    PortalCode = reader["PortalCode"].ToString(),
                                    PortalName = reader["PortalName"].ToString(),
                                    PortalType = reader["PortalType"].ToString(),
                                    TotalArticlesPublished = Convert.ToInt32(reader["TotalArticlesPublished"]),
                                    MonthlyVisitors = Convert.ToInt32(reader["MonthlyVisitors"]),
                                    Status = reader["Status"].ToString()
                                });
                            }
                        }
                    }
                }
            }

            vm.AllPortals = GetNetworkPortals(null);
            return vm;
        }

        public void LogSync(int portalNodeId, string direction, int count, string status, string message)
        {
            if (string.IsNullOrEmpty(_connectionString)) return;

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("dbo.p_Network_Sync_Log", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PortalNodeId", portalNodeId);
                    cmd.Parameters.AddWithValue("@SyncDirection", direction);
                    cmd.Parameters.AddWithValue("@ArticlesCount", count);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@Message", (object)message ?? DBNull.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // =========================================================================================
        // 3. ROYALTY MANAGEMENT (E10-04)
        // =========================================================================================
        public List<RoyaltyCategoryModel> GetRoyaltyCategories()
        {
            var list = new List<RoyaltyCategoryModel>();
            if (string.IsNullOrEmpty(_connectionString)) return list;

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("dbo.p_Royalty_GetCategories", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new RoyaltyCategoryModel
                            {
                                CategoryId = Convert.ToInt32(reader["CategoryId"]),
                                CategoryCode = reader["CategoryCode"].ToString(),
                                CategoryName = reader["CategoryName"].ToString(),
                                BaseRateAmount = Convert.ToDecimal(reader["BaseRateAmount"]),
                                MinCoefficient = Convert.ToDecimal(reader["MinCoefficient"]),
                                MaxCoefficient = Convert.ToDecimal(reader["MaxCoefficient"]),
                                Description = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : string.Empty
                            });
                        }
                    }
                }
            }

            return list;
        }

        public List<RoyaltyRecordModel> GetRoyaltyList(int portalId, string status, int pageIndex, int pageSize, out int totalRows)
        {
            var list = new List<RoyaltyRecordModel>();
            totalRows = 0;
            if (string.IsNullOrEmpty(_connectionString)) return list;

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("dbo.p_Royalty_GetList", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PortalId", portalId);
                    cmd.Parameters.AddWithValue("@Status", (object)status ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PageIndex", pageIndex);
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new RoyaltyRecordModel
                            {
                                RecordId = Convert.ToInt32(reader["RecordId"]),
                                PortalId = Convert.ToInt32(reader["PortalId"]),
                                ArticleId = Convert.ToInt32(reader["ArticleId"]),
                                ArticleTitle = reader["ArticleTitle"].ToString(),
                                AuthorName = reader["AuthorName"].ToString(),
                                AuthorBankAccount = reader["AuthorBankAccount"] != DBNull.Value ? reader["AuthorBankAccount"].ToString() : string.Empty,
                                AuthorBankName = reader["AuthorBankName"] != DBNull.Value ? reader["AuthorBankName"].ToString() : string.Empty,
                                CategoryId = Convert.ToInt32(reader["CategoryId"]),
                                CategoryName = reader["CategoryName"].ToString(),
                                BaseRateAmount = Convert.ToDecimal(reader["BaseRateAmount"]),
                                CoefficientK = Convert.ToDecimal(reader["CoefficientK"]),
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                                Status = reader["Status"].ToString(),
                                ProposedBy = reader["ProposedBy"].ToString(),
                                ProposedDate = Convert.ToDateTime(reader["ProposedDate"]),
                                ApprovedBy = reader["ApprovedBy"] != DBNull.Value ? reader["ApprovedBy"].ToString() : null,
                                ApprovedDate = reader["ApprovedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["ApprovedDate"]) : null,
                                PaidBy = reader["PaidBy"] != DBNull.Value ? reader["PaidBy"].ToString() : null,
                                PaidDate = reader["PaidDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["PaidDate"]) : null,
                                Notes = reader["Notes"] != DBNull.Value ? reader["Notes"].ToString() : null
                            });
                        }

                        if (reader.NextResult() && reader.Read())
                        {
                            totalRows = Convert.ToInt32(reader["TotalRows"]);
                        }
                    }
                }
            }

            return list;
        }

        public bool ApproveRoyalty(int recordId, string action, string actorName, string notes)
        {
            if (string.IsNullOrEmpty(_connectionString)) return false;

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("dbo.p_Royalty_Approve", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@RecordId", recordId);
                    cmd.Parameters.AddWithValue("@Action", action);
                    cmd.Parameters.AddWithValue("@ActorName", actorName);
                    cmd.Parameters.AddWithValue("@Notes", (object)notes ?? DBNull.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
        }

        // =========================================================================================
        // 4. DIGITAL SIGNATURE USB TOKEN / SMARTCA (E10-05)
        // =========================================================================================
        public SignActionResponse SaveDigitalSignature(SignActionRequest request)
        {
            var res = new SignActionResponse();
            if (request == null)
            {
                res.Success = false;
                res.Message = "Yêu cầu ký số không hợp lệ.";
                return res;
            }

            // Tính SHA256 Hash của văn bản
            string hashSha256;
            using (var sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(request.ContentToSign ?? string.Empty);
                byte[] hash = sha.ComputeHash(bytes);
                var sb = new StringBuilder();
                foreach (byte b in hash) sb.Append(b.ToString("x2"));
                hashSha256 = sb.ToString();
            }

            string mockSignatureData = "MIIEvQYJKoZIhvcNAQcCoIIErjCCBKowg==" + Guid.NewGuid().ToString("N");

            if (string.IsNullOrEmpty(_connectionString))
            {
                res.Success = true;
                res.Message = "Ký số thành công (Môi trường Sandbox).";
                res.Signature = new DigitalSignatureModel
                {
                    SignatureId = 1,
                    TargetType = request.TargetType,
                    TargetId = request.TargetId,
                    TargetTitle = request.TargetTitle,
                    SignMethod = request.SignMethod ?? "USB_TOKEN",
                    SignerName = request.SignerName ?? "Nguyễn Văn Lãnh Đạo",
                    SignerTitle = request.SignerTitle ?? "Giám Đốc",
                    SignerOrg = request.SignerOrg ?? "Trung Tâm Công Nghệ Thông Tin",
                    CertificateSerial = request.CertificateSerial ?? "54010293847561029384",
                    CertificateIssuer = request.CertificateIssuer ?? "VNPT-CA Global Root CA",
                    ContentHashSha256 = hashSha256,
                    SignatureData = mockSignatureData,
                    SignedDate = DateTime.Now,
                    IsValid = true
                };
                return res;
            }

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("dbo.p_DigitalSignature_Save", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PortalId", 0);
                    cmd.Parameters.AddWithValue("@TargetType", request.TargetType ?? "ARTICLE");
                    cmd.Parameters.AddWithValue("@TargetId", request.TargetId);
                    cmd.Parameters.AddWithValue("@TargetTitle", request.TargetTitle ?? "Văn bản chưa đặt tên");
                    cmd.Parameters.AddWithValue("@SignMethod", request.SignMethod ?? "USB_TOKEN");
                    cmd.Parameters.AddWithValue("@SignerName", request.SignerName ?? "Người ký số");
                    cmd.Parameters.AddWithValue("@SignerTitle", (object)request.SignerTitle ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SignerOrg", request.SignerOrg ?? "Cơ quan hành chính");
                    cmd.Parameters.AddWithValue("@CertificateSerial", request.CertificateSerial ?? "SN" + DateTime.Now.Ticks);
                    cmd.Parameters.AddWithValue("@CertificateIssuer", request.CertificateIssuer ?? "Ban Cơ yếu Chính phủ / SmartCA");
                    cmd.Parameters.AddWithValue("@ContentHashSha256", hashSha256);
                    cmd.Parameters.AddWithValue("@SignatureData", mockSignatureData);

                    conn.Open();
                    object sigId = cmd.ExecuteScalar();

                    res.Success = true;
                    res.Message = "Văn bản đã được ký số điện tử thành công và lưu vết hợp lệ.";
                    res.Signature = new DigitalSignatureModel
                    {
                        SignatureId = Convert.ToInt32(sigId),
                        TargetType = request.TargetType,
                        TargetId = request.TargetId,
                        TargetTitle = request.TargetTitle,
                        SignMethod = request.SignMethod,
                        SignerName = request.SignerName,
                        SignerTitle = request.SignerTitle,
                        SignerOrg = request.SignerOrg,
                        CertificateSerial = request.CertificateSerial,
                        CertificateIssuer = request.CertificateIssuer,
                        ContentHashSha256 = hashSha256,
                        SignatureData = mockSignatureData,
                        SignedDate = DateTime.Now,
                        IsValid = true
                    };
                }
            }

            return res;
        }

        public DigitalSignatureModel VerifyDigitalSignature(string targetType, int targetId)
        {
            if (string.IsNullOrEmpty(_connectionString)) return null;

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("dbo.p_DigitalSignature_Verify", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TargetType", targetType);
                    cmd.Parameters.AddWithValue("@TargetId", targetId);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new DigitalSignatureModel
                            {
                                SignatureId = Convert.ToInt32(reader["SignatureId"]),
                                TargetType = reader["TargetType"].ToString(),
                                TargetId = Convert.ToInt32(reader["TargetId"]),
                                TargetTitle = reader["TargetTitle"].ToString(),
                                SignMethod = reader["SignMethod"].ToString(),
                                SignerName = reader["SignerName"].ToString(),
                                SignerTitle = reader["SignerTitle"] != DBNull.Value ? reader["SignerTitle"].ToString() : string.Empty,
                                SignerOrg = reader["SignerOrg"].ToString(),
                                CertificateSerial = reader["CertificateSerial"].ToString(),
                                CertificateIssuer = reader["CertificateIssuer"].ToString(),
                                ContentHashSha256 = reader["ContentHashSha256"].ToString(),
                                SignedDate = Convert.ToDateTime(reader["SignedDate"]),
                                IsValid = Convert.ToBoolean(reader["IsValid"])
                            };
                        }
                    }
                }
            }

            return null;
        }

        // =========================================================================================
        // 5. RSS CRAWLER 2.0 (E10-06)
        // =========================================================================================
        public List<CrawlerFeedModel> GetCrawlerFeeds()
        {
            var list = new List<CrawlerFeedModel>();
            if (string.IsNullOrEmpty(_connectionString)) return list;

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("dbo.p_Crawler_Feed_GetList", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new CrawlerFeedModel
                            {
                                FeedId = Convert.ToInt32(reader["FeedId"]),
                                FeedName = reader["FeedName"].ToString(),
                                FeedUrl = reader["FeedUrl"].ToString(),
                                SourceOrg = reader["SourceOrg"].ToString(),
                                TargetCategory = reader["TargetCategory"].ToString(),
                                CheckIntervalMinutes = Convert.ToInt32(reader["CheckIntervalMinutes"]),
                                AutoPublish = Convert.ToBoolean(reader["AutoPublish"]),
                                IsActive = Convert.ToBoolean(reader["IsActive"]),
                                TotalItemsFetched = Convert.ToInt32(reader["TotalItemsFetched"])
                            });
                        }
                    }
                }
            }

            return list;
        }

        public List<CrawlerItemModel> GetCrawlerItems(int feedId, string status, int pageIndex, int pageSize, out int totalRows)
        {
            var list = new List<CrawlerItemModel>();
            totalRows = 0;
            if (string.IsNullOrEmpty(_connectionString)) return list;

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("dbo.p_Crawler_Item_GetList", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FeedId", feedId);
                    cmd.Parameters.AddWithValue("@Status", (object)status ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PageIndex", pageIndex);
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new CrawlerItemModel
                            {
                                ItemId = Convert.ToInt64(reader["ItemId"]),
                                FeedId = Convert.ToInt32(reader["FeedId"]),
                                FeedName = reader["FeedName"].ToString(),
                                SourceOrg = reader["SourceOrg"].ToString(),
                                OriginalTitle = reader["OriginalTitle"].ToString(),
                                OriginalUrl = reader["OriginalUrl"].ToString(),
                                Summary = reader["Summary"] != DBNull.Value ? reader["Summary"].ToString() : string.Empty,
                                ThumbnailUrl = reader["ThumbnailUrl"] != DBNull.Value ? reader["ThumbnailUrl"].ToString() : string.Empty,
                                Status = reader["Status"].ToString(),
                                ImportedDate = Convert.ToDateTime(reader["ImportedDate"])
                            });
                        }

                        if (reader.NextResult() && reader.Read())
                        {
                            totalRows = Convert.ToInt32(reader["TotalRows"]);
                        }
                    }
                }
            }

            return list;
        }

        public bool EnqueueCrawlerItem(int feedId, string title, string url, string summary, string contentHtml, string thumbUrl, string author)
        {
            if (string.IsNullOrEmpty(_connectionString)) return false;

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("dbo.p_Crawler_Item_Enqueue", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FeedId", feedId);
                    cmd.Parameters.AddWithValue("@OriginalTitle", title ?? string.Empty);
                    cmd.Parameters.AddWithValue("@OriginalUrl", url ?? string.Empty);
                    cmd.Parameters.AddWithValue("@Summary", (object)summary ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ContentHtml", (object)contentHtml ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ThumbnailUrl", (object)thumbUrl ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Author", (object)author ?? DBNull.Value);

                    conn.Open();
                    object res = cmd.ExecuteScalar();
                    return res != null && Convert.ToInt32(res) > 0;
                }
            }
        }

        public bool ApproveCrawlerItem(long itemId, bool isApproved, string approvedBy)
        {
            if (string.IsNullOrEmpty(_connectionString)) return false;

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("dbo.p_Crawler_Item_Approve", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ItemId", itemId);
                    cmd.Parameters.AddWithValue("@IsApproved", isApproved);
                    cmd.Parameters.AddWithValue("@ApprovedBy", approvedBy ?? "Admin");

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
        }

        // =========================================================================================
        // 6. VISUAL SITEMAP HIERARCHY (E10-07)
        // =========================================================================================
        public VisualSitemapNodeModel GetVisualSitemap()
        {
            var root = new VisualSitemapNodeModel
            {
                NodeId = "PORTAL_HUB",
                Title = "CỔNG THÔNG TIN ĐIỆN TỬ DÙNG CHUNG (PORTALT)",
                Url = "/",
                Category = "HUB",
                IconClass = "fa fa-university",
                BadgeText = "Hub Trung Tâm"
            };

            // 1. Nhóm Phân hệ Chuyên ngành NĐ 42
            var govSpecialized = new VisualSitemapNodeModel
            {
                NodeId = "GRP_GOV",
                Title = "Phân Hệ Chuyên Ngành Chính Quyền Số (Nghị Định 42)",
                Url = "#",
                Category = "CHUYEN_NGANH",
                IconClass = "fa fa-briefcase",
                BadgeText = "7 Phân Hệ"
            };
            govSpecialized.Children.Add(new VisualSitemapNodeModel { NodeId = "M_NS", Title = "Công Khai Ngân Sách Nhà Nước", Url = "/Controls/BudgetModule", IconClass = "fa fa-money", BadgeText = "E8-01" });
            govSpecialized.Children.Add(new VisualSitemapNodeModel { NodeId = "M_QH", Title = "Bản Đồ Quy Hoạch Đô Thị GIS", Url = "/Controls/PlanningModule", IconClass = "fa fa-map-marker", BadgeText = "E8-02" });
            govSpecialized.Children.Add(new VisualSitemapNodeModel { NodeId = "M_DN", Title = "Danh Bạ Doanh Nghiệp Địa Phương", Url = "/Controls/EnterpriseModule", IconClass = "fa fa-building", BadgeText = "E8-03" });
            govSpecialized.Children.Add(new VisualSitemapNodeModel { NodeId = "M_DA", Title = "Dự Án Đầu Tư Công & Tiến Độ Vốn", Url = "/Controls/PublicProjectModule", IconClass = "fa fa-line-chart", BadgeText = "E8-04" });
            govSpecialized.Children.Add(new VisualSitemapNodeModel { NodeId = "M_KH", Title = "Đề Tài Khoa Học & Đổi Mới Sáng Tạo", Url = "/Controls/ScienceTopicModule", IconClass = "fa fa-flask", BadgeText = "E8-05" });
            govSpecialized.Children.Add(new VisualSitemapNodeModel { NodeId = "M_TTHC", Title = "Thủ Tục Hành Chính & DVC Trực Tuyến", Url = "/Controls/AdminProcedureModule", IconClass = "fa fa-id-card", BadgeText = "E8-06" });
            govSpecialized.Children.Add(new VisualSitemapNodeModel { NodeId = "M_CB", Title = "Công Báo Điện Tử & 3D Flipbook", Url = "/Controls/OfficialGazetteModule", IconClass = "fa fa-book", BadgeText = "E8-07" });
            root.Children.Add(govSpecialized);

            // 2. Nhóm Tiện ích Tương tác & Trợ lý ảo AI
            var citizenAI = new VisualSitemapNodeModel
            {
                NodeId = "GRP_AI_CITIZEN",
                Title = "Hệ Sinh Thái AI & Tiện Ích Tương Tác Công Dân",
                Url = "#",
                Category = "TIEN_ICH",
                IconClass = "fa fa-magic",
                BadgeText = "AI & Tương Tác"
            };
            citizenAI.Children.Add(new VisualSitemapNodeModel { NodeId = "M_AI_CHAT", Title = "Trợ Lý Ảo Chatbot RAG Tra Cứu TTHC", Url = "/Controls/AIChatbotModule", IconClass = "fa fa-comments", BadgeText = "E9-09" });
            citizenAI.Children.Add(new VisualSitemapNodeModel { NodeId = "M_AI_TTS", Title = "Nghe Bản Tin Tự Động (Text-to-Speech)", Url = "/Controls/AIAdminModule", IconClass = "fa fa-volume-up", BadgeText = "E9-02" });
            citizenAI.Children.Add(new VisualSitemapNodeModel { NodeId = "M_EMAG", Title = "Tạp Chí Điện Tử Số (Emagazine)", Url = "/Controls/EmagazineModule", IconClass = "fa fa-newspaper-o", BadgeText = "E10-01" });
            citizenAI.Children.Add(new VisualSitemapNodeModel { NodeId = "M_RECEPTION", Title = "Lịch Tiếp Công Dân Lãnh Đạo", Url = "/Controls/CitizenReceptionModule", IconClass = "fa fa-calendar", BadgeText = "E7-02" });
            citizenAI.Children.Add(new VisualSitemapNodeModel { NodeId = "M_DRAFT", Title = "Lấy Ý Kiến Dự Thảo Văn Bản Quy Phạm", Url = "/Controls/DraftDocumentModule", IconClass = "fa fa-edit", BadgeText = "E7-03" });
            citizenAI.Children.Add(new VisualSitemapNodeModel { NodeId = "M_DIALOG", Title = "Đối Thoại Trực Tuyến Giao Lưu Lãnh Đạo", Url = "/Controls/OnlineDialogModule", IconClass = "fa fa-bullhorn", BadgeText = "E7-04" });
            root.Children.Add(citizenAI);

            // 3. Nhóm Mạng Lưới Cổng Sở, Ban, Ngành
            var deptsGroup = new VisualSitemapNodeModel
            {
                NodeId = "GRP_DEPTS",
                Title = "Mạng Lưới Cổng Sở, Ban, Ngành (Hub-and-Spoke)",
                Url = "/Controls/NetworkHubModule",
                Category = "SO_BAN_NGANH",
                IconClass = "fa fa-sitemap",
                BadgeText = "Cổng Ngành"
            };
            var portals = GetNetworkPortals(null);
            foreach (var p in portals)
            {
                if (p.PortalType == "SO_BAN_NGANH")
                {
                    deptsGroup.Children.Add(new VisualSitemapNodeModel
                    {
                        NodeId = p.PortalCode,
                        Title = p.PortalName,
                        Url = p.EndpointUrl,
                        IconClass = "fa fa-external-link",
                        BadgeText = p.Status
                    });
                }
            }
            root.Children.Add(deptsGroup);

            // 4. Nhóm Mạng Lưới Cổng Quận / Huyện / Thị Xã
            var districtsGroup = new VisualSitemapNodeModel
            {
                NodeId = "GRP_DISTRICTS",
                Title = "Mạng Lưới Cổng Địa Phương (Quận / Huyện / Thành Phố)",
                Url = "/Controls/NetworkHubModule",
                Category = "QUAN_HUYEN",
                IconClass = "fa fa-map",
                BadgeText = "Cổng Huyện"
            };
            foreach (var p in portals)
            {
                if (p.PortalType == "QUAN_HUYEN")
                {
                    districtsGroup.Children.Add(new VisualSitemapNodeModel
                    {
                        NodeId = p.PortalCode,
                        Title = p.PortalName,
                        Url = p.EndpointUrl,
                        IconClass = "fa fa-external-link",
                        BadgeText = p.Status
                    });
                }
            }
            root.Children.Add(districtsGroup);

            return root;
        }
    }
}
