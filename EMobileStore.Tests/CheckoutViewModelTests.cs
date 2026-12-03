using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EMobileStore.Models;
using NUnit.Framework;

namespace EMobileStore.Tests
{
    [TestFixture]
    public class CheckoutViewModelTests
    {
        [Test]
        public void Name_IsRequired()
        {
            var model = new CheckoutViewModel();
            var results = new List<ValidationResult>();

            var isValid = Validator.TryValidateObject(
                model,
                new ValidationContext(model),
                results,
                validateAllProperties: true);

            Assert.IsFalse(isValid);
        }

        [Test]
        public void ValidShippingDetails_PassValidation()
        {
            var model = new CheckoutViewModel
            {
                Name = "Test Customer",
                ShippingAddress = "1 Store Street",
                ShippingCity = "Sydney",
                ShippingRegion = "NSW",
                ShippingPostalCode = "2000",
                ShippingCountryCode = "AU"
            };
            var results = new List<ValidationResult>();

            var isValid = Validator.TryValidateObject(
                model,
                new ValidationContext(model),
                results,
                validateAllProperties: true);

            Assert.IsTrue(isValid);
        }

        [Test]
        public void CountryCode_MustBeTwoLetters()
        {
            var model = new CheckoutViewModel
            {
                Name = "Test Customer",
                ShippingAddress = "1 Store Street",
                ShippingCity = "Sydney",
                ShippingRegion = "NSW",
                ShippingPostalCode = "2000",
                ShippingCountryCode = "AUS"
            };
            var results = new List<ValidationResult>();

            var isValid = Validator.TryValidateObject(
                model,
                new ValidationContext(model),
                results,
                validateAllProperties: true);

            Assert.IsFalse(isValid);
        }
    }
}