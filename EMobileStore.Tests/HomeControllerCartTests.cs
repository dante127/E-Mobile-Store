using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using EMobileStore.Controllers;
using EMobileStore.Models;
using NUnit.Framework;

namespace EMobileStore.Tests
{
    [TestFixture]
    public class HomeControllerCartTests
    {
        [Test]
        public void Cart_WithNoId_ReturnsEmptyCart()
        {
            using (var controller = CreateController(new List<Item>()))
            {
                var result = controller.Cart() as ViewResult;

                Assert.IsNotNull(result);
                var model = result.Model as CartViewModel;
                Assert.IsNotNull(model);
                Assert.AreEqual(0, model.ItemCount);
            }
        }

        [Test]
        public void RemoveFromCart_RemovesMatchingProduct()
        {
            var cart = new List<Item>
            {
                new Item
                {
                    prodcut = new Product { ProductId = 7, Name = "Phone" },
                    quantitiy = 2
                }
            };

            using (var controller = CreateController(cart))
            {
                var result = controller.RemoveFromCart(7) as RedirectToRouteResult;

                Assert.IsNotNull(result);
                Assert.AreEqual(0, cart.Count);
            }
        }

        [Test]
        public void RemoveFromCart_WithUnknownProduct_LeavesCartAlone()
        {
            var cart = new List<Item>
            {
                new Item
                {
                    prodcut = new Product { ProductId = 7, Name = "Phone" },
                    quantitiy = 1
                }
            };

            using (var controller = CreateController(cart))
            {
                controller.RemoveFromCart(99);

                Assert.AreEqual(1, cart.Count);
            }
        }

        private static HomeController CreateController(List<Item> cart)
        {
            var session = new FakeSession();
            session["cart"] = cart;

            var controller = new HomeController();
            controller.ControllerContext = new ControllerContext(
                new FakeHttpContext(session),
                new RouteData(),
                controller);

            return controller;
        }

        private sealed class FakeSession : HttpSessionStateBase
        {
            private readonly Dictionary<string, object> values = new Dictionary<string, object>();

            public override object this[string name]
            {
                get
                {
                    object value;
                    return values.TryGetValue(name, out value) ? value : null;
                }
                set { values[name] = value; }
            }
        }

        private sealed class FakeHttpContext : HttpContextBase
        {
            private readonly HttpSessionStateBase session;

            public FakeHttpContext(HttpSessionStateBase session)
            {
                this.session = session;
            }

            public override HttpSessionStateBase Session
            {
                get { return session; }
            }
        }
    }
}