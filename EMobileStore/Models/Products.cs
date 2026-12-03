using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EMobileStore.Models
{
    public static class CatalogPriceBands
    {
        public static IQueryable<Product> LowPrice(IQueryable<Product> products, decimal maximum)
        {
            return products.Where(product => product.price <= maximum);
        }

        public static IQueryable<Product> HighPrice(IQueryable<Product> products, decimal maximum)
        {
            return products.Where(product => product.price > maximum);
        }
    }

    public class Products : IDisposable
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        public List<Product> LastProduct(int n)
        {
            return db.Products.OrderByDescending(p => p.ProductId).Take(n).ToList();
        }

        public List<Product> RelatedProduct(Product product, int n)
        {
            if (product == null)
            {
                return new List<Product>();
            }

            return db.Products
                .Where(p => p.IdCat == product.IdCat && p.ProductId != product.ProductId)
                .Take(n)
                .ToList();
        }

        public Product find(int id)
        {
            return db.Products.Find(id);
        }

        public List<Product> fromup(int n)
        {
            return db.Products.OrderBy(p => p.ProductId).Take(n).ToList();
        }

        public List<Product> FindAll()
        {
            return db.Products.ToList();
        }

        public void Dispose()
        {
            db.Dispose();
        }
    }
}