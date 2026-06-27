using MMS.Models;
using System.Web.Mvc;
using System.Linq;

namespace MMS.Controllers
{
    public class DashboardController : Controller
    {
        MartManagementSystemEntities db = new MartManagementSystemEntities();

        public ActionResult Index()
        {
            ViewBag.Products = db.Products.Count();
            ViewBag.Categories = db.Categories.Count();
            ViewBag.Customers = db.Customers.Count();
            ViewBag.Orders = db.Orders.Count();
            ViewBag.Suppliers = db.Suppliers.Count();
            ViewBag.Payments = db.Payments.Count();

            return View();
        }
    }
}