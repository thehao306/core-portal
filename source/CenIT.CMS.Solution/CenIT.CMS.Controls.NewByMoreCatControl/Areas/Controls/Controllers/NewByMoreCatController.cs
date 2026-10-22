using System;
using System.Linq;
using System.Web.Mvc;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Caches.Sys;
using TSFramework.App.Attributes;
using TSFramework.Core.Enums;
using Newtonsoft.Json;
using CenIT.CMS.Module.BackEnd.Cores.Biz.QuanTriTinBai;
using CenIT.CMS.Controls.NewByMoreCatControl.Areas.Controls.Models;
using System.Collections.Generic;
using CenIT.CMS.Module.BackEnd.Cores.Caches.QuanTriTinBai;
using System.Configuration;
using CenIT.CMS.Module.BackEnd.Cores.Models.QuanTriTinBai;
using TSFramework.Core.Utils;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class NewByMoreCatController : AppController
    {
        private readonly SysControlConfigCache _configCache;
        private readonly QTTBNewsBiz _newBiz;
        private readonly QTTBChuyenMucBiz _catBiz;
        private readonly QTTBChuyenMucCache _catCache;
        private readonly QTTBNewsCache _newCache;
        private readonly string _defImg = ConfigurationManager.AppSettings["DefImageWhenImageLoadError"]; // /Contents/Base/imgs/codang.png	

        public NewByMoreCatController()
        {
            _configCache = new SysControlConfigCache();
            _newBiz = new QTTBNewsBiz();
            _catBiz = new QTTBChuyenMucBiz();
            _newCache = new QTTBNewsCache();
            _catCache = new QTTBChuyenMucCache();
        }

        /// <summary>
        /// Thay đổi đường dẫn ảnh nếu trên sever ko có ảnh đó
        /// </summary>
        /// <param name="ls"></param>
        /// <returns></returns>
        List<QTTBTinBaiMoiByCatModel> SetDefImgWhenLoadFail(List<QTTBTinBaiMoiByCatModel> ls)
        {
            if(ls != null)
            {
                foreach(var tb in ls)
                {
                    tb.ImageUrl = SetDefaultImge.SetImage(
                        tb.ImageUrl,
                        _defImg);
                }
            }
            return ls;
        }

        // GET: Controls/NewByMoreCat
        [OutputCache(Duration = 60)]
        public ActionResult Index(Guid? controlId = null)
        {
            controlId = controlId ?? Guid.NewGuid();
            var currentConfigNew = (NewByMoreCatConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<NewByMoreCatConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new NewByMoreCatConfigModel
                    {
                        ControlId = controlId
                    };
                }
            }
            var arrCate = new List<ObjectNewsModel>();
            // kiểm tra các chuyên mục được chọn
            if (currentConfigNew.CatID_1 != null)
            {
                //currentConfigNew.SelectedNew_1 = _newBiz.GetNewByCat(currentConfigNew.CatID_1, 4);
                //currentConfigNew.SelectedNew_1 = _newCache.GetNewsByCacheNews(currentConfigNew.CatID_1, 4);
                var dsCatID1 = _newCache.GetNewsByCacheNews(currentConfigNew.CatID_1, 4);
                currentConfigNew.SelectedNew_1 = SetDefImgWhenLoadFail(dsCatID1);
                var objCat = new ObjectNewsModel();
                objCat.CatID = currentConfigNew.CatID_1;
                objCat.News = currentConfigNew.SelectedNew_1;
                objCat.ListNewByMoreCat = currentConfigNew.SelectedNew_1.Select(b => new SelectListItem
                {
                    Text = b.CatName,
                    Value = b.CatID
                }).ToList();
                if (objCat.ListNewByMoreCat.Count > 0)
                {
                    objCat.CatName = _catCache.GetById(objCat.CatID).CatName;   // objCat.ListNewByMoreCat.Where(p => p.Value == objCat.CatID).First().Text;
                    arrCate.Add(objCat);
                }
            }
            if (currentConfigNew.CatID_2 != null)
            {
                //currentConfigNew.SelectedNew_2 = _newCache.GetNewsByCacheNews(currentConfigNew.CatID_2, 4);
                var dsCatID2 = _newCache.GetNewsByCacheNews(currentConfigNew.CatID_2, 4);
                currentConfigNew.SelectedNew_2 = SetDefImgWhenLoadFail(dsCatID2);
                var objCat = new ObjectNewsModel();
                objCat.CatID = currentConfigNew.CatID_2;
                objCat.News = currentConfigNew.SelectedNew_2;
                objCat.ListNewByMoreCat = currentConfigNew.SelectedNew_2.Select(b => new SelectListItem
                {
                    Text = b.CatName,
                    Value = b.CatID
                }).ToList();
                if (objCat.ListNewByMoreCat.Count > 0)
                {
                    objCat.CatName = _catCache.GetById(objCat.CatID).CatName; //objCat.ListNewByMoreCat.Where(p => p.Value == objCat.CatID).First().Text;
                    arrCate.Add(objCat);
                }
            }
            if (currentConfigNew.CatID_3 != null)
            {
                //currentConfigNew.SelectedNew_3 = _newCache.GetNewsByCacheNews(currentConfigNew.CatID_3, 4);
                var dsCatID3 = _newCache.GetNewsByCacheNews(currentConfigNew.CatID_3, 4);
                currentConfigNew.SelectedNew_3 = SetDefImgWhenLoadFail(dsCatID3);
                var objCat = new ObjectNewsModel();
                objCat.CatID = currentConfigNew.CatID_3;
                objCat.News = currentConfigNew.SelectedNew_3;
                objCat.ListNewByMoreCat = currentConfigNew.SelectedNew_3.Select(b => new SelectListItem
                {
                    Text = b.CatName,
                    Value = b.CatID
                }).ToList();
                if (objCat.ListNewByMoreCat.Count > 0)
                {
                    objCat.CatName = _catCache.GetById(objCat.CatID).CatName; //objCat.ListNewByMoreCat.Where(p => p.Value == objCat.CatID).First().Text;
                    arrCate.Add(objCat);
                }
            }

            currentConfigNew.ObjectNewsModels = arrCate;

            return PartialView("Index", currentConfigNew);
        }

        [AjaxOnly]
        [HttpGet]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(Guid? panelId, Guid? controlId)
        {
            var currentConfigNew = (NewByMoreCatConfigModel)Session[$"Control-{controlId}-Config"];
            if (currentConfigNew == null)
            {
                var configModel = _configCache.GetByControl(controlId);
                if (configModel != null && !string.IsNullOrEmpty(configModel.ConfigControl))
                {
                    currentConfigNew = JsonConvert.DeserializeObject<NewByMoreCatConfigModel>(configModel.ConfigControl);
                }
                else
                {
                    currentConfigNew = new NewByMoreCatConfigModel
                    {
                        PanelId = panelId,
                        ControlId = controlId
                    };
                }
            }

            var cats = _catBiz.GetListCat();
            currentConfigNew.ListNewByMoreCat_1 = cats.Select(b => new SelectListItem
            {
                Text = b.CatName,
                Value = b.CatID
            }).ToList();
            currentConfigNew.ListNewByMoreCat_2 = cats.Select(b => new SelectListItem
            {
                Text = b.CatName,
                Value = b.CatID
            }).ToList();
            currentConfigNew.ListNewByMoreCat_3 = cats.Select(b => new SelectListItem
            {
                Text = b.CatName,
                Value = b.CatID
            }).ToList();

            return PartialView("_Config", currentConfigNew);
        }

        [AjaxOnly]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionType(Type = EnumActionType.Edit)]
        public ActionResult Config(NewByMoreCatConfigModel model)
        {
            if (model.ControlId == null || model.ControlId == Guid.Empty)
            {
                return Json(new
                {
                    status = true,
                    message = CreateMessage("Control", EnumProcessType.DataNotExist, EnumMsgIcon.Error)
                });
            }

            if (!ModelState.IsValid)
            {
                var cats = _catBiz.GetListCat();
                model.ListNewByMoreCat_1 = cats.Select(b => new SelectListItem
                {
                    Text = b.CatName,
                    Value = b.CatID
                }).ToList();
                model.ListNewByMoreCat_2 = cats.Select(b => new SelectListItem
                {
                    Text = b.CatName,
                    Value = b.CatID
                }).ToList();
                model.ListNewByMoreCat_3 = cats.Select(b => new SelectListItem
                {
                    Text = b.CatName,
                    Value = b.CatID
                }).ToList();

                return PartialView("_ConfigBody", model);
            }

            //Lấy danh sách chuyên mục
            var arrCate = new List<ObjectNewsModel>();
            if (!string.IsNullOrEmpty(model.CatID_1))
            {
                var news = _newCache.GetNewsByCacheNews(model.CatID_1, 4);
                var objCat = new ObjectNewsModel();
                objCat.CatID = model.CatID_1;
                objCat.News = news;
                objCat.ListNewByMoreCat = news.Select(b => new SelectListItem
                {
                    Text = b.CatName,
                    Value = b.CatID
                }).ToList();
                // Nếu chuyên mục rỗng thì bỏ qua
                if(objCat.ListNewByMoreCat.Count > 0)
                {
                    objCat.CatName = _catCache.GetById(objCat.CatID).CatName; //objCat.ListNewByMoreCat.Where(p => p.Value == objCat.CatID).First().Text;
                    arrCate.Add(objCat);
                }
            }
            
            if (!string.IsNullOrEmpty(model.CatID_2))
            {
                var news = _newCache.GetNewsByCacheNews(model.CatID_2, 4);
                var objCat = new ObjectNewsModel();
                objCat.CatID = model.CatID_2;
                objCat.News = news;
                objCat.ListNewByMoreCat = news.Select(b => new SelectListItem
                {
                    Text = b.CatName,
                    Value = b.CatID
                }).ToList();
                // Nếu chuyên mục rỗng thì bỏ qua
                if (objCat.ListNewByMoreCat.Count > 0)
                {
                    objCat.CatName = _catCache.GetById(objCat.CatID).CatName; //objCat.ListNewByMoreCat.Where(p => p.Value == objCat.CatID).First().Text;
                    arrCate.Add(objCat);
                }
            }

            if (!string.IsNullOrEmpty(model.CatID_3))
            {
                var news = _newCache.GetNewsByCacheNews(model.CatID_3, 4);
                var objCat = new ObjectNewsModel();
                objCat.CatID = model.CatID_3;
                objCat.News = news;
                objCat.ListNewByMoreCat = news.Select(b => new SelectListItem
                {
                    Text = b.CatName,
                    Value = b.CatID
                }).ToList();
                // Nếu chuyên mục rỗng thì bỏ qua
                if (objCat.ListNewByMoreCat.Count > 0)
                {
                    objCat.CatName = _catCache.GetById(objCat.CatID).CatName; //objCat.ListNewByMoreCat.Where(p => p.Value == objCat.CatID).First().Text;
                    arrCate.Add(objCat);
                }
            }

            model.ObjectNewsModels = arrCate;

            ////Tên chuyên mục
            //var groupTitle = model.ListNewByMoreCat_GetAll.GroupBy(c => new { c.Text }).Select(g => new { g.Key.Text }).ToList();

            //model.CatTitle_1 = groupTitle[0].Text;
            //// Nếu chỉ chọn 2 danh mục thì danh mục 3 sẽ mang giá trị rỗng
            //if (groupTitle.Count > 2)
            //{
            //    model.CatTitle_2 = groupTitle[1].Text;
            //    model.CatTitle_3 = groupTitle[2].Text;
            //}
            //else if (groupTitle.Count > 1)
            //{
            //    model.CatTitle_2 = groupTitle[1].Text;
            //    model.CatTitle_3 = null;
            //}
            //else
            //{
            //    model.CatTitle_2 = null;
            //    model.CatTitle_3 = null;
            //}

            Session[$"Control-{model.ControlId}-Config"] = model;
            Session[$"Control-{model.ControlId}-Config-FormData"] = JsonConvert.SerializeObject(model);
            return Json(new
            {
                status = true,
                message = CreateMessage("Control", EnumProcessType.Edit, EnumMsgIcon.Success),
                data = model
            });
        }
    }
}