using System.ComponentModel.DataAnnotations;

namespace PlataformaEncuestas.Models
{
    public class OpcionRespuesta
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El texto de la opción es obligatorio.")]
        [Display(Name = "Texto de la Opción")]
        public string Texto { get; set; }

        public int PreguntaId { get; set; } // Clave foránea
    }
}
