using EMobileStore.Models;
using NUnit.Framework;

namespace EMobileStore.Tests
{
    [TestFixture]
    public class CartViewModelTests
    {
        [Test]
        public void LineTotal_UsesUnitPriceAndQuantity()
        {
            var item = new CartItemViewModel { UnitPrice = 12.5m, Quantity = 3 };

            Assert.AreEqual(37.5m, item.LineTotal);
        }

        [Test]
        public void DecimalCurrencyTotals_AvoidFloatingPointRounding()
        {
            var item = new CartItemViewModel { UnitPrice = 0.10m, Quantity = 3 };

            Assert.AreEqual(0.30m, item.LineTotal);
        }

        [Test]
        public void Totals_SumAllItems()
        {
            var cart = new CartViewModel();
            cart.Items.Add(new CartItemViewModel { UnitPrice = 10m, Quantity = 2 });
            cart.Items.Add(new CartItemViewModel { UnitPrice = 5.5m, Quantity = 1 });

            Assert.AreEqual(3, cart.ItemCount);
            Assert.AreEqual(25.5m, cart.Subtotal);
        }

        [Test]
        public void EmptyCart_HasZeroTotals()
        {
            var cart = new CartViewModel();

            Assert.AreEqual(0, cart.ItemCount);
            Assert.AreEqual(0m, cart.Subtotal);
        }

        [Test]
        public void HasSufficientStock_RequiresPositiveQuantityWithinAvailableStock()
        {
            var cart = new CartViewModel();
            cart.Items.Add(new CartItemViewModel { Quantity = 2, AvailableQuantity = 2 });

            Assert.IsTrue(cart.HasSufficientStock);

            cart.Items[0].Quantity = 3;
            Assert.IsFalse(cart.HasSufficientStock);

            cart.Items[0].Quantity = 0;
            Assert.IsFalse(cart.HasSufficientStock);
        }
    }
}
