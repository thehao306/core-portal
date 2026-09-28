using System.Web.Mvc;

namespace CenIT.CMS.WebApp.Controllers
{
    public class RenderController : Controller
    {
        // GET: Render
        public ActionResult Index()
        {
            return View();
        }
    }
}