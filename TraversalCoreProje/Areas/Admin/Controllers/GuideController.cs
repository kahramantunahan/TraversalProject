using BusinessLayer.Abstract;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProje.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/Guide")]
    public class GuideController : Controller
    {
        private readonly IGuideService _guideService;

        public GuideController(IGuideService guideService)
        {
            _guideService = guideService;
        }
        [Route("")]
        [Route("Index")]
        public IActionResult Index()
        {
            var values = _guideService.TGetList();
            return View(values);
        }
        [Route("AddGuide")]
        public IActionResult AddGuide()
        {
            return View();
        }
        [HttpPost]
        [Route("AddGuide")]
        public IActionResult AddGuide(Guide p)
        {
            _guideService.TAdd(p);
            return RedirectToAction("Index");
        }
        [Route("EditGuide")]
        public IActionResult EditGuide(int id)
        {
            var values = _guideService.TGetById(id);
            return View (values);
        }
        [HttpPost]
        [Route("EditGuide")]
        public IActionResult EditGuide(Guide p)
        {
            _guideService.TUpdate(p);
            return RedirectToAction("Index");
        }
        [Route("ChangeToTrue/{id}")]
        public IActionResult ChangeToTrue(int id)
        {
            _guideService.TChangeToTrueByGuide(id);
            return RedirectToAction("Index", "Guide", new { area = "Admin" });
        }
        [Route("ChangeToFalse/{id}")]
        public IActionResult ChangeToFalse(int id)
        {
            _guideService.TChangeToFalseByGuide(id);
            return RedirectToAction("Index","Guide", new { area = "Admin"});
        }
    }
}
