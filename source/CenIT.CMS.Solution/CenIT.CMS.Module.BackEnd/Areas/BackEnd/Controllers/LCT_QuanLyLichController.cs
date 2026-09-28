using System;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches;
using CenIT.CMS.Module.BackEnd.Cores.Models;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;
using TSFramework.Core.Utils;
using System.Configuration;
using System.Web.Hosting;
using System.IO;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class LCT_QuanLyLichController : AppController
    {
        private readonly LCT_LichCache _lichCache = new LCT_LichCache();
        private readonly LCT_LanhDaoCache _lanhDaoCache = new LCT_LanhDaoCache();
        private readonly string _dataTitle = AppProcessor.Messagor.GetMessage("LCT_Lich") + " " + AppProcessor.Messagor.GetMessage("LCT_Lich_Tuan");
        private readonly string _extensionLich = (ConfigurationManager.AppSettings["ExtensionLich"] ?? ".pdf,.doc,.docx");

        public LCT_QuanLyLichController()
        {

        }

        [ActionType(Type = EnumActionType.View)]
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.View)]
        public ActionResult Get()
        {
            var search = Request.Form.GetValues("search[value]")?[0];
            var draw = Request.Form.GetValues("draw")?[0];
            var order = Request.Form.GetValues("order[0][column]")?[0];
            var orderDir = Request.Form.GetValues("order[0][dir]")?[0];
            var startRec = Convert.ToInt32(Request.Form.GetValues("start")?[0]);
            var pageSize = Convert.ToInt32(Request.Form.GetValues("length")?[0]);

            var dataSearch = new BaseSearchModel
            {
                Search = string.IsNullOrWhiteSpace(search) ? null : search,
                Order = order,
                OrderDir = orderDir,
                StartIndex = startRec,
                PageSize = pageSize
            };
            int total = 0;
            var data = _lichCache.GetSearch(out total, dataSearch);

            var result = Json(new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data }, JsonRequestBehavior.AllowGet);
            return result;
        }

        /// <summary>
        /// Thêm mới
        /// </summary>
        /// 
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add()
        {
            var model = new LCT_Lich(); // mặc định tuần hiện tại
            model.ListLanhDao = _lanhDaoCache.GetList(true);
            model.LanhDaoId = (model.ListLanhDao != null ? model.ListLanhDao.FirstOrDefault().LanhDaoId : 0);
            //model.ListNam = EWeekISO.CreateListTopYears(DateTime.Today.Year + 1); // tăng thêm một năm để dùng cho trường hợp muốn tạo lịch trước
            //model.ListTuan = (model.Nam == 0 ? EWeekISO.GenerateWeeks(DateTime.Today.Year) : EWeekISO.GenerateWeeks(model.Nam));
            return PartialView("_Add", model);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        public ActionResult Add(LCT_Lich model)
        {
            // kiểm tra kiểu tập tin
            if (model.LichFileBase != null)
            {
                model.KieuFile = Path.GetExtension(model.LichFileBase.FileName).ToLower();
                model.TenFile = Path.GetFileName(model.LichFileBase.FileName);
                model.PathFile = this.CreateLichDirectory() + model.TenFile;
                model.ViewerSrc = this.CreateViewerSrc(model.PathFile);
                if (model.PathFile != null && model.PathFile.Length > 0)
                {
                    ModelState.Remove("PathFile");
                }
                if (_extensionLich.ToLower().Contains(Path.GetExtension(model.LichFileBase.FileName).ToLower()) == false)
                {
                    ModelState.AddModelError("PathFile", "[Kiểu tập tin] không hợp lệ");
                }
            }
            // xử lý lỗi trước khi lưu
            if (!ModelState.IsValid)
            {
                model.ListLanhDao = _lanhDaoCache.GetList(true);
                //model.ListNam = EWeekISO.CreateListTopYears(DateTime.Today.Year + 1); // thêm năm sau để dùng cho trường hợp muốn tạo lịch trước
                //model.ListTuan = (model.Nam == 0 ? EWeekISO.GenerateWeeks(DateTime.Today.Year) : EWeekISO.GenerateWeeks(model.Nam));
                // lấy ngày tuần để hiển thị
                model.WeekCurrent = EWeekISO.GetWeek(model.Nam, model.Tuan);
                return PartialView("_Info", model);
            }
            var ret = 0;
            var response = "";
            // lưu tập tin
            if (model.LichFileBase != null)
            {
                try
                {
                    model.LichFileBase.SaveAs(HostingEnvironment.MapPath(model.PathFile));
                }
                catch (IOException ex)
                {
                    ret = -9;
                    response = CreateMessage($"Lỗi khi lưu tập tin ! \n" + ex.Message, EnumProcessType.NonFormat, EnumMsgIcon.Error);
                }
            }
            model.UpdatedBy = this.User.UserName;
            // lưu dữ liệu
            ret = _lichCache.Save(model);
            // phân loại lỗi nếu có
            switch (ret)
            {
                case 0:
                    response = CreateMessage($"Phát sinh lỗi khi lưu dữ liệu !", EnumProcessType.NonFormat, EnumMsgIcon.Error);
                    break;
                case -1:
                    response = CreateMessage($"Dữ liệu [Tuần] bị trùng", EnumProcessType.Add, EnumMsgIcon.Error);
                    break;
                default:
                    response = CreateMessage($"{_dataTitle} [{model.Tuan} - {model.Nam}]", EnumProcessType.Add,
                        (ret > 0) ? EnumMsgIcon.Success : EnumMsgIcon.Error);
                    break;
            }
            return Json(new { status = (ret > 0), message = response });
        }

        /// <summary>
        /// Chỉnh sửa 
        /// </summary>
        /// 
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id = 0)
        {
            var model = _lichCache.GetById(id);
            if (model == null)
            {
                return Json(new { status = false, message = CreateMessage($"{_dataTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error) });
            }
            // lấy ngày tuần để hiển thị
            model.WeekCurrent = EWeekISO.GetWeek(model.Nam, model.Tuan);
            model.ListLanhDao = _lanhDaoCache.GetList(true);
            //model.ListNam = EWeekISO.CreateListTopYears(DateTime.Today.Year + 1); // thêm năm sau để dùng cho trường hợp muốn tạo lịch trước
            //model.ListTuan = (model.Nam == 0 ? EWeekISO.GenerateWeeks(DateTime.Today.Year) : EWeekISO.GenerateWeeks(model.Nam));
            // link xem file
            model.ViewerSrc = this.CreateViewerSrc(model.PathFile);
            return PartialView("_Edit", model);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(LCT_Lich model)
        {
            // kiểm tra kiểu file
            if (model.LichFileBase != null)
            {
                model.KieuFile = Path.GetExtension(model.LichFileBase.FileName).ToLower();
                model.TenFile = Path.GetFileName(model.LichFileBase.FileName);
                model.PathFile = this.CreateLichDirectory() + model.TenFile;
                model.ViewerSrc = this.CreateViewerSrc(model.PathFile);
                if (model.PathFile != null && model.PathFile.Length > 0)
                {
                    ModelState.Remove("PathFile");
                }
                if (_extensionLich.ToLower().Contains(Path.GetExtension(model.LichFileBase.FileName).ToLower()) == false)
                {
                    ModelState.AddModelError("PathFile", "[Kiểu tập tin] không hợp lệ");
                }
            }
            // xử lý lỗi trước khi lưu
            if (!ModelState.IsValid)
            {
                model.ListLanhDao = _lanhDaoCache.GetList(true);
                // lấy ngày tuần để hiển thị
                model.WeekCurrent = EWeekISO.GetWeek(model.Nam, model.Tuan);
                return PartialView("_Info", model);
            }
            var ret = 0;
            var response = "";
            // lưu tập tin
            if (model.LichFileBase != null)
            {
                try
                {
                    model.LichFileBase.SaveAs(HostingEnvironment.MapPath(model.PathFile));
                }
                catch (IOException ex)
                {
                    ret = -9;
                    response = CreateMessage($"Lỗi khi lưu tập tin ! \n" + ex.Message, EnumProcessType.NonFormat, EnumMsgIcon.Error);
                }
            }
            model.UpdatedBy = this.User.UserName;
            // lưu dữ liệu
            ret = _lichCache.Save(model);
            // phân loại lỗi nếu có
            switch (ret)
            {
                case 0:
                    response = CreateMessage($"Phát sinh lỗi khi lưu dữ liệu !", EnumProcessType.NonFormat, EnumMsgIcon.Error);
                    break;
                case -1:
                    response = CreateMessage($"Dữ liệu [Tuần] bị trùng", EnumProcessType.Edit, EnumMsgIcon.Error);
                    break;
                case -2:
                    response = CreateMessage($"Không tìm thấy dữ liệu tuần này !", EnumProcessType.Edit, EnumMsgIcon.Error);
                    break;
                default:
                    response = CreateMessage($"{_dataTitle} [{model.Tuan} - {model.Nam}]", EnumProcessType.Edit,
                        (ret > 0) ? EnumMsgIcon.Success : EnumMsgIcon.Error);
                    break;
            }
            return Json(new { status = (ret > 0), message = response });
        }

        /// <summary>
        /// Xóa bỏ
        /// </summary>
        /// 
        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id = 0)
        {
            var model = _lichCache.GetById(id);
            if (model == null)
            {
                return Json(new
                {
                    status = false,
                    message = CreateMessage($"{_dataTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            }
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"<b>{_dataTitle} [{model.Tuan} - {model.Nam}]</b>");
            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(LCT_Lich model)
        {
            var ret = _lichCache.Delete(model);
            var response = CreateMessage($"{_dataTitle} [{model.Tuan} - {model.Nam}]", EnumProcessType.Delete,
                (ret > 0) ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            // thông báo lỗi chi tiết nếu có
            if (ret == -1)
            {
                response = CreateMessage($"{_dataTitle} [{model.Tuan} - {model.Nam}] ", EnumProcessType.DataNotExist, EnumMsgIcon.Error);
            }
            return Json(new { status = (ret > 0), message = response });
        }

        /// <summary>
        /// xử lý thay đổi thời gian
        /// step: -2 là giảm năm; 
        /// step: -1 là giảm tuần; 
        /// step: 0 là thay đổi thời gian
        /// step: +1 là tăng tuần; 
        /// step: +2 là tăng năm; 
        /// </summary>
        [AjaxOnly]
        [HttpPost]
        // [ATTT] Đổi tuần/năm để xem lịch -> cùng quyền View như màn Lịch.
        [ActionType(Type = EnumActionType.View)]
        public ActionResult ChangeTime(int nam, int tuan, int step)
        {
            var tuanmoi = new WeekISO();
            switch (step)
            {
                case -2:
                    tuanmoi = EWeekISO.GetWeek(nam - 1, tuan); // giảm một năm
                    break;
                case -1:
                    tuanmoi = EWeekISO.PrevWeek(nam, tuan); // giảm một tuần
                    break;
                case 0:
                    tuanmoi = EWeekISO.GetWeek(nam, tuan); // thay đổi thời gian
                    break;
                case 1:
                    tuanmoi = EWeekISO.NextWeek(nam, tuan); // tăng một tuần 
                    break;
                case 2:
                    tuanmoi = EWeekISO.GetWeek(nam + 1, tuan); // tăng một năm
                    break;
            }

            // tìm lịch tuần mới
            var model = _lichCache.GetByTuan(tuanmoi.WeekNumber, tuanmoi.WeekYear, null);
            if (model != null)
            {
                // lấy theo lịch tuần mới
                model.ViewerSrc = this.CreateViewerSrc(model.PathFile);
            }
            else
            {
                // tạo lịch tuần tạm để hiển thị
                model = new LCT_Lich(tuanmoi);
                model.ViewerSrc = "";
            }
            model.ListLanhDao = _lanhDaoCache.GetList(true);
            // lấy ngày tuần mới để hiển thị
            model.WeekCurrent = tuanmoi;
            return PartialView("_Info", model);
        }

        /// <summary>
        /// tạo thư mục chứa tập tin lịch
        /// </summary>
        [NonAction]
        private string CreateLichDirectory()
        {
            string path = (ConfigurationManager.AppSettings["LichFolderPath"] ?? "/Contents/Lich/");
            var absPath = HostingEnvironment.MapPath(path);
            // nếu chưa có thư mục thì tạo mới
            if (!Directory.Exists(absPath)) Directory.CreateDirectory(absPath);
            return path;
        }

        /// <summary>
        /// tạo đường dẫn tuyệt đối cho viewer
        /// </summary>
        [NonAction]
        private string CreateViewerSrc(string path)
        {
            string _viewerSrc = (ConfigurationManager.AppSettings["ViewerSrc"] ?? "https://docs.google.com/viewer?url={0}&amp;embedded=true");
            string srcPath = string.Format(_viewerSrc, Request.Url.Scheme + "://" + Request.Url.Host + path);
            return srcPath;
        }

    }
}