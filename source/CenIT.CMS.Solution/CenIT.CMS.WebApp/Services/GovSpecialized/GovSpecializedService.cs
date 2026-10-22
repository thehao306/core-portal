using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Newtonsoft.Json;
using CenIT.CMS.WebApp.Models.GovSpecialized;

namespace CenIT.CMS.WebApp.Services.GovSpecialized
{
    public class GovSpecializedService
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

        // ==========================================
        // 1. [E8-01] CÔNG KHAI NGÂN SÁCH
        // ==========================================
        public List<BudgetReportModel> GetBudgetReports(int? year, int? categoryId, string keyword, int portalId = 0)
        {
            var list = new List<BudgetReportModel>();
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("p_NS_Budget_GetReports", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Year", (object)year ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CategoryId", (object)categoryId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Keyword", (object)keyword ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PortalId", portalId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new BudgetReportModel
                        {
                            ReportId = Convert.ToInt32(reader["ReportId"]),
                            YearId = Convert.ToInt32(reader["YearId"]),
                            BudgetYear = Convert.ToInt32(reader["BudgetYear"]),
                            CategoryId = Convert.ToInt32(reader["CategoryId"]),
                            CategoryCode = reader["CategoryCode"].ToString(),
                            CategoryName = reader["CategoryName"].ToString(),
                            Title = reader["Title"].ToString(),
                            DocNumber = reader["DocNumber"] != DBNull.Value ? reader["DocNumber"].ToString() : "",
                            IssueDate = reader["IssueDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["IssueDate"]) : null,
                            Signer = reader["Signer"] != DBNull.Value ? reader["Signer"].ToString() : "",
                            Summary = reader["Summary"] != DBNull.Value ? reader["Summary"].ToString() : "",
                            AttachFile = reader["AttachFile"] != DBNull.Value ? reader["AttachFile"].ToString() : "",
                            TotalEstimate = Convert.ToDecimal(reader["TotalEstimate"]),
                            TotalExecution = Convert.ToDecimal(reader["TotalExecution"]),
                            IsPublished = Convert.ToBoolean(reader["IsPublished"]),
                            CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["CreatedDate"]) : null
                        });
                    }
                }
            }
            return list;
        }

        public BudgetReportModel GetBudgetDetail(int reportId)
        {
            BudgetReportModel report = null;
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("p_NS_Budget_GetDetail", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReportId", reportId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        report = new BudgetReportModel
                        {
                            ReportId = Convert.ToInt32(reader["ReportId"]),
                            YearId = Convert.ToInt32(reader["YearId"]),
                            BudgetYear = Convert.ToInt32(reader["BudgetYear"]),
                            CategoryId = Convert.ToInt32(reader["CategoryId"]),
                            CategoryCode = reader["CategoryCode"].ToString(),
                            CategoryName = reader["CategoryName"].ToString(),
                            Title = reader["Title"].ToString(),
                            DocNumber = reader["DocNumber"] != DBNull.Value ? reader["DocNumber"].ToString() : "",
                            IssueDate = reader["IssueDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["IssueDate"]) : null,
                            Signer = reader["Signer"] != DBNull.Value ? reader["Signer"].ToString() : "",
                            Summary = reader["Summary"] != DBNull.Value ? reader["Summary"].ToString() : "",
                            XmlData = reader["XmlData"] != DBNull.Value ? reader["XmlData"].ToString() : "",
                            AttachFile = reader["AttachFile"] != DBNull.Value ? reader["AttachFile"].ToString() : "",
                            TotalEstimate = Convert.ToDecimal(reader["TotalEstimate"]),
                            TotalExecution = Convert.ToDecimal(reader["TotalExecution"]),
                            IsPublished = Convert.ToBoolean(reader["IsPublished"]),
                            CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["CreatedDate"]) : null,
                            Items = new List<BudgetItemDetailModel>()
                        };
                    }

                    if (report != null && reader.NextResult())
                    {
                        while (reader.Read())
                        {
                            report.Items.Add(new BudgetItemDetailModel
                            {
                                DetailId = Convert.ToInt32(reader["DetailId"]),
                                ReportId = Convert.ToInt32(reader["ReportId"]),
                                ItemCode = reader["ItemCode"].ToString(),
                                ItemName = reader["ItemName"].ToString(),
                                ItemType = reader["ItemType"].ToString(),
                                Unit = reader["Unit"] != DBNull.Value ? reader["Unit"].ToString() : "",
                                EstimateAmount = Convert.ToDecimal(reader["EstimateAmount"]),
                                ExecutionAmount = Convert.ToDecimal(reader["ExecutionAmount"]),
                                ComparePercent = Convert.ToDecimal(reader["ComparePercent"]),
                                Notes = reader["Notes"] != DBNull.Value ? reader["Notes"].ToString() : "",
                                SortOrder = Convert.ToInt32(reader["SortOrder"])
                            });
                        }
                    }
                }
            }
            return report;
        }

        // ==========================================
        // 2. [E8-02] BẢN ĐỒ QUY HOẠCH SỐ HÓA
        // ==========================================
        public List<PlanningModel> GetPlannings(int? typeId, string keyword, int portalId = 0)
        {
            var list = new List<PlanningModel>();
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("p_QH_Planning_GetList", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TypeId", (object)typeId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Keyword", (object)keyword ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PortalId", portalId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new PlanningModel
                        {
                            PlanningId = Convert.ToInt32(reader["PlanningId"]),
                            TypeId = Convert.ToInt32(reader["TypeId"]),
                            TypeCode = reader["TypeCode"].ToString(),
                            TypeName = reader["TypeName"].ToString(),
                            ProjectName = reader["ProjectName"].ToString(),
                            DecisionNumber = reader["DecisionNumber"] != DBNull.Value ? reader["DecisionNumber"].ToString() : "",
                            ApprovalDate = reader["ApprovalDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["ApprovalDate"]) : null,
                            Approver = reader["Approver"] != DBNull.Value ? reader["Approver"].ToString() : "",
                            Location = reader["Location"] != DBNull.Value ? reader["Location"].ToString() : "",
                            AreaHectare = Convert.ToDecimal(reader["AreaHectare"]),
                            Scale = reader["Scale"] != DBNull.Value ? reader["Scale"].ToString() : "",
                            CenterLat = Convert.ToDecimal(reader["CenterLat"]),
                            CenterLng = Convert.ToDecimal(reader["CenterLng"]),
                            ZoomLevel = Convert.ToInt32(reader["ZoomLevel"]),
                            CadFilePath = reader["CadFilePath"] != DBNull.Value ? reader["CadFilePath"].ToString() : "",
                            PdfFilePath = reader["PdfFilePath"] != DBNull.Value ? reader["PdfFilePath"].ToString() : "",
                            Thumbnail = reader["Thumbnail"] != DBNull.Value ? reader["Thumbnail"].ToString() : "",
                            Description = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : "",
                            Status = Convert.ToInt32(reader["Status"]),
                            CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["CreatedDate"]) : null
                        });
                    }
                }
            }
            return list;
        }

        public PlanningModel GetPlanningDetail(int planningId)
        {
            PlanningModel plan = null;
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("p_QH_Planning_GetDetail", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PlanningId", planningId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        plan = new PlanningModel
                        {
                            PlanningId = Convert.ToInt32(reader["PlanningId"]),
                            TypeId = Convert.ToInt32(reader["TypeId"]),
                            TypeCode = reader["TypeCode"].ToString(),
                            TypeName = reader["TypeName"].ToString(),
                            ProjectName = reader["ProjectName"].ToString(),
                            DecisionNumber = reader["DecisionNumber"] != DBNull.Value ? reader["DecisionNumber"].ToString() : "",
                            ApprovalDate = reader["ApprovalDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["ApprovalDate"]) : null,
                            Approver = reader["Approver"] != DBNull.Value ? reader["Approver"].ToString() : "",
                            Location = reader["Location"] != DBNull.Value ? reader["Location"].ToString() : "",
                            AreaHectare = Convert.ToDecimal(reader["AreaHectare"]),
                            Scale = reader["Scale"] != DBNull.Value ? reader["Scale"].ToString() : "",
                            CenterLat = Convert.ToDecimal(reader["CenterLat"]),
                            CenterLng = Convert.ToDecimal(reader["CenterLng"]),
                            ZoomLevel = Convert.ToInt32(reader["ZoomLevel"]),
                            GeoJsonData = reader["GeoJsonData"] != DBNull.Value ? reader["GeoJsonData"].ToString() : "",
                            CadFilePath = reader["CadFilePath"] != DBNull.Value ? reader["CadFilePath"].ToString() : "",
                            PdfFilePath = reader["PdfFilePath"] != DBNull.Value ? reader["PdfFilePath"].ToString() : "",
                            Thumbnail = reader["Thumbnail"] != DBNull.Value ? reader["Thumbnail"].ToString() : "",
                            Description = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : "",
                            Status = Convert.ToInt32(reader["Status"]),
                            CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["CreatedDate"]) : null,
                            Zones = new List<PlanningZoneModel>()
                        };
                    }

                    if (plan != null && reader.NextResult())
                    {
                        while (reader.Read())
                        {
                            plan.Zones.Add(new PlanningZoneModel
                            {
                                ZoneId = Convert.ToInt32(reader["ZoneId"]),
                                PlanningId = Convert.ToInt32(reader["PlanningId"]),
                                ZoneCode = reader["ZoneCode"].ToString(),
                                ZoneName = reader["ZoneName"].ToString(),
                                LandUseType = reader["LandUseType"] != DBNull.Value ? reader["LandUseType"].ToString() : "",
                                MaxFloors = Convert.ToInt32(reader["MaxFloors"]),
                                HeightLimit = Convert.ToDecimal(reader["HeightLimit"]),
                                DensityPercent = Convert.ToDecimal(reader["DensityPercent"]),
                                PolygonGeoJson = reader["PolygonGeoJson"] != DBNull.Value ? reader["PolygonGeoJson"].ToString() : "",
                                Notes = reader["Notes"] != DBNull.Value ? reader["Notes"].ToString() : ""
                            });
                        }
                    }
                }
            }
            return plan;
        }

        // ==========================================
        // 3. [E8-03] DOANH NGHIỆP ĐỊA PHƯƠNG
        // ==========================================
        public List<EnterpriseModel> GetEnterprises(int? industryId, string district, string keyword, int portalId = 0)
        {
            var list = new List<EnterpriseModel>();
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("p_DN_Enterprise_GetList", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IndustryId", (object)industryId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@District", (object)district ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Keyword", (object)keyword ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PortalId", portalId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new EnterpriseModel
                        {
                            EnterpriseId = Convert.ToInt32(reader["EnterpriseId"]),
                            TaxCode = reader["TaxCode"].ToString(),
                            EnterpriseName = reader["EnterpriseName"].ToString(),
                            ShortName = reader["ShortName"] != DBNull.Value ? reader["ShortName"].ToString() : "",
                            LegalRepresentative = reader["LegalRepresentative"].ToString(),
                            IndustryId = Convert.ToInt32(reader["IndustryId"]),
                            IndustryCode = reader["IndustryCode"].ToString(),
                            IndustryName = reader["IndustryName"].ToString(),
                            Address = reader["Address"].ToString(),
                            DistrictName = reader["DistrictName"] != DBNull.Value ? reader["DistrictName"].ToString() : "",
                            Phone = reader["Phone"] != DBNull.Value ? reader["Phone"].ToString() : "",
                            Email = reader["Email"] != DBNull.Value ? reader["Email"].ToString() : "",
                            Website = reader["Website"] != DBNull.Value ? reader["Website"].ToString() : "",
                            CharterCapital = Convert.ToDecimal(reader["CharterCapital"]),
                            EstablishedDate = reader["EstablishedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["EstablishedDate"]) : null,
                            ActiveStatus = reader["ActiveStatus"] != DBNull.Value ? reader["ActiveStatus"].ToString() : "",
                            Notes = reader["Notes"] != DBNull.Value ? reader["Notes"].ToString() : ""
                        });
                    }
                }
            }
            return list;
        }

        public EnterpriseModel GetEnterpriseDetail(int enterpriseId = 0, string taxCode = null)
        {
            EnterpriseModel ent = null;
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("p_DN_Enterprise_GetDetail", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EnterpriseId", enterpriseId);
                cmd.Parameters.AddWithValue("@TaxCode", (object)taxCode ?? DBNull.Value);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        ent = new EnterpriseModel
                        {
                            EnterpriseId = Convert.ToInt32(reader["EnterpriseId"]),
                            TaxCode = reader["TaxCode"].ToString(),
                            EnterpriseName = reader["EnterpriseName"].ToString(),
                            ShortName = reader["ShortName"] != DBNull.Value ? reader["ShortName"].ToString() : "",
                            LegalRepresentative = reader["LegalRepresentative"].ToString(),
                            IndustryId = Convert.ToInt32(reader["IndustryId"]),
                            IndustryCode = reader["IndustryCode"].ToString(),
                            IndustryName = reader["IndustryName"].ToString(),
                            Address = reader["Address"].ToString(),
                            DistrictName = reader["DistrictName"] != DBNull.Value ? reader["DistrictName"].ToString() : "",
                            Phone = reader["Phone"] != DBNull.Value ? reader["Phone"].ToString() : "",
                            Email = reader["Email"] != DBNull.Value ? reader["Email"].ToString() : "",
                            Website = reader["Website"] != DBNull.Value ? reader["Website"].ToString() : "",
                            CharterCapital = Convert.ToDecimal(reader["CharterCapital"]),
                            EstablishedDate = reader["EstablishedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["EstablishedDate"]) : null,
                            ActiveStatus = reader["ActiveStatus"] != DBNull.Value ? reader["ActiveStatus"].ToString() : "",
                            Notes = reader["Notes"] != DBNull.Value ? reader["Notes"].ToString() : "",
                            CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["CreatedDate"]) : null
                        };
                    }
                }
            }
            return ent;
        }

        // ==========================================
        // 4. [E8-04] DỰ ÁN ĐẦU TƯ CÔNG & GIẢI NGÂN
        // ==========================================
        public List<InvestmentProjectModel> GetPublicProjects(int? groupId, string keyword, int portalId = 0)
        {
            var list = new List<InvestmentProjectModel>();
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("p_DA_Project_GetList", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@GroupId", (object)groupId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Keyword", (object)keyword ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PortalId", portalId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new InvestmentProjectModel
                        {
                            ProjectId = Convert.ToInt32(reader["ProjectId"]),
                            ProjectCode = reader["ProjectCode"].ToString(),
                            ProjectName = reader["ProjectName"].ToString(),
                            GroupId = Convert.ToInt32(reader["GroupId"]),
                            GroupCode = reader["GroupCode"].ToString(),
                            GroupName = reader["GroupName"].ToString(),
                            InvestorName = reader["InvestorName"].ToString(),
                            Location = reader["Location"] != DBNull.Value ? reader["Location"].ToString() : "",
                            TotalInvestment = Convert.ToDecimal(reader["TotalInvestment"]),
                            StateBudgetShare = Convert.ToDecimal(reader["StateBudgetShare"]),
                            OtherBudgetShare = Convert.ToDecimal(reader["OtherBudgetShare"]),
                            StartYear = reader["StartYear"] != DBNull.Value ? (int?)Convert.ToInt32(reader["StartYear"]) : null,
                            EndYear = reader["EndYear"] != DBNull.Value ? (int?)Convert.ToInt32(reader["EndYear"]) : null,
                            ProgressPercent = Convert.ToDecimal(reader["ProgressPercent"]),
                            DisbursedAmount = Convert.ToDecimal(reader["DisbursedAmount"]),
                            CurrentPhase = reader["CurrentPhase"] != DBNull.Value ? reader["CurrentPhase"].ToString() : "",
                            FileAttach = reader["FileAttach"] != DBNull.Value ? reader["FileAttach"].ToString() : "",
                            Description = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : "",
                            Status = Convert.ToInt32(reader["Status"]),
                            CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["CreatedDate"]) : null
                        });
                    }
                }
            }
            return list;
        }

        public InvestmentProjectModel GetProjectDetail(int projectId)
        {
            InvestmentProjectModel proj = null;
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("p_DA_Project_GetDetail", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProjectId", projectId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        proj = new InvestmentProjectModel
                        {
                            ProjectId = Convert.ToInt32(reader["ProjectId"]),
                            ProjectCode = reader["ProjectCode"].ToString(),
                            ProjectName = reader["ProjectName"].ToString(),
                            GroupId = Convert.ToInt32(reader["GroupId"]),
                            GroupCode = reader["GroupCode"].ToString(),
                            GroupName = reader["GroupName"].ToString(),
                            InvestorName = reader["InvestorName"].ToString(),
                            Location = reader["Location"] != DBNull.Value ? reader["Location"].ToString() : "",
                            TotalInvestment = Convert.ToDecimal(reader["TotalInvestment"]),
                            StateBudgetShare = Convert.ToDecimal(reader["StateBudgetShare"]),
                            OtherBudgetShare = Convert.ToDecimal(reader["OtherBudgetShare"]),
                            StartYear = reader["StartYear"] != DBNull.Value ? (int?)Convert.ToInt32(reader["StartYear"]) : null,
                            EndYear = reader["EndYear"] != DBNull.Value ? (int?)Convert.ToInt32(reader["EndYear"]) : null,
                            ProgressPercent = Convert.ToDecimal(reader["ProgressPercent"]),
                            DisbursedAmount = Convert.ToDecimal(reader["DisbursedAmount"]),
                            CurrentPhase = reader["CurrentPhase"] != DBNull.Value ? reader["CurrentPhase"].ToString() : "",
                            FileAttach = reader["FileAttach"] != DBNull.Value ? reader["FileAttach"].ToString() : "",
                            Description = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : "",
                            Status = Convert.ToInt32(reader["Status"]),
                            CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["CreatedDate"]) : null,
                            Milestones = new List<ProjectMilestoneModel>()
                        };
                    }

                    if (proj != null && reader.NextResult())
                    {
                        while (reader.Read())
                        {
                            proj.Milestones.Add(new ProjectMilestoneModel
                            {
                                MilestoneId = Convert.ToInt32(reader["MilestoneId"]),
                                ProjectId = Convert.ToInt32(reader["ProjectId"]),
                                MilestoneDate = Convert.ToDateTime(reader["MilestoneDate"]),
                                MilestoneTitle = reader["MilestoneTitle"].ToString(),
                                PlanAmount = Convert.ToDecimal(reader["PlanAmount"]),
                                ActualDisbursed = Convert.ToDecimal(reader["ActualDisbursed"]),
                                ProgressNote = reader["ProgressNote"] != DBNull.Value ? reader["ProgressNote"].ToString() : "",
                                SortOrder = Convert.ToInt32(reader["SortOrder"])
                            });
                        }
                    }
                }
            }
            return proj;
        }

        // ==========================================
        // 5. [E8-05] ĐỀ TÀI KHOA HỌC CÔNG NGHỆ
        // ==========================================
        public List<ScienceTopicModel> GetScienceTopics(int? categoryId, int? fieldId, string keyword, int portalId = 0)
        {
            var list = new List<ScienceTopicModel>();
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("p_KH_Topic_GetList", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CategoryId", (object)categoryId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FieldId", (object)fieldId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Keyword", (object)keyword ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PortalId", portalId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new ScienceTopicModel
                        {
                            TopicId = Convert.ToInt32(reader["TopicId"]),
                            TopicCode = reader["TopicCode"].ToString(),
                            TopicName = reader["TopicName"].ToString(),
                            CategoryId = Convert.ToInt32(reader["CategoryId"]),
                            CategoryCode = reader["CategoryCode"].ToString(),
                            CategoryName = reader["CategoryName"].ToString(),
                            FieldId = Convert.ToInt32(reader["FieldId"]),
                            FieldCode = reader["FieldCode"].ToString(),
                            FieldName = reader["FieldName"].ToString(),
                            LeaderName = reader["LeaderName"].ToString(),
                            LeaderTitle = reader["LeaderTitle"] != DBNull.Value ? reader["LeaderTitle"].ToString() : "",
                            HostOrganization = reader["HostOrganization"].ToString(),
                            TotalBudget = Convert.ToDecimal(reader["TotalBudget"]),
                            DurationMonths = Convert.ToInt32(reader["DurationMonths"]),
                            StartDate = reader["StartDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["StartDate"]) : null,
                            EndDate = reader["EndDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["EndDate"]) : null,
                            AcceptanceRating = reader["AcceptanceRating"] != DBNull.Value ? reader["AcceptanceRating"].ToString() : "",
                            Abstract = reader["Abstract"] != DBNull.Value ? reader["Abstract"].ToString() : "",
                            PracticalApplication = reader["PracticalApplication"] != DBNull.Value ? reader["PracticalApplication"].ToString() : "",
                            ResultDocuments = reader["ResultDocuments"] != DBNull.Value ? reader["ResultDocuments"].ToString() : "",
                            Status = Convert.ToInt32(reader["Status"]),
                            CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["CreatedDate"]) : null
                        });
                    }
                }
            }
            return list;
        }

        public ScienceTopicModel GetScienceTopicDetail(int topicId)
        {
            ScienceTopicModel topic = null;
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("p_KH_Topic_GetDetail", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TopicId", topicId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        topic = new ScienceTopicModel
                        {
                            TopicId = Convert.ToInt32(reader["TopicId"]),
                            TopicCode = reader["TopicCode"].ToString(),
                            TopicName = reader["TopicName"].ToString(),
                            CategoryId = Convert.ToInt32(reader["CategoryId"]),
                            CategoryCode = reader["CategoryCode"].ToString(),
                            CategoryName = reader["CategoryName"].ToString(),
                            FieldId = Convert.ToInt32(reader["FieldId"]),
                            FieldCode = reader["FieldCode"].ToString(),
                            FieldName = reader["FieldName"].ToString(),
                            LeaderName = reader["LeaderName"].ToString(),
                            LeaderTitle = reader["LeaderTitle"] != DBNull.Value ? reader["LeaderTitle"].ToString() : "",
                            HostOrganization = reader["HostOrganization"].ToString(),
                            TotalBudget = Convert.ToDecimal(reader["TotalBudget"]),
                            DurationMonths = Convert.ToInt32(reader["DurationMonths"]),
                            StartDate = reader["StartDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["StartDate"]) : null,
                            EndDate = reader["EndDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["EndDate"]) : null,
                            AcceptanceRating = reader["AcceptanceRating"] != DBNull.Value ? reader["AcceptanceRating"].ToString() : "",
                            Abstract = reader["Abstract"] != DBNull.Value ? reader["Abstract"].ToString() : "",
                            PracticalApplication = reader["PracticalApplication"] != DBNull.Value ? reader["PracticalApplication"].ToString() : "",
                            ResultDocuments = reader["ResultDocuments"] != DBNull.Value ? reader["ResultDocuments"].ToString() : "",
                            Status = Convert.ToInt32(reader["Status"]),
                            CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["CreatedDate"]) : null
                        };
                    }
                }
            }
            return topic;
        }

        // ==========================================
        // 6. [E8-06] THỦ TỤC HÀNH CHÍNH & DVC
        // ==========================================
        public List<AdminProcedureModel> GetAdminProcedures(int? agencyId, int? fieldId, int? levelType, string keyword, int portalId = 0)
        {
            var list = new List<AdminProcedureModel>();
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("p_TTHC_Procedure_GetList", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AgencyId", (object)agencyId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FieldId", (object)fieldId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LevelType", (object)levelType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Keyword", (object)keyword ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PortalId", portalId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var proc = new AdminProcedureModel
                        {
                            ProcedureId = Convert.ToInt32(reader["ProcedureId"]),
                            ProcedureCode = reader["ProcedureCode"].ToString(),
                            ProcedureName = reader["ProcedureName"].ToString(),
                            AgencyId = Convert.ToInt32(reader["AgencyId"]),
                            AgencyCode = reader["AgencyCode"].ToString(),
                            AgencyName = reader["AgencyName"].ToString(),
                            FieldId = Convert.ToInt32(reader["FieldId"]),
                            FieldCode = reader["FieldCode"].ToString(),
                            FieldName = reader["FieldName"].ToString(),
                            LevelType = Convert.ToInt32(reader["LevelType"]),
                            ExecutionTime = reader["ExecutionTime"] != DBNull.Value ? reader["ExecutionTime"].ToString() : "",
                            FeeText = reader["FeeText"] != DBNull.Value ? reader["FeeText"].ToString() : "",
                            ApplicationFormsJson = reader["ApplicationFormsJson"] != DBNull.Value ? reader["ApplicationFormsJson"].ToString() : "",
                            OnlineServiceUrl = reader["OnlineServiceUrl"] != DBNull.Value ? reader["OnlineServiceUrl"].ToString() : "",
                            Status = Convert.ToInt32(reader["Status"]),
                            CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["CreatedDate"]) : null
                        };

                        if (!string.IsNullOrEmpty(proc.ApplicationFormsJson))
                        {
                            try
                            {
                                proc.Attachments = JsonConvert.DeserializeObject<List<ProcedureFormAttachment>>(proc.ApplicationFormsJson) ?? new List<ProcedureFormAttachment>();
                            }
                            catch { }
                        }

                        list.Add(proc);
                    }
                }
            }
            return list;
        }

        public AdminProcedureModel GetAdminProcedureDetail(int procedureId = 0, string procedureCode = null)
        {
            AdminProcedureModel proc = null;
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("p_TTHC_Procedure_GetDetail", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProcedureId", procedureId);
                cmd.Parameters.AddWithValue("@ProcedureCode", (object)procedureCode ?? DBNull.Value);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        proc = new AdminProcedureModel
                        {
                            ProcedureId = Convert.ToInt32(reader["ProcedureId"]),
                            ProcedureCode = reader["ProcedureCode"].ToString(),
                            ProcedureName = reader["ProcedureName"].ToString(),
                            AgencyId = Convert.ToInt32(reader["AgencyId"]),
                            AgencyCode = reader["AgencyCode"].ToString(),
                            AgencyName = reader["AgencyName"].ToString(),
                            FieldId = Convert.ToInt32(reader["FieldId"]),
                            FieldCode = reader["FieldCode"].ToString(),
                            FieldName = reader["FieldName"].ToString(),
                            LevelType = Convert.ToInt32(reader["LevelType"]),
                            ExecutionTime = reader["ExecutionTime"] != DBNull.Value ? reader["ExecutionTime"].ToString() : "",
                            FeeText = reader["FeeText"] != DBNull.Value ? reader["FeeText"].ToString() : "",
                            ApplicationFormsJson = reader["ApplicationFormsJson"] != DBNull.Value ? reader["ApplicationFormsJson"].ToString() : "",
                            ProcessStepsHtml = reader["ProcessStepsHtml"] != DBNull.Value ? reader["ProcessStepsHtml"].ToString() : "",
                            LegalBasisHtml = reader["LegalBasisHtml"] != DBNull.Value ? reader["LegalBasisHtml"].ToString() : "",
                            OnlineServiceUrl = reader["OnlineServiceUrl"] != DBNull.Value ? reader["OnlineServiceUrl"].ToString() : "",
                            Status = Convert.ToInt32(reader["Status"]),
                            CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["CreatedDate"]) : null
                        };

                        if (!string.IsNullOrEmpty(proc.ApplicationFormsJson))
                        {
                            try
                            {
                                proc.Attachments = JsonConvert.DeserializeObject<List<ProcedureFormAttachment>>(proc.ApplicationFormsJson) ?? new List<ProcedureFormAttachment>();
                            }
                            catch { }
                        }
                    }
                }
            }
            return proc;
        }

        // ==========================================
        // 7. [E8-07] CÔNG BÁO ĐIỆN TỬ & FLIPBOOK
        // ==========================================
        public List<GazetteIssueModel> GetGazetteIssues(int? year, string keyword, int portalId = 0)
        {
            var list = new List<GazetteIssueModel>();
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("p_CB_Gazette_GetIssues", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Year", (object)year ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Keyword", (object)keyword ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PortalId", portalId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new GazetteIssueModel
                        {
                            IssueId = Convert.ToInt32(reader["IssueId"]),
                            IssueNumber = reader["IssueNumber"].ToString(),
                            Year = Convert.ToInt32(reader["Year"]),
                            IssueDate = Convert.ToDateTime(reader["IssueDate"]),
                            Title = reader["Title"].ToString(),
                            CoverImage = reader["CoverImage"] != DBNull.Value ? reader["CoverImage"].ToString() : "",
                            PdfFilePath = reader["PdfFilePath"].ToString(),
                            TotalPages = Convert.ToInt32(reader["TotalPages"]),
                            Description = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : "",
                            CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["CreatedDate"]) : null
                        });
                    }
                }
            }
            return list;
        }

        public GazetteIssueModel GetGazetteDetail(int issueId)
        {
            GazetteIssueModel issue = null;
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("p_CB_Gazette_GetDetail", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IssueId", issueId);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        issue = new GazetteIssueModel
                        {
                            IssueId = Convert.ToInt32(reader["IssueId"]),
                            IssueNumber = reader["IssueNumber"].ToString(),
                            Year = Convert.ToInt32(reader["Year"]),
                            IssueDate = Convert.ToDateTime(reader["IssueDate"]),
                            Title = reader["Title"].ToString(),
                            CoverImage = reader["CoverImage"] != DBNull.Value ? reader["CoverImage"].ToString() : "",
                            PdfFilePath = reader["PdfFilePath"].ToString(),
                            TotalPages = Convert.ToInt32(reader["TotalPages"]),
                            Description = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : "",
                            CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["CreatedDate"]) : null,
                            Articles = new List<GazetteArticleModel>()
                        };
                    }

                    if (issue != null && reader.NextResult())
                    {
                        while (reader.Read())
                        {
                            issue.Articles.Add(new GazetteArticleModel
                            {
                                ArticleId = Convert.ToInt32(reader["ArticleId"]),
                                IssueId = Convert.ToInt32(reader["IssueId"]),
                                DocumentNumber = reader["DocumentNumber"].ToString(),
                                IssueDate = reader["IssueDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["IssueDate"]) : null,
                                Signer = reader["Signer"] != DBNull.Value ? reader["Signer"].ToString() : "",
                                Organization = reader["Organization"] != DBNull.Value ? reader["Organization"].ToString() : "",
                                Title = reader["Title"].ToString(),
                                Summary = reader["Summary"] != DBNull.Value ? reader["Summary"].ToString() : "",
                                StartPage = Convert.ToInt32(reader["StartPage"]),
                                SortOrder = Convert.ToInt32(reader["SortOrder"])
                            });
                        }
                    }
                }
            }
            return issue;
        }
    }
}
