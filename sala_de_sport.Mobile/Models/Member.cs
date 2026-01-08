using System.ComponentModel.DataAnnotations;

namespace sala_de_sport.Mobile.Models
{
    public class Member
    {
        public int ID { get; set; }

        [RegularExpression(@"^[A-Z][a-zA-Z\s]*$", ErrorMessage = "Numele trebuie sa inceapa cu majuscula si sa contina doar litere")]
        [StringLength(30, MinimumLength = 3)]
        [Display(Name = "Nume Membru")]
        public string? Nume { get; set; }

        [RegularExpression(@"^[A-Z][a-zA-Z\s]*$", ErrorMessage = "Numele trebuie sa inceapa cu majuscula si sa contina doar litere")]
        [StringLength(70)]
        [Display(Name = "Prenume Membru")]
        public string? Prenume { get; set; }

        [Display(Name = "Full Name")]
        public string? FullName
        {
            get { return Prenume + " " + Nume; }
        }

        [Required(ErrorMessage = "Emailul este obligatoriu")]
        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Adresa de email nu este valida")]
        public string Email { get; set; }

        [RegularExpression(@"^0\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{3})$", ErrorMessage = "Telefon invalid (format: 0xxx xxx xxx)")]
        [Display(Name = "Numar Telefon")]
        public string? Telefon { get; set; }

        public ICollection<Booking>? Bookings { get; set; }
    }
}