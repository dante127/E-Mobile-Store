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
            var item = new CartItemViewModel { UnitPrice = 12.5, Quantity = 3 };

            Assert.AreEqual(37.5, item.LineTotal, 0.001);
        }

        [Test]
        public void Totals_SumAllItems()
        {
            var cart = new CartViewModel();
            cart.Items.Add(new CartItemViewModel { UnitPrice = 10, Quantity = 2 });
            cart.Items.Add(new CartItemViewModel { UnitPrice = 5.5, Quantity = 1 });

            Assert.AreEqual(3, cart.ItemCount);
            Assert.AreEqual(25.5, cart.Subtotal, 0.001);
        }

        [Test]
        public void EmptyCart_HasZeroTotals()
        {
            var cart = new CartViewModel();

            Assert.AreEqual(0, cart.ItemCount);
            Assert.AreEqual(0, cart.Subtotal, 0.001);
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
