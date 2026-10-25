using System;

namespace TSFramework.App.Portal
{
    [Serializable]
    public class PortalSettings
    {
        public int PortalId { get; set; } = 0;
        public string PortalCode { get; set; } = "DEFAULT";
        public string PortalName { get; set; } = "Portal T - Cổng Thông Tin Điện Tử Trung Tâm";
        public string DefaultLanguage { get; set; } = "vi-VN";
        public string DefaultSkin { get; set; } = "HomeLayout";
        public string DefaultContainer { get; set; } = "DefaultBox";
        public string HomeDirectory { get; set; } = "/Portals/0/";
        public string LogoFile { get; set; }
        public string FaviconFile { get; set; }
        public string FooterText { get; set; }
        public bool IsActive { get; set; } = true;
        public string PrimaryHttpAlias { get; set; } = "portal.tdt.vn";
        public string MatchedAlias { get; set; } = "portal.tdt.vn";

        public PortalSettings Clone(string matchedAlias = null)
        {
            return new PortalSettings
            {
                PortalId = this.PortalId,
                PortalCode = this.PortalCode,
                PortalName = this.PortalName,
                DefaultLanguage = this.DefaultLanguage,
                DefaultSkin = this.DefaultSkin,
                DefaultContainer = this.DefaultContainer,
                HomeDirectory = this.HomeDirectory,
                LogoFile = this.LogoFile,
                FaviconFile = this.FaviconFile,
                FooterText = this.FooterText,
                IsActive = this.IsActive,
                PrimaryHttpAlias = this.PrimaryHttpAlias,
                MatchedAlias = !string.IsNullOrWhiteSpace(matchedAlias) ? matchedAlias : this.MatchedAlias
            };
        }
    }
}
