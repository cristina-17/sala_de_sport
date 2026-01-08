using System.ComponentModel.DataAnnotations;

namespace sala_de_sport.Mobile.Models
{
    public class GymClass
    {
        public int ID { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Denumire Clasa")]
        public string? Nume { get; set; }

        [Range(10, 180, ErrorMessage = "Durata trebuie sa fie intre 10 si 180 minute")]
        [Display(Name = "Durata (min)")]
        public int Durata { get; set; }
        [Display(Name = "Data Clasei")]
        [DataType(DataType.Date)]
        public DateTime DataClasa { get; set; }

        public int? StudioID { get; set; }
        public Studio? Studio { get; set; }
        public int? TrainerID { get; set; }
        public Trainer? Trainer { get; set; }
        public ICollection<Booking>? Bookings { get; set; }
    }
}