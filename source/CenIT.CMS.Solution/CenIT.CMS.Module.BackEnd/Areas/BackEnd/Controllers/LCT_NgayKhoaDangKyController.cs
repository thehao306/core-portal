using CenIT.CMS.Module.BackEnd.Areas.BackEnd.Models;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.DiSanVanHoa;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using CenIT.CMS.Module.BackEnd.Cores.Models.DiSanVanHoa;
using Newtonsoft.Json;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using TSFramework.App.Attributes;
using TSFramework.App.Models;
using TSFramework.App.Processors;
using TSFramework.Core.Enums;

namespace CenIT.CMS.Module.BackEnd.Areas.BackEnd.Controllers
{
    public class LCT_NgayKhoaDangKyController : AppController
    {
        private readonly LCT_NgayKhoaDangKyCache _CapDiTichCache = new LCT_NgayKhoaDangKyCache();
        private readonly string _NgayKhoaDangKyTitle = AppProcessor.Messagor.GetMessage("NgayKhoaDangKy_Title");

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
                Search = search,
                Order = order,
                OrderDir = orderDir,
                StartIndex = startRec,
                PageSize = pageSize
            };
            int total;
            var data = _CapDiTichCache.Get(out total, dataSearch);
            var config = new SysConfigCache().GetViaKey("CONFIG_DANHSACHDIADIEMTHAMQUAN")?.ConfigValue;
            List<DiaDiemThamQuanModel> listDiaDiem = new List<DiaDiemThamQuanModel>();
            if (!string.IsNullOrEmpty(config))
            {
                listDiaDiem = JsonConvert.DeserializeObject<List<DiaDiemThamQuanModel>>(config);
            }
            if (data != null)
            {
                foreach (var item in data)
                {
                    if (string.IsNullOrWhiteSpace(item.DiaDiemBiKhoaIDs))
                    {
                        item.TenCacDiaDiemBiKhoa = "ALL";
                    }
                    else
                    {
                        var blockedIds = item.DiaDiemBiKhoaIDs.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim());
                        var blockedNames = listDiaDiem.Where(x => blockedIds.Contains(x.ID.ToString())).Select(x => x.Ten).ToList();

                        item.TenCacDiaDiemBiKhoa = string.Join(", ", blockedNames);
                    }
                }
            }
            var result = Json(
                new { draw = Convert.ToInt32(draw), recordsTotal = total, recordsFiltered = total, data },
                JsonRequestBehavior.AllowGet);
            return result;
        }

        [AjaxOnly]
        [ActionType(Type = EnumActionType.Add)]
        [HttpGet]
        public ActionResult Add()
        {
            var model = new LCT_NgayKhoaDangKyModel();
            model.Date = DateTime.Now.Date;
            var config = new SysConfigCache().GetViaKey("CONFIG_DANHSACHDIADIEMTHAMQUAN")?.ConfigValue;
            List<DiaDiemThamQuanModel> listDiaDiem = new List<DiaDiemThamQuanModel>();

            if (!string.IsNullOrEmpty(config))
            {
                listDiaDiem = JsonConvert.DeserializeObject<List<DiaDiemThamQuanModel>>(config);
            }
            ViewBag.ListDiaDiem = new SelectList(listDiaDiem, "ID", "Ten");
            return PartialView("_Add", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Add)]
        [ValidateInput(false)]
        public ActionResult Add(LCT_NgayKhoaDangKyModel model)
        {
            ModelState.Remove("CapDiTichCha_ID");
            if (!ModelState.IsValid)
            {
                var config = new SysConfigCache().GetViaKey("CONFIG_DANHSACHDIADIEMTHAMQUAN")?.ConfigValue;
                List<DiaDiemThamQuanModel> listDiaDiem = new List<DiaDiemThamQuanModel>();
                if (!string.IsNullOrEmpty(config))
                {
                    listDiaDiem = JsonConvert.DeserializeObject<List<DiaDiemThamQuanModel>>(config);
                }
                ViewBag.ListDiaDiem = new SelectList(listDiaDiem, "ID", "Ten");
                return PartialView("_NgayKhoaDangKy", model);
            }
            
            string response;
            if (model.SelectedDiaDiem != null && model.SelectedDiaDiem.Any())
            {
                model.DiaDiemBiKhoaIDs = string.Join(",", model.SelectedDiaDiem);
            }
            else
            {
                model.DiaDiemBiKhoaIDs = string.Empty;
            }
            var result = _CapDiTichCache.Save(model, User.UserName);

            if (result == 0)
                response = CreateMessage($"{_NgayKhoaDangKyTitle}]",
                    EnumProcessType.Add,
                    EnumMsgIcon.Error);

            else if (result == -9)
                response = CreateMessage($"{_NgayKhoaDangKyTitle} có ngày là {model.Date.ToString("dd/MM/yyyy")}",
                    EnumProcessType.DataExisted,
                    EnumMsgIcon.Error);
            else
                response = CreateMessage($"{_NgayKhoaDangKyTitle}",
                    EnumProcessType.Add,
                    EnumMsgIcon.Success);
            return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Edit(int id)
        {
            var model = _CapDiTichCache.GetById(id);
            if (model == null)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_NgayKhoaDangKyTitle}",
                        EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            }
            if (!string.IsNullOrEmpty(model.DiaDiemBiKhoaIDs))
            {
                model.SelectedDiaDiem = model.DiaDiemBiKhoaIDs
                                             .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                             .Select(x => Convert.ToInt32(x.Trim()))
                                             .ToList();
            }
            var config = new SysConfigCache().GetViaKey("CONFIG_DANHSACHDIADIEMTHAMQUAN")?.ConfigValue;
            List<DiaDiemThamQuanModel> listDiaDiem = new List<DiaDiemThamQuanModel>();
            if (!string.IsNullOrEmpty(config))
            {
                listDiaDiem = JsonConvert.DeserializeObject<List<DiaDiemThamQuanModel>>(config);
            }
            ViewBag.ListDiaDiem = new SelectList(listDiaDiem, "ID", "Ten");
            return PartialView("_Edit", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        [ValidateInput(false)]
        public ActionResult Edit(LCT_NgayKhoaDangKyModel model)
        {
            if (!ModelState.IsValid)
            {
                var config = new SysConfigCache().GetViaKey("CONFIG_DANHSACHDIADIEMTHAMQUAN")?.ConfigValue;
                List<DiaDiemThamQuanModel> listDiaDiem = new List<DiaDiemThamQuanModel>();
                if (!string.IsNullOrEmpty(config))
                {
                    listDiaDiem = JsonConvert.DeserializeObject<List<DiaDiemThamQuanModel>>(config);
                }
                ViewBag.ListDiaDiem = new SelectList(listDiaDiem, "ID", "Ten");
                return PartialView("_NgayKhoaDangKy", model);
            }
            string response;
            if (model.SelectedDiaDiem != null && model.SelectedDiaDiem.Any())
            {
                model.DiaDiemBiKhoaIDs = string.Join(",", model.SelectedDiaDiem);
            }
            else
            {
                model.DiaDiemBiKhoaIDs = string.Empty;
            }
            var result = _CapDiTichCache.Save(model, User.UserName);

            if (result == 0)
                response = CreateMessage($"{_NgayKhoaDangKyTitle}",
                    EnumProcessType.Edit,
                    EnumMsgIcon.Error);

            else if (result == -9)
                response = CreateMessage($"{_NgayKhoaDangKyTitle} có ngày là {model.Date.ToString("dd/MM/yyyy")}",
                    EnumProcessType.DataExisted,
                    EnumMsgIcon.Error);
            else
                response = CreateMessage($"{_NgayKhoaDangKyTitle}",
                    EnumProcessType.Edit,
                    EnumMsgIcon.Success);
            return Json(new { status = true, message = response }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(int id)
        {
            var model = _CapDiTichCache.GetById(id);
            if (model == null)
                return Json(new
                {
                    status = true,
                    message = CreateMessage($"{_NgayKhoaDangKyTitle}", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            ViewBag.ConfirmMessage = string.Format(AppProcessor.Messagor.GetMessage("Message_Confirm_Delete"),
                $"{_NgayKhoaDangKyTitle}");

            return PartialView("_Delete", model);
        }

        [AjaxOnly]
        [HttpPost]
        [ActionType(Type = EnumActionType.Delete)]
        public ActionResult Delete(LCT_NgayKhoaDangKyModel model)
        {
            var deleted = _CapDiTichCache.Delete(model, User.UserName);

            if (deleted == -8)
            {
                return Json(new { status = true, message = CreateMessage($"Không thể xóa. {_NgayKhoaDangKyTitle} đã được sử dụng",
                    EnumProcessType.NonFormat, EnumMsgIcon.Error)
                });
            }
            var response = CreateMessage($"{_NgayKhoaDangKyTitle}",
                EnumProcessType.Delete, deleted > 0 ? EnumMsgIcon.Success : EnumMsgIcon.Error);
            return Json(new { status = true, message = response });
        }

    }
}