using System.ComponentModel.DataAnnotations;

namespace QLChamSocThuCung.Models
{
    public class Pet
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Species { get; set; }

        public int Age { get; set; }

        public double Weight { get; set; }

        public string Image { get; set; }
    }
}