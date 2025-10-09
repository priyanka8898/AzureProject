using Microsoft.AspNetCore.Mvc;

namespace AzureProject.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
         public IActionResult Display()
        {
            return View();
        }
        public IActionResult Show()
        {
            return View();
        }
    }
}
