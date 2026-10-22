using CenIT.CMS.Controls.VerticalMenuControl.Areas.Controls.Model;
using CenIT.CMS.Module.BackEnd.Cores.Apps;
using CenIT.CMS.Module.BackEnd.Cores.Biz.ManagerMenuHeader;
using CenIT.CMS.Module.BackEnd.Cores.Caches.ManagerMenuHeader;
using System.Linq;
using System.Web.Mvc;

namespace CenIT.CMS.Controls.Controllers
{
    // [ATTT SEC-01] Gỡ [AllowAnonymous] cấp class, bảo vệ action Config
    public class VerticalMenuController : AppController
    {
        private readonly MenuHeaderCache _menuHeaderCache;
        private readonly MenuHeaderBiz _menuHeaderBiz;
        // GET: Controls/VerticalMenu
        public VerticalMenuController()
        {
            _menuHeaderCache = new MenuHeaderCache();
            _menuHeaderBiz = new MenuHeaderBiz();
        }
        public ActionResult Index()
        {
            string typeMenu = "VERTICAL";
            var dataListParent = new VerticalMenuModel
            {
                //lay danh sach Menu doc
                ListdataVerticalMenu = _menuHeaderBiz.GetMenuVertical(typeMenu)
            };
            //lay danh sach menu de lam menu con
            foreach (var data in dataListParent.ListdataVerticalMenu.ToList())
            {
                if (data.ParentID == 0 || data.ParentID == null)
                {
                    data.LstParentID = _menuHeaderBiz.GetAllMenu();
                    foreach (var dataItem in data.LstParentID.ToList())
                    {
                        if (dataItem.ParentID != data.Menu_ID)
                        {
                            data.LstParentID.Remove(dataItem);
                        }
                    }
                }
                else
                {
                    dataListParent.ListdataVerticalMenu.Remove(data);
                }
            }

            return PartialView("Index", dataListParent);
        }
    }
}