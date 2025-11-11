using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DH171095.Models;
using DH171095.Models.ViewModal;

namespace DH171095.Controllers
{
    public class CartController : Controller
    {
        // GET: Cart
        private MyStoreEntities db = new MyStoreEntities();
        private CartService GetCartService()
        {
            return new CartService(Session);
        }
        public ActionResult Index(/*int ?page*/)
        {
            var cart = GetCartService().GetCart();
            return View(cart);
        }
        public ActionResult AddToCart(int id, int quantity = 1)
        {
            var product = db.Products.Find(id);
            if(product != null)
            {
                var cartService = GetCartService();
                cartService.GetCart().AddItem(product.ProductID, product.ProductImage, 
                    product.ProductName, product.ProductPrice, quantity, product.Category.CategoryName);
            }
            return RedirectToAction("Index");
        }
        public ActionResult RemoveFromCart(int id)
        {
            var cartService = GetCartService();
            cartService.GetCart().RemoveItem(id);
            return RedirectToAction("Index");
        }

        public ActionResult ClearCart(int id)
        {
            GetCartService().CleanCart();
            return RedirectToAction("Index");
        }
        [HttpPost]
        public ActionResult UpdateQuantity(int id, int quantity)
        {
            var cartService = GetCartService();
            cartService.GetCart().UpdateQuantity(id, quantity);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Checkout()
        {
            var cart = GetCartService().GetCart();
            if (cart == null || !cart.Items.Any())
            {
                return RedirectToAction("Index");
            }
            return View(new CheckoutVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(CheckoutVM model)
        {
            var cart = GetCartService().GetCart();
            if (cart == null || !cart.Items.Any())
            {
                ModelState.AddModelError("", "Giỏ hàng trống.");
            }
            var username = Session["Username"] as string;
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Account");
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var customer = db.Customers.FirstOrDefault(c => c.Username == username);
            if (customer == null)
            {
                ModelState.AddModelError("", "Không tìm thấy thông tin khách hàng.");
                return View(model);
            }

            var order = new Order
            {
                CustomerID = customer.CustomerID,
                OrderDate = DateTime.Now,
                TotalAmount = cart.TotalValue(),
                PaymentStatus = "Pending",
                AddressDelivery = model.AddressDelivery
            };
            db.Orders.Add(order);
            db.SaveChanges();

            foreach (var item in cart.Items)
            {
                var proDetail = db.ProDetails.FirstOrDefault(pd => pd.ProductProductID == item.ProductID);
                if (proDetail == null)
                {
                    // Nếu không có ProDetail phù hợp, coi như lỗi dữ liệu
                    ModelState.AddModelError("", "Thiếu thông tin chi tiết sản phẩm cho đơn hàng.");
                    return View(model);
                }
                var od = new OrderDetail
                {
                    OrderID = order.OrderID,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    ProDetailProDetID = proDetail.ProDetID
                };
                db.OrderDetails.Add(od);
            }
            db.SaveChanges();

            GetCartService().CleanCart();
            return RedirectToAction("ThankYou", new { id = order.OrderID });
        }

        public ActionResult ThankYou(int id)
        {
            ViewBag.OrderId = id;
            return View();
        }
    }
}


