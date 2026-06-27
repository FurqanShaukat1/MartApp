
using MMS.Models;
using MMS.ViewModels;
using System.Web.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MMS.Controllers
{
    public class AccountController : Controller
    {
        MartManagementSystemEntities db = new MartManagementSystemEntities();

        //================ LOGIN =================

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = db.Users.FirstOrDefault(x =>
                    x.Email == model.Email &&
                    x.Password == model.Password);

                if (user != null)
                {
                    Session["UserID"] = user.UserID;
                    Session["UserName"] = user.FullName;
                    Session["Role"] = user.Role;

                    if (user.Role == "Admin")
                    {
                        return RedirectToAction("Index", "Dashboard");
                    }

                    return RedirectToAction("Index", "Home");
                }

                ViewBag.Error = "Invalid Email or Password";
            }

            return View(model);
        }

        //================ SIGNUP =================

        public ActionResult Signup()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Signup(SignupViewModel model)
        {
            if (ModelState.IsValid)
            {
                bool exists = db.Users.Any(x => x.Email == model.Email);

                if (exists)
                {
                    ViewBag.Error = "Email already exists";
                    return View(model);
                }

                User user = new User();

                user.FullName = model.FullName;
                user.Email = model.Email;
                user.Password = model.Password;
                user.Phone = model.Phone;
                user.Address = model.Address;
                user.Role = "Customer";

                db.Users.Add(user);
                db.SaveChanges();

                Customer customer = new Customer();

                customer.UserID = user.UserID;
                customer.City = "";
                customer.PostalCode = "";

                db.Customers.Add(customer);
                db.SaveChanges();

                return RedirectToAction("Login");
            }

            return View(model);
        }

        //================ LOGOUT =================

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

    }
}