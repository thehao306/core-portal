using CenIT.CMS.WebApp.Models.GovSpecialized;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using System;
using System.Web.Mvc;
using CenIT.CMS.WebApp.Models.Network;
using CenIT.CMS.WebApp.Services.Network;

namespace CenIT.CMS.WebApp.Areas.Controls.Controllers
{
    /// <summary>
    /// [E10-05 / UC 19.7] Phân hệ Tích hợp Ký số Điện tử USB Token / SmartCA trước khi Xuất bản.
    /// Hỗ trợ cả USB Token vật lý (Browser PKI) và Ký số từ xa SmartCA/Cloud PKI (kèm Mock Sandbox cho môi trường Dev).
    /// </summary>
    public class DigitalSignatureModuleController : BaseControlController<BaseGovControlConfig>
    {
        private readonly NetworkService _networkService = new NetworkService();

        [AllowAnonymous]
        public ActionResult Index(string targetType = "ARTICLE", int targetId = 1)
        {
            try
            {
                var sig = _networkService.VerifyDigitalSignature(targetType, targetId);
                return ControllerContext.IsChildAction ? (ActionResult)PartialView("~/Areas/Controls/Views/DigitalSignatureModule/Index.cshtml", sig) : View("~/Areas/Controls/Views/DigitalSignatureModule/Index.cshtml", sig);
            }
            catch (Exception ex)
            {
                return Content("DEBUG ERROR: " + ex.ToString());
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult Sign(SignActionRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.TargetTitle))
            {
                return Json(new SignActionResponse
                {
                    Success = false,
                    Message = "Thông tin tài liệu ký số không hợp lệ."
                });
            }

            try
            {
                var response = _networkService.SaveDigitalSignature(request);
                return Json(response);
            }
            catch (Exception ex)
            {
                return Json(new SignActionResponse
                {
                    Success = false,
                    Message = "Lỗi trong quá trình ký số: " + ex.Message
                });
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult Verify(string targetType, int targetId)
        {
            var sig = _networkService.VerifyDigitalSignature(targetType, targetId);
            if (sig == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Tài liệu này chưa được ký số điện tử."
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                success = true,
                signature = sig,
                message = "Chữ ký số hợp lệ! Toàn vẹn dữ liệu được đảm bảo bởi chứng thư số: " + sig.CertificateIssuer
            }, JsonRequestBehavior.AllowGet);
        }
    }
}
