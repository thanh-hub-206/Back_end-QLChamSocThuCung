using Microsoft.AspNetCore.Mvc;
using QLChamSocThuCung.Data;
using QLChamSocThuCung.Models;
using System;
using System.Linq;

namespace QLChamSocThuCung.Controllers
{
    public class CheckoutController : Controller
    {
        private QLChamSocThuCungContext db;

        public CheckoutController(QLChamSocThuCungContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Order order)
        {
            order.OrderDate = DateTime.Now;

            db.Orders.Add(order);
            db.SaveChanges();

            ViewBag.Message = "Thanh toán thành công!";

            return View();
        }
    }
}