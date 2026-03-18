using Microsoft.AspNetCore.Mvc;
using QLChamSocThuCung.Data;
using QLChamSocThuCung.Models;
using System.Linq;
namespace QLChamSocThuCung.Controllers
{
    public class VaccineController : Controller
    {
        private QLChamSocThuCungContext db;

        public VaccineController(QLChamSocThuCungContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            var list = db.VaccineSchedules.ToList();
            return View(list);
        }

        public JsonResult GetEvents()
        {
            var events = db.VaccineSchedules.Select(v => new
            {
                title = v.PetName + " - " + v.VaccineName,
                start = v.Date
            }).ToList();

            return Json(events);
        }
    }
}