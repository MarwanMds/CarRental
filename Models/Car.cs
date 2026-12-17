using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarRental.Models
{
    public partial class Car
    {
        [Key]
        [Column("CarID")]
        public int CarId { get; set; }

        [Display(Name = "Marque")]
        [Required(ErrorMessage = "La marque est obligatoire.")]
        [StringLength(50)]
        public string Brand { get; set; } = "";

        [Display(Name = "Modèle")]
        [Required(ErrorMessage = "Le modèle est obligatoire.")]
        [StringLength(50)]
        public string Model { get; set; } = "";

        [Display(Name = "Année")]
        public int Year { get; set; } = DateTime.Today.Year;

        [Display(Name = "Matricule")]
        [Required(ErrorMessage = "Le matricule est obligatoire.")]
        [StringLength(30)]
        public string RegistrationNumber { get; set; } = "";

        [Display(Name = "Couleur")]
        [Required(ErrorMessage = "La couleur est obligatoire.")]
        [StringLength(30)]
        public string Color { get; set; } = "";

        [Display(Name = "Prix / jour (MAD)")]
        [Range(1, 100000, ErrorMessage = "Le prix doit être positif.")]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal PricePerDay { get; set; }

        [Display(Name = "Statut")]
        [StringLength(20)]
        public string Status { get; set; } = "Available";

        public virtual ICollection<Rental> Rentals { get; set; } = new List<Rental>();
        public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    }
}
