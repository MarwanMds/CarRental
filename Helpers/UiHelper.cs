namespace CarRental.Helpers
{
    // Small helpers used in the views (labels, colors, money format)
    public static class UiHelper
    {
        public static string Money(decimal value)
        {
            return value.ToString("N2") + " MAD";
        }

        public static string Money0(decimal value)
        {
            return value.ToString("N0") + " MAD";
        }

        // French text of a status stored in English in the database
        public static string StatusLabel(string status)
        {
            switch (status)
            {
                case "Available": return "Disponible";
                case "Rented": return "Loué";
                case "Maintenance": return "Maintenance";
                case "Active": return "En cours";
                case "Completed": return "Terminée";
                case "Cancelled": return "Annulée";
                case "Cash": return "Espèces";
                case "Card": return "Carte";
                case "Bank Transfer": return "Virement";
                default: return status;
            }
        }

        // CSS class (see site.css) of the colored badge
        public static string StatusClass(string status)
        {
            switch (status)
            {
                case "Available":
                case "Completed":
                    return "badge-green";
                case "Rented":
                case "Active":
                    return "badge-blue";
                case "Maintenance":
                    return "badge-orange";
                case "Cancelled":
                    return "badge-gray";
                default:
                    return "badge-gray";
            }
        }

        public static string FirstLetter(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "?";
            return name.Trim().Substring(0, 1).ToUpper();
        }
    }
}
