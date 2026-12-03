
using System.ComponentModel.DataAnnotations;

namespace AutoCare_AD02.Models
{
    public class Vehiculo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La placa es obligatoria")]
        [StringLength(10)]
        public string Placa { get; set; } = string.Empty;

        [Required(ErrorMessage = "La marca es obligatoria")]
        [StringLength(50)]
        public string Marca { get; set; } = string.Empty;

        [Required(ErrorMessage = "El modelo es obligatorio")]
        [StringLength(50)]
        public string Modelo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El año es obligatorio")]
        [Range(1950, 2099, ErrorMessage = "Año no válido")]
        public int Anio { get; set; }

        [Range(0, int.MaxValue,
            ErrorMessage = "El kilometraje no puede ser negativo")]
        public int Kilometraje { get; set; }

        // Color del vehículo
        [StringLength(30, ErrorMessage = "El color no puede superar los 30 caracteres.")]
        public string? Color { get; set; }
    }
}
