using Microsoft.AspNetCore.Mvc;
using QLChamSocThuCung.Models;
using System.Collections.Generic;
using System.Linq;

namespace QLChamSocThuCung.Controllers
{
    public class BlogController : Controller
    {

        static List<Blog> blogs = new List<Blog>()
        {
            new Blog{
                Id = 1,
                Title = "Cách nuôi chó",
                Image = "/images/cho.jpg",
                Content = "Chó cần được tiêm vaccine đầy đủ, ăn uống hợp lý và vận động thường xuyên..."
            },

            new Blog{
                Id = 2,
                Title = "Cách nuôi mèo",
                Image = "/images/meo.jpg",
                Content = "Mèo cần môi trường sạch sẽ, thức ăn giàu protein và chăm sóc lông..."
            },

            new Blog{
                Id = 3,
                Title = "Dinh dưỡng thú cưng",
                Image = "/images/dinhduong.jpg",
                Content = "Thức ăn cho thú cưng cần đầy đủ vitamin và khoáng chất..."
            }
        };

        public IActionResult Index()
        {
            return View(blogs);
        }

        public IActionResult Detail(int id)
        {
            var blog = blogs.FirstOrDefault(b => b.Id == id);
            return View(blog);
        }
    }
}