using BusinessLayer.Abstract;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace TraversalCoreProje.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UserController : Controller
    {
        private readonly IAppUserService _appUserService;
        private readonly IReservationService _reservationService;


        public UserController(IAppUserService appUserService, IReservationService reservationService)
        {
            _appUserService = appUserService;
            _reservationService = reservationService;
        }

        public IActionResult Index()
        {
            var values = _appUserService.TGetList();
            return View(values);
        }
        public ActionResult DeleteUser(int id)
        {
            var deleteValue = _appUserService.TGetById(id);
            _appUserService.TDelete(deleteValue);
            return RedirectToAction("Index");
        }
        public ActionResult EditUser(int id)
        {
            var editValue = _appUserService.TGetById(id);
            return View(editValue);
        }
        [HttpPost]
        public ActionResult EditUser(AppUser p)
        {
            _appUserService.TUpdate(p);
            return RedirectToAction("Index");
        }
        public IActionResult CommentUser(int id)
        {
            _appUserService.TGetList();
            return View();
        }
        public IActionResult ReservationUser(int id)
        {
            var values = _reservationService.GetListWithReservationByAccepted(id);
            return View(values);
        }
    }
}
