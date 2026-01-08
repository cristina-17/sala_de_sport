using System.ComponentModel.DataAnnotations;

namespace sala_de_sport.Mobile.Models
{
    public class Trainer
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Numele antrenorului este obligatoriu")]
        [StringLength(30, MinimumLength = 3)]
        [Display(Name = "Nume Antrenor")]
        public string? Nume { get; set; }

        [Required(ErrorMessage = "Prenumele antrenorului este obligatoriu")]
        [StringLength(70)]
        [Display(Name = "Prenume Antrenor")]
        public string? Prenume { get; set; }
        public ICollection<GymClass>? GymClasses { get; set; }

        [Display(Name = "Full Name")]
        public string FullName => Prenume + " " + Nume;

        [StringLength(50)]
        public string? Specializare { get; set; }

        public ICollection<Booking>? Bookings { get; set; }
    }
}