using System.ComponentModel.DataAnnotations;

namespace GestorGastos.Models
{
    public class Gasto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La descripción es requerida")]
        [StringLength(100, ErrorMessage = "La descripción no puede exceder 100 caracteres")]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El monto es requerido")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a 0")]
        public decimal Monto { get; set; }

        [Required(ErrorMessage = "La categoría es requerida")]
        public string Categoria { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha es requerida")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; } = DateTime.Today;

        public string Notas { get; set; } = string.Empty;
    }

    public static class Categorias
    {
        public static readonly Dictionary<string, string> Todas = new()
        {
            { "Alimentación", "primary" },
            { "Transporte", "secondary" },
            { "Vivienda", "success" },
            { "Entretenimiento", "info" },
            { "Salud", "warning" },
            { "Educación", "danger" },
            { "Ropa", "dark" },
            { "Tecnología", "primary" },
            { "Servicios", "secondary" },
            { "Otros", "light" }
        };
    }
}