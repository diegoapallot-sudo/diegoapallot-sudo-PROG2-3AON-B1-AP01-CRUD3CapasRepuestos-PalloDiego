
using System.ComponentModel.DataAnnotations;

namespace AP01_RepuestosAutomotrices.Models
{
    public class Repuesto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El código es obligatorio.")]
        [StringLength(20)]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Seleccione una categoría.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría válida.")]
        public int IdCategoria { get; set; }

        [Required(ErrorMessage = "La marca es obligatoria.")]
        [StringLength(80)]
        public string Marca { get; set; } = string.Empty;

        [Required(ErrorMessage = "El precio es obligatorio.")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "El stock es obligatorio.")]
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        public bool Estado { get; set; } = true;

        [StringLength(250)]
        public string? Descripcion { get; set; }

        public string? NombreCategoria { get; set; }
    }
}
