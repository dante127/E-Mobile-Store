using EMobileStore.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Data;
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
            ViewBag.last = products.LastProduct(6);
            ViewBag.featured = products.LastProduct(4);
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
            SetPriceBandViewData();
            return View();
        }

        [ChildActionOnly]
        public ActionResult CategoryNavigation()
        {
            return PartialView("_CategoryNavigation", db.Categories.OrderBy(category => category.Name).ToList());
        }

        public ActionResult Category(int id)
        {
            var category = db.Categories.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }

            ViewBag.Title = category.Name;
            ViewBag.pall = db.Products.Where(product => product.IdCat == id).ToList();
            SetPriceBandViewData();
            return View("ProductList");
        }

        private decimal LowPriceMaximum
        {
            get
            {
                decimal maximum;
                var value = ConfigurationManager.AppSettings["Catalog.LowPriceMaximum"];
                if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out maximum)
                    || maximum < 0m)
                {
                    throw new ConfigurationErrorsException(
                        "Catalog.LowPriceMaximum must be a non-negative decimal value.");
                }

                return maximum;
            }
        }

        private void SetPriceBandViewData()
        {
            ViewBag.LowPriceMaximum = LowPriceMaximum;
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
            var sessionItems = cart.Where(item => item.prodcut != null).ToList();
            var productIds = sessionItems
                .Select(item => item.prodcut.ProductId)
                .Distinct()
                .ToList();
            if (!productIds.Any())
            {
                return model;
            }

            // Session stores only the cart identity/quantity. Product names,
            // images, and prices are re-read so stale session objects cannot
            // determine what the customer sees or pays.
            var productsById = db.Products
                .Where(product => productIds.Contains(product.ProductId))
                .ToDictionary(product => product.ProductId);

            foreach (var item in sessionItems)
            {
                Product product;
                if (!productsById.TryGetValue(item.prodcut.ProductId, out product))
                {
                    continue;
                }

                model.Items.Add(new CartItemViewModel
                {
                    ProductId = product.ProductId,
                    Name = product.Name,
                    Photo = product.Photo,
                    UnitPrice = product.price ?? 0m,
                    Quantity = item.quantitiy,
                    AvailableQuantity = product.quatity ?? 0
                });
            }

            return model;
        }

        private void SaveCheckoutPriceSnapshot(CartViewModel cart)
        {
            Session["checkoutPriceSnapshot"] = CartPriceSnapshot.Capture(cart);
        }

        private bool MatchesCheckoutPriceSnapshot(CartViewModel cart)
        {
            return CartPriceSnapshot.Matches(
                Session["checkoutPriceSnapshot"] as IDictionary<int, decimal>,
                cart);
        }

        [Authorize]
        public ActionResult CheckForm()
        {
            var cart = BuildCartViewModel(GetCart());
            if (!cart.Items.Any())
            {
                return RedirectToAction("Cart");
            }

            SaveCheckoutPriceSnapshot(cart);
            ViewBag.Cart = cart;
            return View(new CheckoutViewModel());
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult PlaceOrder(CheckoutViewModel model)
        {
            var username = User.Identity.Name;
            var total = 0m;
            var count = 0;
            var orderGroupId = Guid.NewGuid();

            // Hold a serializable read while rechecking the catalog and writing
            // the order so another transaction cannot change prices in between.
            using (var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                var cart = BuildCartViewModel(GetCart());
                if (!cart.Items.Any())
                {
                    ModelState.AddModelError("", "Your cart is empty or no longer contains available products.");
                }

                if (!ModelState.IsValid)
                {
                    SaveCheckoutPriceSnapshot(cart);
                    ViewBag.Cart = cart;
                    return View("CheckForm", model);
                }

                if (!MatchesCheckoutPriceSnapshot(cart))
                {
                    SaveCheckoutPriceSnapshot(cart);
                    ModelState.AddModelError("", "Product prices have changed. Please review the updated total and place your order again.");
                    ViewBag.Cart = cart;
                    return View("CheckForm", model);
                }

                var unavailableItem = cart.HasSufficientStock
                    ? null
                    : cart.Items.FirstOrDefault(item =>
                        item.Quantity <= 0 || item.Quantity > item.AvailableQuantity);
                if (unavailableItem != null)
                {
                    ModelState.AddModelError(
                        "",
                        "Only " + unavailableItem.AvailableQuantity + " unit(s) of "
                            + unavailableItem.Name + " are currently available. Please update your cart.");
                    SaveCheckoutPriceSnapshot(cart);
                    ViewBag.Cart = cart;
                    return View("CheckForm", model);
                }

                var productIds = cart.Items.Select(item => item.ProductId).ToList();
                var productsById = db.Products
                    .Where(product => productIds.Contains(product.ProductId))
                    .ToDictionary(product => product.ProductId);

                foreach (var item in cart.Items)
                {
                    var product = productsById[item.ProductId];
                    var lineTotal = item.UnitPrice * item.Quantity;
                    product.quatity = (product.quatity ?? 0) - item.Quantity;
                    db.Orders.Add(new Order
                    {
                        Name = model.Name,
                        OrderGroupId = orderGroupId,
                        ShippingAddress = model.ShippingAddress,
                        ShippingCity = model.ShippingCity,
                        ShippingRegion = model.ShippingRegion,
                        ShippingPostalCode = model.ShippingPostalCode,
                        ShippingCountryCode = model.ShippingCountryCode.ToUpperInvariant(),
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
                    SaveCheckoutPriceSnapshot(cart);
                    ViewBag.Cart = cart;
                    return View("CheckForm", model);
                }

                db.SaveChanges();
                transaction.Commit();
            }

            Session.Remove("cart");
            Session.Remove("checkoutPriceSnapshot");
            TempData["OrderTotal"] = total;
            TempData["OrderCount"] = count;
            TempData["OrderGroupId"] = orderGroupId;
            return RedirectToAction("OrderConfirmation");
        }

        [Authorize]
        public ActionResult OrderConfirmation()
        {
            ViewBag.Total = TempData["OrderTotal"];
            ViewBag.Count = TempData["OrderCount"];
            ViewBag.OrderGroupId = TempData["OrderGroupId"];
            return View();
        }

        public ActionResult Lowprice()
        {
            var maximum = LowPriceMaximum;
            ViewBag.pall = CatalogPriceBands.LowPrice(db.Products, maximum).ToList();
            SetPriceBandViewData();
            return View("ProductList");
        }

        public ActionResult Hightprice()
        {
            var maximum = LowPriceMaximum;
            ViewBag.pall = CatalogPriceBands.HighPrice(db.Products, maximum).ToList();
            SetPriceBandViewData();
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