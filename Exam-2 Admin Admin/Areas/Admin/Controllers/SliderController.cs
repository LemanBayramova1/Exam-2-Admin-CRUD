using Exam_2_Admin_Admin.DAL;
using Exam_2_Admin_Admin.Extensions;
using Exam_2_Admin_Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace Exam_2_Admin_Admin.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public SliderController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public IActionResult Index()
        {
            List<Slider> sliders = _context.Sliders.ToList();
            return View(sliders);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Slider slider)
        {
            if (slider.ImageFile == null)
            {
                ModelState.AddModelError("ImageFile", "Zəhmət olmasa şəkil seçin.");
                return View(slider);
            }

            if (!slider.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "File must be image...");
                return View();
            }
            if (!(slider.ImageFile.Length < 4 * 1024 * 1024))
            {
                ModelState.AddModelError("ImageFile", "File size limit is 4MB...");
                return View();
            }
            slider.ImageUrl = slider.ImageFile.SaveImage(_env, "uploads/sliders");
            if (!ModelState.IsValid) return View();

            _context.Sliders.Add(slider);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        
        [HttpPost]
        public IActionResult Delete(int id)
        {
            Slider slider = _context.Sliders.Find(id);
            slider.IsDeleted = true;
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public IActionResult Restore(int id)
        {
            Slider slider = _context.Sliders.Find(id);
            slider.IsDeleted = false;
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Update(int id)
        {
            Slider slider = _context.Sliders.Find(id);
            return View(slider);
        }
        [HttpPost]
            public IActionResult Update(Slider slider)
            {
                if (!ModelState.IsValid) return View();
                Slider oldSlider = _context.Sliders.Find(slider.Id);
                oldSlider.Title = slider.Title;
                oldSlider.Description = slider.Description;
                oldSlider.ImageUrl = slider.ImageUrl;
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
    }
}









