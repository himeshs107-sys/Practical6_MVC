using System.Web.Mvc;

namespace Practical6_MVC.Controllers
{
    public class HomeController : Controller
    {
        // GET: / -> redirect to the Product catalog
        public ActionResult Index()
        {
            return RedirectToAction("Index", "Product");
        }
    }
}
