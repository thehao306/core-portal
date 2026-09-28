using System.Web.Mvc;

namespace CenIT.CMS.Controls.Controllers
{
    public class ControlsAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "Controls";
            }
        }

        //public override void RegisterArea(AreaRegistrationContext context)
        //{
        //    context.MapRoute(
        //        "Controls_TinTongHopV2_default",
        //        "Controls/{controller}/{action}/{id}",
        //        new { action = "Index", id = UrlParameter.Optional },
        //        new[] { "CenIT.CMS.Controls.Controllers" }
        //    );
        //}
        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                name: "Controls_TinTongHopV2_WithCulture",
                url: "{culture}/Controls/{controller}/{action}/{id}",
                defaults: new
                {
                    action = "Index",
                    id = UrlParameter.Optional
                },
                constraints: new
                {
                    culture = "vi-vn|en-us"
                },
                namespaces: new[] { "CenIT.CMS.Controls.Controllers" }
            );
        }
    }
}