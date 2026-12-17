using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRental.Models
{
    public class Client
    {
        [Key]
        [Column("ClientID")]
        public int ClientId { get; set; }

        [Display(Name = "Nom complet")]
        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(100)]
        public string FullName { get; set; } = "";

        [Display(Name = "Téléphone")]
        [Required(ErrorMessage = "Le téléphone est obligatoire.")]
        [StringLength(20)]
        public string Phone { get; set; } = "";

        [Display(Name = "E-mail")]
        [StringLength(100)]
        public string? Email { get; set; }

        [Display(Name = "Adresse")]
        [StringLength(200)]
        public string? Address { get; set; }

        public virtual ICollection<Rental> Rentals { get; set; } = new List<Rental>();
    }
}
