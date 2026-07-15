using System.ComponentModel.DataAnnotations;

namespace EmpleadosApp.Models
{
    public class Empleado
    {
        public int Id { get; set; }   // clave primaria, EF la maneja sola

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La cédula es obligatoria")]
        [StringLength(13)]
        public string Cedula { get; set; } = string.Empty;

        [StringLength(50)]
        public string Cargo { get; set; } = string.Empty;

        [Range(10000, 500000, ErrorMessage = "Salario fuera de rango")]
        public decimal Salario { get; set; }
    }
}