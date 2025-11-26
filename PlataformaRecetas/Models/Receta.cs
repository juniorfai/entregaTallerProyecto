using System;
using System.ComponentModel.DataAnnotations;

namespace PlataformaRecetas.Models
{
    public class Receta
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [Display(Name = "Título de la Receta")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "La lista de ingredientes es obligatoria.")]
        public string Ingredientes { get; set; } // Lista separada por comas o saltos de línea

        [Required(ErrorMessage = "Las instrucciones son obligatorias.")]
        [Display(Name = "Instrucciones de Preparación")]
        public string Instrucciones { get; set; }

        [Required]
        [Range(1, 1000, ErrorMessage = "El tiempo de preparación debe ser mayor a 0.")]
        [Display(Name = "Tiempo (minutos)")]
        public int TiempoPreparacionMinutos { get; set; }

        // Clave foránea para la relación con Categoría
        [Required(ErrorMessage = "Debe seleccionar una categoría.")]
        [Display(Name = "Categoría")]
        public int CategoriaId { get; set; }
    }
}