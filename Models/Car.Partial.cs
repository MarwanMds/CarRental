using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Models;

public class CarMetadata
{
    [Display(Name = "Marque")]
    [Required(ErrorMessage = "La marque est obligatoire.")]
    public string Brand { get; set; } = null!;

    [Display(Name = "Modèle")]
    [Required(ErrorMessage = "Le modèle est obligatoire.")]
    public string Model { get; set; } = null!;

    [Display(Name = "Année")]
    public int Year { get; set; }

    [Display(Name = "Matricule")]
    [Required(ErrorMessage = "Le numéro d'immatriculation est obligatoire.")]
    public string RegistrationNumber { get; set; } = null!;

    [Display(Name = "Couleur")]
    [Required(ErrorMessage = "La couleur est obligatoire.")]
    public string Color { get; set; } = null!;

    [Display(Name = "Prix / Jour (MAD)")]
    public decimal PricePerDay { get; set; }

    [Display(Name = "Statut")]
    public string Status { get; set; } = null!;
}

[ModelMetadataType(typeof(CarMetadata))]
public partial class Car
{
    // Retourne le chemin de l'image sans modifier la table SQL Server
    [NotMapped]
    public string ImageUrl
    {
        get
        {
            string webRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "cars");
            string[] extensions = { ".jpg", ".jpeg", ".png", ".webp" };
            foreach (string ext in extensions)
            {
                string customFile = $"car_{CarId}{ext}";
                if (File.Exists(Path.Combine(webRoot, customFile)))
                {
                    return $"/images/cars/{customFile}";
                }
            }

            string text = $"{Brand} {Model}".ToLower();
            if (text.Contains("corolla")) return "/images/cars/corolla.svg";
            if (text.Contains("logan")) return "/images/cars/logan.svg";
            if (text.Contains("i20")) return "/images/cars/i20.svg";
            if (text.Contains("golf")) return "/images/cars/golf8.svg";
            if (text.Contains("clio")) return "/images/cars/clio5.svg";
            if (text.Contains("208") || text.Contains("peugeot")) return "/images/cars/peugeot208.svg";

            return "/images/cars/default-car.svg";
        }
    }
}
