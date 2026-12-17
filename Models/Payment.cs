using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CarRental.Models
{
    public class Payment
    {
        [Key]
        [Column("PaymentID")]
        public int PaymentId { get; set; }

        [Display(Name = "Location")]
        [Column("RentalID")]
        public int RentalId { get; set; }

        [Display(Name = "Montant (MAD)")]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Amount { get; set; }

        [Display(Name = "Date de paiement")]
        public DateOnly PaymentDate { get; set; }

        // Cash, Card or Bank Transfer
        [Display(Name = "Méthode")]
        [StringLength(30)]
        public string PaymentMethod { get; set; } = "Cash";

        [ForeignKey("RentalId")]
        [ValidateNever]
        public virtual Rental Rental { get; set; } = null!;
    }
}
