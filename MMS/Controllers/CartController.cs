
using MMS.Models;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;

namespace MMS.Controllers
{
    public class CartController : Controller
    {
        MartManagementSystemEntities db = new MartManagementSystemEntities();

        // ==========================
        // VIEW CART
        // ==========================
        public ActionResult Index()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            int userId = (int)Session["UserID"];

            var customer = db.Customers.FirstOrDefault(c => c.UserID == userId);

            if (customer == null)
                return Content("Customer not found.");

            var cart = db.Carts
                         .Include("Product")
                         .Where(c => c.CustomerID == customer.CustomerID)
                         .ToList();

            return View(cart);
        }

        // ==========================
        // ADD TO CART
        // ==========================
        public ActionResult AddToCart(int id)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            int userId = (int)Session["UserID"];

            var customer = db.Customers.FirstOrDefault(c => c.UserID == userId);

            if (customer == null)
                return Content("Customer not found.");

            var cartItem = db.Carts.FirstOrDefault(c =>
                c.CustomerID == customer.CustomerID &&
                c.ProductID == id);

            if (cartItem == null)
            {
                db.Carts.Add(new Cart
                {
                    CustomerID = customer.CustomerID,
                    ProductID = id,
                    Quantity = 1
                });
            }
            else
            {
                cartItem.Quantity++;
            }

            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // ==========================
        // REMOVE ITEM
        // ==========================
        public ActionResult Remove(int id)
        {
            var item = db.Carts.Find(id);

            if (item != null)
            {
                db.Carts.Remove(item);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // ==========================
        // SHOW CHECKOUT PAGE
        // ==========================
        public ActionResult Checkout()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            int userId = (int)Session["UserID"];

            var customer = db.Customers.FirstOrDefault(c => c.UserID == userId);

            if (customer == null)
                return Content("Customer not found.");

            var cartItems = db.Carts
                              .Include("Product")
                              .Where(c => c.CustomerID == customer.CustomerID)
                              .ToList();

            if (cartItems.Count == 0)
                return RedirectToAction("Index");

            return View(cartItems);
        }

        // ==========================
        // PLACE ORDER
        // ==========================
        [HttpPost]
        public ActionResult PlaceOrder(string CustomerName,
                                       string Phone,
                                       string Address,
                                       string PaymentMethod)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            int userId = (int)Session["UserID"];

            var customer = db.Customers.FirstOrDefault(c => c.UserID == userId);

            if (customer == null)
                return Content("Customer not found.");

            var cartItems = db.Carts
                              .Include("Product")
                              .Where(c => c.CustomerID == customer.CustomerID)
                              .ToList();

            if (!cartItems.Any())
                return RedirectToAction("Index");

            Order order = new Order
            {
                CustomerID = customer.CustomerID,
                OrderDate = DateTime.Now,
                Status = "Pending",
                TotalAmount = 0
            };

            db.Orders.Add(order);
            db.SaveChanges();

            decimal total = 0m;

            foreach (var item in cartItems)
            {
                var product = db.Products.Find(item.ProductID);

                if (product == null)
                    continue;

                decimal price = product.Price ?? 0m;

                int qty = item.Quantity ?? 0;

                decimal subtotal = price * qty;

                total += subtotal;

                db.OrderDetails.Add(new OrderDetail
                {
                    OrderID = order.OrderID,
                    ProductID = product.ProductID,
                    Quantity = item.Quantity,
                    UnitPrice = price
                });

                product.Quantity = product.Quantity - qty;
            }

            order.TotalAmount = total;

            db.Carts.RemoveRange(cartItems);

            db.SaveChanges();

            return RedirectToAction("Success");
        }

        // ==========================
        // SUCCESS PAGE
        // ==========================
        public ActionResult Success()
        {
            return View();
        }
    }
}

