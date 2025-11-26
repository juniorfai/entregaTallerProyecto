using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PlataformaEncuestas.Models // Asegúrate de usar tu namespace actual
{
    public class Encuesta
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [Display(Name = "Título de la Encuesta")]
        public string Titulo { get; set; }

        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        // Propiedad de navegación (no usamos EF, es solo conceptual)
        public List<Pregunta> Preguntas { get; set; }
    }
}