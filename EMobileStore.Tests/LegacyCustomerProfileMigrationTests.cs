using EMobileStore;
using EMobileStore.Models;
using NUnit.Framework;

namespace EMobileStore.Tests
{
    [TestFixture]
    public class LegacyCustomerProfileMigrationTests
    {
        [Test]
        public void Apply_CopiesProfileOnlyAndDiscardsLegacyPassword()
        {
            var user = new ApplicationUser { Email = "shopper@example.test" };
            var legacyCustomer = new Customer
            {
                Name = "Legacy Shopper",
                Phone = "0400 123 456",
                Password = "plain-text-secret"
            };

            LegacyCustomerProfileMigration.Apply(user, legacyCustomer);

            Assert.AreEqual("Legacy Shopper", user.DisplayName);
            Assert.AreEqual("0400 123 456", user.PhoneNumber);
            Assert.IsNull(legacyCustomer.Password);
        }

        [Test]
        public void Apply_DoesNotOverwriteIdentityProfileValues()
        {
            var user = new ApplicationUser
            {
                DisplayName = "Current Name",
                PhoneNumber = "0400 555 555"
            };
            var legacyCustomer = new Customer
            {
                Name = "Old Name",
                Phone = "0400 111 111",
                Password = "legacy-secret"
            };

            LegacyCustomerProfileMigration.Apply(user, legacyCustomer);

            Assert.AreEqual("Current Name", user.DisplayName);
            Assert.AreEqual("0400 555 555", user.PhoneNumber);
            Assert.IsNull(legacyCustomer.Password);
        }
    }
}
