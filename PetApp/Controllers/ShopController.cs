using Microsoft.AspNetCore.Mvc;
using QLChamSocThuCung.Data;
using QLChamSocThuCung.Models;
using System.IO;
public class ShopController : Controller
{
    private readonly QLChamSocThuCungContext _context;

    private readonly IWebHostEnvironment _env;

    public ShopController(QLChamSocThuCungContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public IActionResult Index()
    {
        var products = _context.Products.ToList();
        return View(products);
    }
    [HttpPost]
    public async Task<IActionResult> Create(Product product)
    {
        if (product.ImageFile != null)
        {
            string folder = Path.Combine(_env.WebRootPath, "images");
            string fileName = product.ImageFile.FileName;

            string path = Path.Combine(folder, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await product.ImageFile.CopyToAsync(stream);
            }

            product.Image = "/images/" + fileName;
        }

        _context.Add(product);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }
}