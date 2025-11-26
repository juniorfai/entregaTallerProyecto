using System;
using System.ComponentModel.DataAnnotations;

namespace CalendarioEventos.Models // Asegúrate de usar el namespace de tu proyecto
{
    public class Evento
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Título del Evento")]
        public string Titulo { get; set; }

        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Required]
        [Display(Name = "Fecha y Hora")]
        [DataType(DataType.DateTime)]
        public DateTime FechaHora { get; set; }

        [Display(Name = "Requiere Recordatorio")]
        public bool RequiereRecordatorio { get; set; } = false;
    }
}
