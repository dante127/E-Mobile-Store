using System.Linq;
using EMobileStore.Models;
using NUnit.Framework;

namespace EMobileStore.Tests
{
    [TestFixture]
    public class CatalogPriceBandsTests
    {
        [Test]
        public void LowPrice_IncludesConfiguredBoundaryAndExcludesHigherOrMissingPrice()
        {
            var products = new[]
            {
                new Product { ProductId = 1, price = 799.99m },
                new Product { ProductId = 2, price = 800m },
                new Product { ProductId = 3, price = 800.01m },
                new Product { ProductId = 4, price = null }
            }.AsQueryable();

            var result = CatalogPriceBands.LowPrice(products, 800m).ToList();

            CollectionAssert.AreEqual(new[] { 1, 2 }, result.Select(product => product.ProductId));
        }

        [Test]
        public void HighPrice_UsesSameConfiguredBoundary()
        {
            var products = new[]
            {
                new Product { ProductId = 1, price = 800m },
                new Product { ProductId = 2, price = 800.01m }
            }.AsQueryable();

            var result = CatalogPriceBands.HighPrice(products, 800m).ToList();

            CollectionAssert.AreEqual(new[] { 2 }, result.Select(product => product.ProductId));
        }
    }
}
