using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CarRental.Models
{
    public class Rental
    {
        [Key]
        [Column("RentalID")]
        public int RentalId { get; set; }

        [Display(Name = "Client")]
        [Column("ClientID")]
        public int ClientId { get; set; }

        [Display(Name = "Véhicule")]
        [Column("CarID")]
        public int CarId { get; set; }

        [Display(Name = "Date de début")]
        public DateOnly StartDate { get; set; }

        [Display(Name = "Date de fin")]
        public DateOnly EndDate { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal TotalPrice { get; set; }

        // Active, Completed or Cancelled
        [StringLength(20)]
        public string Status { get; set; } = "Active";

        [ForeignKey("CarId")]
        [ValidateNever]
        public virtual Car Car { get; set; } = null!;

        [ForeignKey("ClientId")]
        [ValidateNever]
        public virtual Client Client { get; set; } = null!;

        [ValidateNever]
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

        // ----- small calculated values (not stored in the database) -----

        [NotMapped]
        public int Days
        {
            get { return EndDate.DayNumber - StartDate.DayNumber; }
        }

        // Total of the payments (the Payments must be loaded with Include)
        [NotMapped]
        public decimal PaidAmount
        {
            get { return Payments.Sum(p => p.Amount); }
        }

        [NotMapped]
        public decimal RemainingAmount
        {
            get { return TotalPrice - PaidAmount; }
        }

        // An active rental whose end date is already past
        [NotMapped]
        public bool IsLate
        {
            get { return Status == "Active" && EndDate < DateOnly.FromDateTime(DateTime.Today); }
        }

        [NotMapped]
        public int LateDays
        {
            get { return DateOnly.FromDateTime(DateTime.Today).DayNumber - EndDate.DayNumber; }
        }
    }
}
