using Microsoft.AspNetCore.Mvc;

namespace AzureProject.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}
