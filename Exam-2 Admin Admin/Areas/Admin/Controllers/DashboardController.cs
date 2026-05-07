using Microsoft.AspNetCore.Mvc;

namespace Exam_2_Admin_Admin.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}
