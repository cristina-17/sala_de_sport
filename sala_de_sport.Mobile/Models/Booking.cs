using System.ComponentModel.DataAnnotations;

namespace sala_de_sport.Mobile.Models
{
    public class Booking
    {
        public int ID { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Data Programarii")]
        public DateTime Data { get; set; }

        [Display(Name = "Membru")]
        public int? MemberID { get; set; }
        public Member? Member { get; set; }

        [Display(Name = "Antrenor")]
        public int? TrainerID { get; set; }
        public Trainer? Trainer { get; set; }

        [Display(Name = "Clasa")]
        public int? GymClassID { get; set; }
        public GymClass? GymClass { get; set; }

        [Display(Name = "Sala")]
        public int? StudioID { get; set; }
        public Studio? Studio { get; set; }
    }
}