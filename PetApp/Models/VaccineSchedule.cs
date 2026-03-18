using System;
using System.ComponentModel.DataAnnotations;

namespace QLChamSocThuCung.Models
{
    public class VaccineSchedule
    {
        public int Id { get; set; }

        public string PetName { get; set; }

        public string VaccineName { get; set; }

        public DateTime Date { get; set; }

        public string Note { get; set; }
    }
}