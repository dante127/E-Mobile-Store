using EMobileStore.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EMobileStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly Products products = new Products();
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            ViewBag.pro = products.fromup(2);
            ViewBag.last = products.LastProduct(6).Where(s => s.IdCat != 4).ToList();
            ViewBag.acc = db.Products.Where(s => s.IdCat == 4).Take(4);
            return View();
        }

        public ActionResult About()
        {
            return View();
        }

        public ActionResult Contact()
        {
            return View();
        }

        public ActionResult ProductList()
        {
            ViewBag.pall = products.FindAll();
            return View();
        }

        public ActionResult ProductSingle(int id)
        {
            var product = products.find(id);
            if (product == null)
            {
                return HttpNotFound();
            }

            ViewBag.productd = product;
            ViewBag.related = products.RelatedProduct(product, 3);
            return View();
        }

        private List<Item> GetCart()
        {
            return Session["cart"] as List<Item> ?? new List<Item>();
        }

        private int isfound(int id)
        {
            List<Item> cart = GetCart();
            for (int i = 0; i < cart.Count; i++)
            {
                if (cart[i].prodcut != null && cart[i].prodcut.ProductId == id)
                {
                    return i;
                }
            }
            return -1;
        }

        [Authorize]
        public ActionResult Cart(int id = 0)
        {
            var cart = GetCart();

            if (id > 0)
            {
                var product = products.find(id);
                if (product == null)
                {
                    return HttpNotFound();
                }

                int index = isfound(id);
                if (index == -1)
                {
                    cart.Add(new Item
                    {
                        prodcut = product,
                        quantitiy = 1
                    });
                }
                else
                {
                    cart[index].quantitiy++;
                }

                Session["cart"] = cart;
            }

            return View(BuildCartViewModel(cart));
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveFromCart(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(i => i.prodcut != null && i.prodcut.ProductId == id);
            if (item != null)
            {
                cart.Remove(item);
            }

            Session["cart"] = cart;
            return RedirectToAction("Cart");
        }

        private CartViewModel BuildCartViewModel(IEnumerable<Item> cart)
        {
            var model = new CartViewModel();
            foreach (var item in cart)
            {
                if (item.prodcut == null)
                {
                    continue;
                }

                model.Items.Add(new CartItemViewModel
                {
                    ProductId = item.prodcut.ProductId,
                    Name = item.prodcut.Name,
                    Photo = item.prodcut.Photo,
                    UnitPrice = item.prodcut.price ?? 0,
                    Quantity = item.quantitiy
                });
            }

            return model;
        }

        [Authorize]
        public ActionResult CheckForm()
        {
            var cart = BuildCartViewModel(GetCart());
            if (!cart.Items.Any())
            {
                return RedirectToAction("Cart");
            }

            ViewBag.Cart = cart;
            return View(new CheckoutViewModel());
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult PlaceOrder(CheckoutViewModel model)
        {
            var cart = BuildCartViewModel(GetCart());
            if (!cart.Items.Any())
            {
                ModelState.AddModelError("", "Your cart is empty.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Cart = cart;
                return View("CheckForm", model);
            }

            var username = User.Identity.Name;
            var total = 0.0;
            var count = 0;

            foreach (var item in cart.Items)
            {
                // Re-read the product so prices come from the database, not session.
                var product = db.Products.Find(item.ProductId);
                if (product == null)
                {
                    continue;
                }

                var lineTotal = (product.price ?? 0) * item.Quantity;
                db.Orders.Add(new Order
                {
                    Name = model.Name,
                    CreationDate = DateTime.UtcNow,
                    Payment = lineTotal,
                    username = username,
                    Product_fk = product.ProductId
                });

                total += lineTotal;
                count += item.Quantity;
            }

            if (count == 0)
            {
                ModelState.AddModelError("", "Your cart does not contain any available products.");
                ViewBag.Cart = cart;
                return View("CheckForm", model);
            }

            db.SaveChanges();
            Session.Remove("cart");

            TempData["OrderTotal"] = total;
            TempData["OrderCount"] = count;
            return RedirectToAction("OrderConfirmation");
        }

        [Authorize]
        public ActionResult OrderConfirmation()
        {
            ViewBag.Total = TempData["OrderTotal"];
            ViewBag.Count = TempData["OrderCount"];
            return View();
        }

        public ActionResult Apple()
        {
            ViewBag.pall = db.Products.Where(a => a.IdCat == 1).ToList();
            return View("ProductList");
        }

        public ActionResult Sam()
        {
            ViewBag.pall = db.Products.Where(a => a.IdCat == 2).ToList();
            return View("ProductList");
        }

        public ActionResult Lowprice()
        {
            ViewBag.pall = db.Products.Where(s => s.price <= 800).ToList();
            return View("ProductList");
        }

        public ActionResult Hightprice()
        {
            ViewBag.pall = db.Products.Where(s => s.price > 800).ToList();
            return View("ProductList");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult star(int id, int rate)
        {
            if (rate < 1 || rate > 5)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            var product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }

            var userId = User.Identity.GetUserId();
            var rating = db.ProductRatings.FirstOrDefault(r => r.ProductId == id && r.UserId == userId);
            if (rating == null)
            {
                db.ProductRatings.Add(new ProductRating
                {
                    ProductId = id,
                    UserId = userId,
                    Score = rate
                });
            }
            else
            {
                rating.Score = rate;
            }

            db.SaveChanges();

            product.score = (int)Math.Round(
                db.ProductRatings.Where(r => r.ProductId == id).Average(r => r.Score));
            db.SaveChanges();

            TempData["rate"] = "Thanks for rating";
            return RedirectToAction("ProductSingle", new { id });
        }

        public ActionResult Haw()
        {
            ViewBag.pall = db.Products.Where(a => a.IdCat == 3).ToList();
            return View("ProductList");
        }

        public ActionResult Acc()
        {
            ViewBag.pall = db.Products.Where(a => a.IdCat == 4).ToList();
            return View("ProductList");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                products.Dispose();
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}