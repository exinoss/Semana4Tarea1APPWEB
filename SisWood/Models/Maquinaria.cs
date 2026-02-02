using System.ComponentModel.DataAnnotations;

namespace SisWood.Models
{
    public class Maquinaria
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100)]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La marca es requerida")]
        [StringLength(50)]
        public string Marca { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Modelo { get; set; }

        [Display(Name = "Fecha de Adquisición")]
        [DataType(DataType.Date)]
        public DateTime FechaAdquisicion { get; set; }

        [Required(ErrorMessage = "El estado es requerido")]
        [StringLength(50)]
        public string Estado { get; set; } = "Operativo";
    }
}
