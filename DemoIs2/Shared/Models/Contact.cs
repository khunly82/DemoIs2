using DemoIs2.Validators;
using System.ComponentModel.DataAnnotations;

namespace DemoIs2.Shared.Models
{
    [RequireOneOf(nameof(Email), nameof(Phone), ErrorMessage = "L'email ou le telephone est requis")]
    public class Contact
    {
        public string? Id { get; init; }
        [Required(ErrorMessage = "Champs requis"), MaxLength(50, ErrorMessage = "Trop long")]
        public required string LastName { get; set; }
        [Required, MaxLength(50)]
        public required string FirstName { get; set; }
        [Required]
        public ContactType Type { get; set; }
        [RegularExpression("^\\d+$", ErrorMessage = "Numero de téléphone invalide")]
        public string? Phone { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public enum ContactType
        {
            Famille, Perso, Travail
        }
    }
}
