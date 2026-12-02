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
        public void ValidName_PassesValidation()
        {
            var model = new CheckoutViewModel { Name = "Test Customer" };
            var results = new List<ValidationResult>();

            var isValid = Validator.TryValidateObject(
                model,
                new ValidationContext(model),
                results,
                validateAllProperties: true);

            Assert.IsTrue(isValid);
        }
    }
}