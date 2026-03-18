using Microsoft.AspNetCore.Mvc;
using QLChamSocThuCung.Models;
using Microsoft.AspNetCore.Authorization;

namespace QLChamSocThuCung.Controllers
{
    [Authorize]
    public class PetController : Controller
    {
        static List<Pet> pets = new List<Pet>()
        {
            new Pet{Id=1,Name="Milo",Species="Chó",Age=2,Weight=5},
            new Pet{Id=2,Name="Kitty",Species="Mèo",Age=3,Weight=3}
        };

        public IActionResult Index(string search)
        {
            var list = pets;

            if (!string.IsNullOrEmpty(search))
            {
                list = pets.Where(p => p.Name.ToLower().Contains(search.ToLower())).ToList();
            }

            return View(list);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Pet pet)
        {
            pet.Id = pets.Max(p => p.Id) + 1;
            pets.Add(pet);

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var pet = pets.FirstOrDefault(p => p.Id == id);
            return View(pet);
        }

        [HttpPost]
        public IActionResult Edit(Pet pet)
        {
            var p = pets.FirstOrDefault(x => x.Id == pet.Id);

            p.Name = pet.Name;
            p.Species = pet.Species;
            p.Age = pet.Age;
            p.Weight = pet.Weight;

            return RedirectToAction("Index");
        }
        
            public IActionResult Delete(int id)
        {
            var pet = pets.FirstOrDefault(p => p.Id == id);
            pets.Remove(pet);

            return RedirectToAction("Index");
        }
    }
}