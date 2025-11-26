using System.Collections.Generic;

namespace PlataformaEncuestas.Models
{
    public class RespuestaViewModel
    {
        public int EncuestaId { get; set; }

        // Diccionario: Key=PreguntaId, Value=Lista de OpcionIds seleccionados
        public Dictionary<int, List<int>> RespuestasPorPregunta { get; set; }
    }
}
