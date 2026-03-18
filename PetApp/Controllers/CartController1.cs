using Microsoft.AspNetCore.Mvc;
using QLChamSocThuCung.Models;
using System.Collections.Generic;
using System.Linq;

namespace QLChamSocThuCung.Controllers
{
    public class CartController : Controller
    {
        private static List<CartItem> cart = new List<CartItem>();

        public IActionResult Index()
        {
            return View(cart);
        }

        public IActionResult Add(int id, string name, int price, string image)
        {
            var item = cart.FirstOrDefault(p => p.ProductId == id);

            if (item != null)
            {
                item.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = id,
                    Name = name,
                    Price = price,
                    Quantity = 1,
                    Image = image
                });
            }

            return RedirectToAction("Index");
        }

        public IActionResult Remove(int id)
        {
            var item = cart.FirstOrDefault(p => p.ProductId == id);

            if (item != null)
            {
                cart.Remove(item);
            }

            return RedirectToAction("Index");
        }
    }
}