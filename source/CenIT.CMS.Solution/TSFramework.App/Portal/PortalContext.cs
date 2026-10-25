using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Caching;

namespace TSFramework.App.Portal
{
    public static class PortalContext
    {
        private const string PORTAL_SETTINGS_KEY = "PortalContext_CurrentSettings";
        private const string CACHE_KEY_ALIAS_MAP = "Sys_PortalAliases_Map";
        private const string CACHE_KEY_ACTIVE_PORTALS = "Sys_Portals_ActiveList";
        private static readonly object CacheSyncRoot = new object();

        // Chống Host Header Injection: chỉ cho phép ký tự tên miền/IP và cổng hợp lệ
        private static readonly Regex SafeHostRegex = new Regex(@"^[a-zA-Z0-9.\-:]+$", RegexOptions.Compiled);

        public static PortalSettings Current
        {
            get
            {
                if (HttpContext.Current == null)
                {
                    return GetDefaultPortal();
                }

                var settings = HttpContext.Current.Items[PORTAL_SETTINGS_KEY] as PortalSettings;
                if (settings == null)
                {
                    HttpRequestBase requestWrapper = null;
                    try
                    {
                        requestWrapper = new HttpRequestWrapper(HttpContext.Current.Request);
                    }
                    catch
                    {
                        return GetDefaultPortal();
                    }

                    settings = ResolveFromRequest(requestWrapper);
                    HttpContext.Current.Items[PORTAL_SETTINGS_KEY] = settings;
                }
                return settings;
            }
            set
            {
                if (HttpContext.Current != null)
                {
                    HttpContext.Current.Items[PORTAL_SETTINGS_KEY] = value;
                }
            }
        }

        /// <summary>
        /// Phân giải Portal từ HttpRequest dựa trên ?portalId=, Host + Sub-path, Host:Port hoặc Host.
        /// Kết hợp Cache RAM (HttpRuntime.Cache["Sys_PortalAliases_Map"]) thời gian sống 10 phút.
        /// </summary>
        public static PortalSettings ResolveFromRequest(HttpRequestBase request)
        {
            if (request == null || request.Url == null)
            {
                return GetDefaultPortal();
            }

            try
            {
                var activePortals = GetAllActivePortals();
                var aliasMap = GetOrLoadAliasMap();

                // (1) Hỗ trợ nhận diện qua query parameter ?portalId= (dùng khi preview/test đa cổng)
                string queryPortalId = request.QueryString != null ? request.QueryString["portalId"] : null;
                int requestedPortalId;
                if (!string.IsNullOrWhiteSpace(queryPortalId) && int.TryParse(queryPortalId.Trim(), out requestedPortalId) && requestedPortalId >= 0)
                {
                    var matchedById = activePortals.FirstOrDefault(p => p.PortalId == requestedPortalId);
                    if (matchedById != null)
                    {
                        return matchedById.Clone(matchedById.PrimaryHttpAlias);
                    }
                }

                // Kiểm tra và làm sạch Host header chống Host Header Injection
                string rawHost = request.Headers != null ? request.Headers["Host"] : null;
                if (string.IsNullOrWhiteSpace(rawHost))
                {
                    rawHost = request.Url.Authority;
                }
                rawHost = (rawHost ?? string.Empty).Trim().ToLowerInvariant();

                if (string.IsNullOrWhiteSpace(rawHost) || !SafeHostRegex.IsMatch(rawHost))
                {
                    return GetDefaultPortal();
                }

                string hostWithoutPort = rawHost;
                int colonIdx = rawHost.IndexOf(':');
                if (colonIdx > 0)
                {
                    hostWithoutPort = rawHost.Substring(0, colonIdx);
                }

                // Trích xuất segment đầu tiên của đường dẫn (ví dụ: /portal-skhcn/tin-tuc -> portal-skhcn)
                string appRelativePath = request.AppRelativeCurrentExecutionFilePath ?? request.Url.AbsolutePath ?? string.Empty;
                string cleanPath = appRelativePath.TrimStart('~', '/').ToLowerInvariant();
                string firstSegment = string.Empty;
                if (!string.IsNullOrEmpty(cleanPath))
                {
                    int slashIdx = cleanPath.IndexOf('/');
                    firstSegment = slashIdx > 0 ? cleanPath.Substring(0, slashIdx) : cleanPath;
                }

                PortalSettings resolved;

                // (2) Kiểm tra host + firstPathSegment (ví dụ: localhost:8088/portal-skhcn)
                if (!string.IsNullOrEmpty(firstSegment))
                {
                    string hostWithSegment = rawHost + "/" + firstSegment;
                    if (aliasMap.TryGetValue(hostWithSegment, out resolved) && resolved != null)
                    {
                        return resolved.Clone(hostWithSegment);
                    }

                    string hostNoPortWithSegment = hostWithoutPort + "/" + firstSegment;
                    if (aliasMap.TryGetValue(hostNoPortWithSegment, out resolved) && resolved != null)
                    {
                        return resolved.Clone(hostNoPortWithSegment);
                    }
                }

                // (3) Kiểm tra host đầy đủ có port (ví dụ: skhcn.portal.tdt.vn hoặc localhost:8088)
                if (aliasMap.TryGetValue(rawHost, out resolved) && resolved != null)
                {
                    return resolved.Clone(rawHost);
                }

                // (4) Kiểm tra hostWithoutPort (ví dụ: localhost hoặc portal.tdt.vn)
                if (aliasMap.TryGetValue(hostWithoutPort, out resolved) && resolved != null)
                {
                    return resolved.Clone(hostWithoutPort);
                }

                // Fallback về Portal 0 trong danh sách active nếu có
                var portalZero = activePortals.FirstOrDefault(p => p.PortalId == 0);
                if (portalZero != null)
                {
                    return portalZero.Clone();
                }
            }
            catch
            {
                // Thread-safe fallback khi DB hoặc Request phát sinh ngoại lệ
            }

            return GetDefaultPortal();
        }

        /// <summary>
        /// Trả về danh sách tất cả Portal đang hoạt động (IsActive = 1) từ Cache hoặc SQL Server.
        /// </summary>
        public static IReadOnlyList<PortalSettings> GetAllActivePortals()
        {
            var cached = HttpRuntime.Cache[CACHE_KEY_ACTIVE_PORTALS] as List<PortalSettings>;
            if (cached != null && cached.Count > 0)
            {
                return cached;
            }

            lock (CacheSyncRoot)
            {
                cached = HttpRuntime.Cache[CACHE_KEY_ACTIVE_PORTALS] as List<PortalSettings>;
                if (cached != null && cached.Count > 0)
                {
                    return cached;
                }

                Dictionary<string, PortalSettings> aliasMap;
                List<PortalSettings> activePortals;
                LoadPortalsFromDatabase(out activePortals, out aliasMap);

                return activePortals;
            }
        }

        /// <summary>
        /// Xóa bộ nhớ đệm ánh xạ Portal khi thêm/sửa/xóa Portal hoặc Alias.
        /// </summary>
        public static void InvalidateCache()
        {
            lock (CacheSyncRoot)
            {
                HttpRuntime.Cache.Remove(CACHE_KEY_ALIAS_MAP);
                HttpRuntime.Cache.Remove(CACHE_KEY_ACTIVE_PORTALS);
            }
        }

        private static Dictionary<string, PortalSettings> GetOrLoadAliasMap()
        {
            var cachedMap = HttpRuntime.Cache[CACHE_KEY_ALIAS_MAP] as Dictionary<string, PortalSettings>;
            if (cachedMap != null && cachedMap.Count > 0)
            {
                return cachedMap;
            }

            lock (CacheSyncRoot)
            {
                cachedMap = HttpRuntime.Cache[CACHE_KEY_ALIAS_MAP] as Dictionary<string, PortalSettings>;
                if (cachedMap != null && cachedMap.Count > 0)
                {
                    return cachedMap;
                }

                Dictionary<string, PortalSettings> aliasMap;
                List<PortalSettings> activePortals;
                LoadPortalsFromDatabase(out activePortals, out aliasMap);

                return aliasMap;
            }
        }

        private static void LoadPortalsFromDatabase(out List<PortalSettings> activePortals, out Dictionary<string, PortalSettings> aliasMap)
        {
            activePortals = new List<PortalSettings>();
            aliasMap = new Dictionary<string, PortalSettings>(StringComparer.OrdinalIgnoreCase);

            try
            {
                var connSetting = ConfigurationManager.ConnectionStrings["CMSConn"];
                if (connSetting != null && !string.IsNullOrWhiteSpace(connSetting.ConnectionString))
                {
                    var portalById = new Dictionary<int, PortalSettings>();

                    using (var conn = new SqlConnection(connSetting.ConnectionString))
                    {
                        conn.Open();

                        // 1. Nạp danh sách Portal hoạt động
                        using (var cmd = new SqlCommand("dbo.p_Sys_Portal_GetAllActive", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.CommandTimeout = 15;
                            using (var reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    var p = new PortalSettings
                                    {
                                        PortalId = reader["PortalId"] != DBNull.Value ? Convert.ToInt32(reader["PortalId"]) : 0,
                                        PortalCode = reader["PortalCode"] != DBNull.Value ? Convert.ToString(reader["PortalCode"]) : "DEFAULT",
                                        PortalName = reader["PortalName"] != DBNull.Value ? Convert.ToString(reader["PortalName"]) : "Cổng Thông Tin Điện Tử",
                                        DefaultLanguage = reader["DefaultLanguage"] != DBNull.Value ? Convert.ToString(reader["DefaultLanguage"]) : "vi-VN",
                                        DefaultSkin = reader["DefaultSkin"] != DBNull.Value ? Convert.ToString(reader["DefaultSkin"]) : "HomeLayout",
                                        DefaultContainer = reader["DefaultContainer"] != DBNull.Value ? Convert.ToString(reader["DefaultContainer"]) : "DefaultBox",
                                        HomeDirectory = reader["HomeDirectory"] != DBNull.Value ? Convert.ToString(reader["HomeDirectory"]) : "/Portals/0/",
                                        LogoFile = reader["LogoFile"] != DBNull.Value ? Convert.ToString(reader["LogoFile"]) : null,
                                        FaviconFile = reader["FaviconFile"] != DBNull.Value ? Convert.ToString(reader["FaviconFile"]) : null,
                                        FooterText = reader["FooterText"] != DBNull.Value ? Convert.ToString(reader["FooterText"]) : null,
                                        IsActive = reader["IsActive"] == DBNull.Value || Convert.ToBoolean(reader["IsActive"]),
                                        PrimaryHttpAlias = reader["PrimaryHttpAlias"] != DBNull.Value ? Convert.ToString(reader["PrimaryHttpAlias"]) : "portal.tdt.vn"
                                    };
                                    p.MatchedAlias = p.PrimaryHttpAlias;
                                    activePortals.Add(p);
                                    portalById[p.PortalId] = p;
                                }
                            }
                        }

                        // 2. Nạp danh sách Alias của các Portal hoạt động
                        const string aliasSql = @"
                            SELECT a.PortalId, a.HttpAlias, a.IsPrimary
                            FROM dbo.Sys_PortalAliases a WITH (NOLOCK)
                            INNER JOIN dbo.Sys_Portals p WITH (NOLOCK) ON a.PortalId = p.PortalId
                            WHERE p.IsActive = 1
                            ORDER BY a.IsPrimary DESC, a.PortalAliasId ASC;";

                        using (var cmdAlias = new SqlCommand(aliasSql, conn))
                        {
                            cmdAlias.CommandType = CommandType.Text;
                            cmdAlias.CommandTimeout = 15;
                            using (var reader = cmdAlias.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    int portalId = reader["PortalId"] != DBNull.Value ? Convert.ToInt32(reader["PortalId"]) : 0;
                                    string httpAlias = reader["HttpAlias"] != DBNull.Value ? Convert.ToString(reader["HttpAlias"]).Trim().ToLowerInvariant() : string.Empty;

                                    PortalSettings targetPortal;
                                    if (!string.IsNullOrEmpty(httpAlias) && portalById.TryGetValue(portalId, out targetPortal))
                                    {
                                        if (!aliasMap.ContainsKey(httpAlias))
                                        {
                                            aliasMap[httpAlias] = targetPortal.Clone(httpAlias);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                // Fallback an toàn nếu kết nối SQL tạm thời gián đoạn
            }

            if (activePortals.Count == 0)
            {
                var defaultPortal = GetDefaultPortal();
                activePortals.Add(defaultPortal);
                aliasMap["portal.tdt.vn"] = defaultPortal;
                aliasMap["localhost:8088"] = defaultPortal;
                aliasMap["localhost"] = defaultPortal;
            }

            HttpRuntime.Cache.Insert(
                CACHE_KEY_ACTIVE_PORTALS,
                activePortals,
                null,
                DateTime.UtcNow.AddMinutes(10),
                Cache.NoSlidingExpiration);

            HttpRuntime.Cache.Insert(
                CACHE_KEY_ALIAS_MAP,
                aliasMap,
                null,
                DateTime.UtcNow.AddMinutes(10),
                Cache.NoSlidingExpiration);
        }

        public static PortalSettings GetDefaultPortal()
        {
            return new PortalSettings
            {
                PortalId = 0,
                PortalCode = "DEFAULT",
                PortalName = "Portal T - Cổng Thông Tin Điện Tử Trung Tâm",
                DefaultLanguage = "vi-VN",
                DefaultSkin = "HomeLayout",
                DefaultContainer = "DefaultBox",
                HomeDirectory = "/Portals/0/",
                PrimaryHttpAlias = "portal.tdt.vn",
                MatchedAlias = "portal.tdt.vn",
                IsActive = true
            };
        }
    }
}
