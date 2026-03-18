using Microsoft.AspNetCore.Mvc;
namespace QLChamSocThuCung.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Contact(string name, string email, string message)
        {
            ViewBag.ThongBao = "Đã gửi thành công! Cảm ơn bạn đã liên hệ " + name;

            return View();
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}