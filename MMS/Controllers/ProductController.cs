using System;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using MMS.Models;

namespace MMS.Controllers
{
    public class ProductController : Controller
    {
        private MartManagementSystemEntities db = new MartManagementSystemEntities();

        //=============================
        // Product List
        //=============================

        public ActionResult Index()
        {
            var products = db.Products
                             .Include(p => p.Category)
                             .Include(p => p.Supplier);

            return View(products.ToList());
        }

        //=============================
        // Product Details
        //=============================

        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Product product = db.Products.Find(id);

            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        //=============================
        // Create Product
        //=============================

        public ActionResult Create()
        {
            ViewBag.CategoryID = new SelectList(db.Categories,
                                                "CategoryID",
                                                "CategoryName");

            ViewBag.SupplierID = new SelectList(db.Suppliers,
                                                "SupplierID",
                                                "SupplierName");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product product, HttpPostedFileBase ImageFile)
        {
            if (ModelState.IsValid)
            {

                if (ImageFile != null && ImageFile.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(ImageFile.FileName);

                    string folder = Server.MapPath("~/Images/Products/");

                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    string path = Path.Combine(folder, fileName);

                    ImageFile.SaveAs(path);

                    product.ImagePath = fileName;
                }

                db.Products.Add(product);

                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.CategoryID = new SelectList(db.Categories,
                                                "CategoryID",
                                                "CategoryName",
                                                product.CategoryID);

            ViewBag.SupplierID = new SelectList(db.Suppliers,
                                                "SupplierID",
                                                "SupplierName",
                                                product.SupplierID);

            return View(product);
        }

        //=============================
        // Edit Product
        //=============================

        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Product product = db.Products.Find(id);

            if (product == null)
                return HttpNotFound();

            ViewBag.CategoryID = new SelectList(db.Categories,
                                                "CategoryID",
                                                "CategoryName",
                                                product.CategoryID);

            ViewBag.SupplierID = new SelectList(db.Suppliers,
                                                "SupplierID",
                                                "SupplierName",
                                                product.SupplierID);

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product product, HttpPostedFileBase ImageFile)
        {
            if (ModelState.IsValid)
            {

                if (ImageFile != null && ImageFile.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(ImageFile.FileName);

                    string folder = Server.MapPath("~/Images/Products/");

                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    string path = Path.Combine(folder, fileName);

                    ImageFile.SaveAs(path);

                    product.ImagePath = fileName;
                }
                db.Entry(product).State = EntityState.Modified;

                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.CategoryID = new SelectList(db.Categories,
                                                "CategoryID",
                                                "CategoryName",
                                                product.CategoryID);

            ViewBag.SupplierID = new SelectList(db.Suppliers,
                                                "SupplierID",
                                                "SupplierName",
                                                product.SupplierID);

            return View(product);
        }

        //=============================
        // Delete Product
        //=============================

        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Product product = db.Products.Find(id);

            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Product product = db.Products.Find(id);

            if (product != null)
            {
                if (!string.IsNullOrEmpty(product.ImagePath))
                {
                    string imagePath = Server.MapPath("~/Images/Products/" + product.ImagePath);

                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                db.Products.Remove(product);

                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        //=============================
        // Dispose
        //=============================

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}