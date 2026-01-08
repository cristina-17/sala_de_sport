using System.ComponentModel.DataAnnotations;

namespace sala_de_sport.Mobile.Models
{
    public class Studio
    {
        public int ID { get; set; }

        [Required]
        [Display(Name = "Nume Sala")]
        public string? NumeSala { get; set; }

        [Range(1, 200, ErrorMessage = "Capacitatea trebuie sa fie intre 1 si 200")]
        public int Capacitate { get; set; }

        public ICollection<Booking>? Bookings { get; set; }
        public ICollection<GymClass>? GymClasses { get; set; }
    }
}