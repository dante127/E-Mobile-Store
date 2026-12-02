using System.Web.Mvc;
using EMobileStore.Models;

namespace EMobileStore.Controllers
{
    // Legacy customer routes are kept so old links do not break. Authentication
    // is handled exclusively by ASP.NET Identity through AccountController.
    public class CustomersController : Controller
    {
        [HttpGet]
        public ActionResult Login()
        {
            return RedirectToAction("Login", "Account");
        }

        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public ActionResult Register()
        {
            return RedirectToAction("Register", "Account");
        }

        [HttpPost]
        public ActionResult Register(Customer customer)
        {
            return RedirectToAction("Register", "Account");
        }

        [HttpGet]
        public ActionResult Logout()
        {
            return RedirectToAction("Index", "Home");
        }
    }
}