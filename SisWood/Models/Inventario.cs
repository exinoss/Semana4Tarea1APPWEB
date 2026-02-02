using System.ComponentModel.DataAnnotations;

namespace SisWood.Models
{
    public class Inventario
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El producto es requerido")]
        [Display(Name = "Producto")]
        public int ProductoId { get; set; }

        [Required(ErrorMessage = "La cantidad es requerida")]
        [Range(0, int.MaxValue, ErrorMessage = "La cantidad no puede ser negativa")]
        public int Cantidad { get; set; }

        [Required(ErrorMessage = "La ubicación es requerida")]
        [StringLength(100)]
        [Display(Name = "Ubicación")]
        public string Ubicacion { get; set; } = string.Empty;

        [Display(Name = "Fecha de Actualización")]
        [DataType(DataType.Date)]
        public DateTime FechaActualizacion { get; set; } = DateTime.Now;

        [StringLength(500)]
        public string? Observaciones { get; set; }

        // Navigation
        public virtual Producto? Producto { get; set; }
    }
}
