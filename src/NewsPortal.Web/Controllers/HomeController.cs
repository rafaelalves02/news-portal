using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NewsPortal.Web.Models;

namespace NewsPortal.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            throw new Exception("Some exception");

            return View();
        }
    }
}
