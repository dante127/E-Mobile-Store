namespace EMobileStore.Migrations
{
    using System.Linq;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using EMobileStore.Models;

    internal sealed class Configuration : DbMigrationsConfiguration<ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
        }

        protected override void Seed(ApplicationDbContext context)
        {
            // Legacy Customer.Password values are plaintext and are never used
            // for authentication. Clear every existing value as part of the
            // identity/data migration, including accounts that never return.
            context.Database.ExecuteSqlCommand(
                "UPDATE dbo.Customers SET Password = NULL WHERE Password IS NOT NULL");

            // Categories are matched by name so existing rows are not
            // duplicated when migrations run. On an empty database these
            // receive identities 1-4, which the storefront category routes use.
            context.Categories.AddOrUpdate(
                c => c.Name,
                new Category { Name = "Apple" },
                new Category { Name = "Samsung" },
                new Category { Name = "Hawawi" },
                new Category { Name = "Accessories" });
            context.SaveChanges();

            // Seed a small starter catalog only when the store has no
            // products. Administrators can safely edit or delete these rows.
            if (context.Products.Any())
            {
                return;
            }

            var apple = context.Categories.Where(c => c.Name == "Apple").Select(c => c.Id).First();
            var samsung = context.Categories.Where(c => c.Name == "Samsung").Select(c => c.Id).First();
            var hawawi = context.Categories.Where(c => c.Name == "Hawawi").Select(c => c.Id).First();
            var accessories = context.Categories.Where(c => c.Name == "Accessories").Select(c => c.Id).First();

            context.Products.Add(new Product
            {
                Name = "iPhone X",
                price = 999m,
                quatity = 10,
                Photo = "iPhoneX-up.png",
                description = "Apple iPhone X with 64 GB storage.",
                IdCat = apple,
                color = "Black",
                storage = 64,
                score = 0
            });
            context.Products.Add(new Product
            {
                Name = "Samsung Galaxy S9",
                price = 899m,
                quatity = 10,
                Photo = "samsung-galaxys9.png",
                description = "Samsung Galaxy S9 with 64 GB storage.",
                IdCat = samsung,
                color = "Black",
                storage = 64,
                score = 0
            });
            context.Products.Add(new Product
            {
                Name = "Huawei P20 Pro",
                price = 799m,
                quatity = 10,
                Photo = "huawei-p20-pro.jpg",
                description = "Huawei P20 Pro with 128 GB storage.",
                IdCat = hawawi,
                color = "Black",
                storage = 128,
                score = 0
            });
            context.Products.Add(new Product
            {
                Name = "Wireless Earphones",
                price = 159m,
                quatity = 25,
                Photo = "ipAirpods.jpg",
                description = "Wireless earphones and charging case.",
                IdCat = accessories,
                color = "White",
                score = 0
            });
        }
    }
}
