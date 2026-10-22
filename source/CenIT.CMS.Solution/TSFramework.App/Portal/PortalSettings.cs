using System;

namespace TSFramework.App.Portal
{
    [Serializable]
    public class PortalSettings
    {
        public int PortalId { get; set; } = 0;
        public string PortalCode { get; set; } = "DEFAULT";
        public string PortalName { get; set; } = "Cổng Thông Tin Điện Tử";
        public string DefaultLanguage { get; set; } = "vi-VN";
        public string DefaultSkin { get; set; } = "HomeLayout";
        public string DefaultContainer { get; set; } = "DefaultBox";
        public string HomeDirectory { get; set; } = "/Portals/0/";
        public string LogoFile { get; set; }
        public string FaviconFile { get; set; }
        public string FooterText { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
