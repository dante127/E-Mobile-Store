using System.Linq;
using System.Reflection;
using System.Web.Mvc;
using EMobileStore.Controllers;
using NUnit.Framework;

namespace EMobileStore.Tests
{
    [TestFixture]
    public class AuthorizationAttributeTests
    {
        [Test]
        public void ProductsController_RequiresAdminRole()
        {
            var attribute = typeof(ProductsController)
                .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
                .Cast<AuthorizeAttribute>()
                .Single();

            Assert.AreEqual(AppRoles.Admin, attribute.Roles);
        }

        [TestCase("Cart")]
        [TestCase("CheckForm")]
        [TestCase("OrderConfirmation")]
        public void HomeActions_RequireAuthentication(string actionName)
        {
            var methods = typeof(HomeController).GetMethods()
                .Where(m => m.Name == actionName)
                .ToList();

            Assert.IsTrue(methods.Any(m => m.GetCustomAttributes(typeof(AuthorizeAttribute), true).Any()));
        }

        [TestCase("RemoveFromCart")]
        [TestCase("PlaceOrder")]
        [TestCase("star")]
        public void HomePostActions_RequireAuthenticationAndAntiForgery(string actionName)
        {
            var methods = typeof(HomeController).GetMethods()
                .Where(m => m.Name == actionName)
                .ToList();

            Assert.IsTrue(methods.Any(m => m.GetCustomAttributes(typeof(HttpPostAttribute), true).Any()));
            Assert.IsTrue(methods.Any(m => m.GetCustomAttributes(typeof(AuthorizeAttribute), true).Any()));
            Assert.IsTrue(methods.Any(m => m.GetCustomAttributes(typeof(ValidateAntiForgeryTokenAttribute), true).Any()));
        }
    }
}