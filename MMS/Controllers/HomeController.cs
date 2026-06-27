using MMS.Models;
using System.Linq;
using System.Web.Mvc;

namespace MMS.Controllers
{
    public class HomeController : Controller
    {
        MartManagementSystemEntities db = new MartManagementSystemEntities();

        public ActionResult Index()
        {
            var products = db.Products.ToList();

            return View(products);
        }
    }
}