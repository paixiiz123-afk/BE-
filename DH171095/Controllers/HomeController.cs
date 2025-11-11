using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DH171095.Models;
using DH171095.Models.ViewModal;
using System.Net;
using System.Data.Entity;
using PagedList;

namespace DH171095.Controllers
{
    public class HomeController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        public ActionResult Index(string searchTerm, int? page)
        {
            var model = new HomeProductVM();
            var products = db.Products.AsQueryable();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                model.SearchTerm = searchTerm;
                products = products.Where(product =>
                                   product.ProductName.Contains(searchTerm) ||
                                   product.ProductDescription.Contains(searchTerm) ||
                                   product.Category.CategoryName.Contains(searchTerm)
                );
            }

            int pageNumber = page ?? 1;
            int pageSize = 6;

            model.FeaturedProducts = products
                .OrderByDescending(p => p.ProDetails.Select(pd => pd.OrderDetails.Count).DefaultIfEmpty(0).Sum())
                .Take(10)
                .ToList();
            model.NewProducts = products
                .OrderBy(p => p.ProDetails.Select(pd => pd.OrderDetails.Count).DefaultIfEmpty(0).Sum())
                .Take(20)
                .ToPagedList(pageNumber, pageSize);
            return View(model);
        }

        public ActionResult ProductDetails(int ?id, int? quantity, int? page)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product pro = db.Products.Find(id);
            if (pro == null)
            {
                return HttpNotFound();
            }
            var products = db.Products.Where(p => p.CategoryID == pro.CategoryID && p.ProductID != pro.ProductID).AsQueryable();

            ProductDetailsVM model = new ProductDetailsVM();

            int pageNumber = page ?? 1;
            int pageSize = model.PageSize;

            model.product = pro;
            model.RelatedProducts = products.OrderBy(p => p.ProductID).Take(8).ToPagedList(pageNumber, pageSize);
            model.TopProducts = products
                .OrderByDescending(p => p.ProDetails.Select(pd => pd.OrderDetails.Count).DefaultIfEmpty(0).Sum())
                .Take(8)
                .ToPagedList(pageNumber, pageSize);

            if (quantity.HasValue)
            {
                model.quantity = quantity.Value;
            }
            return View(model);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}