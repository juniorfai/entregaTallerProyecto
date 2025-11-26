using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PlataformaEncuestas.Models
{
    // Usaremos esta clase solo para el formulario de creación
    public class EncuestaCreacionViewModel
    {
        // Campos principales de la encuesta
        [Required(ErrorMessage = "El título es obligatorio.")]
        public string Titulo { get; set; }
        public string Descripcion { get; set; }

        // Las preguntas que contendrá la encuesta
        public List<PreguntaCreacionViewModel> Preguntas { get; set; } = new List<PreguntaCreacionViewModel>();
    }

    public class PreguntaCreacionViewModel
    {
        [Required(ErrorMessage = "La pregunta es obligatoria.")]
        public string Texto { get; set; }

        // Asumiremos Tipo = 1 (Radio Button) para simplificar la creación.
        public int Tipo { get; set; } = 1;

        // Las opciones de respuesta para esta pregunta
        public List<OpcionCreacionViewModel> Opciones { get; set; } = new List<OpcionCreacionViewModel>();
    }

    public class OpcionCreacionViewModel
    {
        [Required(ErrorMessage = "La opción es obligatoria.")]
        public string Texto { get; set; }
    }
}
