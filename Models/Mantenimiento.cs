
using System.ComponentModel.DataAnnotations;

namespace AutoCare_AD02.Models
{
    public class Mantenimiento
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un vehículo")]
        public int IdVehiculo { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un tipo de mantenimiento")]
        public int IdTipoMantenimiento { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "La hora es obligatoria")]
        [DataType(DataType.Time)]
        public TimeSpan Hora { get; set; }

        [Range(0, int.MaxValue,
            ErrorMessage = "El kilometraje no puede ser negativo")]
        public int Kilometraje { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un estado")]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(500)]
        public string? Observaciones { get; set; }

        // Datos relacionados para mostrar en el listado
        public string? PlacaVehiculo { get; set; }

        public string? NombreTipoMantenimiento { get; set; }
    }
}
