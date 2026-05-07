using Exam_2_Admin_Admin.DAL;
using Microsoft.AspNetCore.Mvc;

namespace Exam_2_Admin_Admin.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
