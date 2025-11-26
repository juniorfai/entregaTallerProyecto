using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PlataformaEncuestas.Models
{
    public class Pregunta
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El texto de la pregunta es obligatorio.")]
        [Display(Name = "Texto de la Pregunta")]
        public string Texto { get; set; }

        public int EncuestaId { get; set; } // Clave foránea

        // Tipo de pregunta: 1=Selección Múltiple (Radio), 2=Selección Múltiple (Checkbox)
        public int Tipo { get; set; } = 1;

        // Propiedades de navegación
        public List<OpcionRespuesta> Opciones { get; set; }
    }
}
