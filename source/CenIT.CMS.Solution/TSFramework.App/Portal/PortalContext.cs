using System;
using System.Web;

namespace TSFramework.App.Portal
{
    public static class PortalContext
    {
        private const string PORTAL_SETTINGS_KEY = "PortalContext_CurrentSettings";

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
                    settings = ResolveFromRequest(new HttpRequestWrapper(HttpContext.Current.Request));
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

        public static PortalSettings ResolveFromRequest(HttpRequestBase request)
        {
            if (request == null || request.Url == null)
            {
                return GetDefaultPortal();
            }

            // Fallback mặc định Portal 0 (Cổng mặc định)
            return GetDefaultPortal();
        }

        public static PortalSettings GetDefaultPortal()
        {
            return new PortalSettings
            {
                PortalId = 0,
                PortalCode = "DEFAULT",
                PortalName = "Cổng Thông Tin Điện Tử",
                DefaultLanguage = "vi-VN",
                DefaultSkin = "HomeLayout",
                DefaultContainer = "DefaultBox",
                HomeDirectory = "/Portals/0/",
                IsActive = true
            };
        }
    }
}
