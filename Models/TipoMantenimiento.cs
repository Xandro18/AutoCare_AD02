
using System.ComponentModel.DataAnnotations;

namespace AutoCare_AD02.Models
{
    public class TipoMantenimiento
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Descripcion { get; set; }
    }
}
