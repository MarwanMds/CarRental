using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CarRental.Models
{
    // Money spent by the agency (repair, fuel, insurance...).
    // It is used to calculate the profit in the dashboard.
    public class Expense
    {
        public static readonly string[] Categories =
        {
            "Maintenance", "Réparation", "Carburant", "Assurance", "Vignette", "Lavage", "Autre"
        };

        [Key]
        [Column("ExpenseID")]
        public int ExpenseId { get; set; }

        // Can be empty for a general expense (rent of the office, ...)
        [Display(Name = "Véhicule")]
        [Column("CarID")]
        public int? CarId { get; set; }

        [Display(Name = "Catégorie")]
        [Required(ErrorMessage = "La catégorie est obligatoire.")]
        [StringLength(30)]
        public string Category { get; set; } = "Maintenance";

        [Display(Name = "Description")]
        [StringLength(200)]
        public string? Description { get; set; }

        [Display(Name = "Montant (MAD)")]
        [Range(1, 1000000, ErrorMessage = "Le montant doit être positif.")]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Amount { get; set; }

        [Display(Name = "Date")]
        public DateOnly ExpenseDate { get; set; }

        [ForeignKey("CarId")]
        [ValidateNever]
        public virtual Car? Car { get; set; }
    }
}
