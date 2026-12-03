using EMobileStore.Models;
using NUnit.Framework;

namespace EMobileStore.Tests
{
    [TestFixture]
    public class CartPriceSnapshotTests
    {
        [Test]
        public void Matches_WhenCartAndPricesAreUnchanged()
        {
            var cart = new CartViewModel();
            cart.Items.Add(new CartItemViewModel { ProductId = 10, UnitPrice = 19.95m, Quantity = 2 });
            cart.Items.Add(new CartItemViewModel { ProductId = 20, UnitPrice = 5m, Quantity = 1 });
            var snapshot = CartPriceSnapshot.Capture(cart);

            Assert.IsTrue(CartPriceSnapshot.Matches(snapshot, cart));
        }

        [Test]
        public void DoesNotMatch_WhenPriceChanges()
        {
            var cart = new CartViewModel();
            cart.Items.Add(new CartItemViewModel { ProductId = 10, UnitPrice = 19.95m, Quantity = 2 });
            var snapshot = CartPriceSnapshot.Capture(cart);
            cart.Items[0].UnitPrice = 20m;

            Assert.IsFalse(CartPriceSnapshot.Matches(snapshot, cart));
        }

        [Test]
        public void DoesNotMatch_WhenCartContentsChange()
        {
            var cart = new CartViewModel();
            cart.Items.Add(new CartItemViewModel { ProductId = 10, UnitPrice = 19.95m, Quantity = 2 });
            var snapshot = CartPriceSnapshot.Capture(cart);
            cart.Items.Add(new CartItemViewModel { ProductId = 20, UnitPrice = 5m, Quantity = 1 });

            Assert.IsFalse(CartPriceSnapshot.Matches(snapshot, cart));
        }

        [Test]
        public void DoesNotMatch_WhenNoCheckoutSnapshotWasCaptured()
        {
            Assert.IsFalse(CartPriceSnapshot.Matches(null, new CartViewModel()));
        }
    }
}
