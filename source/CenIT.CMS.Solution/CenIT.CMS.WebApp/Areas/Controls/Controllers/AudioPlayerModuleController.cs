using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.WebApp.Models.CitizenServices;
using CenIT.CMS.WebApp.Services.CitizenServices;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E7-05 / UC 34, 99] Module Quản trị & Trình phát Thư viện Audio / Podcast bản tin số địa phương.
    /// Hỗ trợ 3 ViewTemplate: _PodcastPlayer (HTML5 Player + Playlist), _AudioGrid (dạng lưới bài phát thanh), _AudioWidget (widget nhỏ góc trang).
    /// </summary>
    public class AudioPlayerModuleController : BaseControlController<AudioPlayerConfigModel>
    {
        private static readonly HashSet<string> AllowedTemplates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "_PodcastPlayer",
            "_AudioGrid",
            "_AudioWidget"
        };

        [OutputCache(Duration = 5, VaryByParam = "*")]
        [AllowAnonymous]
        public ActionResult Index(Guid? controlId = null, int? catId = null, string viewTemplate = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;

            int portalId = 1;
            int? targetCatId = catId ?? config.CategoryId;
            int topCount = config.TopCount > 0 ? config.TopCount : 10;

            var audios = CitizenService.GetAudios(portalId, targetCatId, topCount);
            ViewBag.Audios = audios;
            ViewBag.SelectedCatId = targetCatId;

            string viewName = "_PodcastPlayer";
            string requestedTemplate = !string.IsNullOrWhiteSpace(viewTemplate) ? viewTemplate : config.ViewTemplate;
            if (!string.IsNullOrWhiteSpace(requestedTemplate) && AllowedTemplates.Contains(requestedTemplate))
            {
                viewName = requestedTemplate;
            }

            return ControllerContext.IsChildAction ? (ActionResult)PartialView($"~/Areas/Controls/Views/AudioPlayerModule/{viewName}.cshtml", config) : View($"~/Areas/Controls/Views/AudioPlayerModule/{viewName}.cshtml", config);
        }

        [HttpGet]
        public ActionResult Config(Guid? controlId = null)
        {
            var config = LoadConfig(controlId);
            config.ControlId = controlId;
            return View(config);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Config(AudioPlayerConfigModel model)
        {
            if (model.ControlId.HasValue)
            {
                string err;
                SaveControlConfig(model.ControlId.Value, model, User != null ? User.Identity.Name : "System", out err);
            }
            return RedirectToAction("Index", new { controlId = model.ControlId });
        }
    }
}
