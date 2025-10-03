using System.ComponentModel.DataAnnotations;
namespace Pizzarendeles.Models
{
    public class Pizzaadatok
    {
        [Required(ErrorMessage = "Kérjük adja meg a nevét!")]
        public string? Nev { get; set; }

        [Required(ErrorMessage = "Kérjük adja meg az e-mail címét!")]
        [EmailAddress]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Kérjük válasszon egy pizzát!")]
        public string? Pizzatipus { get; set; }

        [Required(ErrorMessage = "Kérjük válasszon egy pizza méretet!")]
        public string? Pizzameret { get; set; }

        [Required(ErrorMessage = "Kérjük válasszon, hogy kérek-e extra sajtot")]
        public bool? Extrasajt { get; set; }

    }
}
