using PlataformaEncuestas.Models;
using System.Collections.Generic;
using System.Linq;

namespace PlataformaEncuestas.Models
{
    public static class DatosEncuestas
    {
        public static List<Encuesta> Encuestas = new List<Encuesta>();
        public static List<Pregunta> Preguntas = new List<Pregunta>();
        public static List<OpcionRespuesta> Opciones = new List<OpcionRespuesta>();
        public static List<RespuestaUsuario> Respuestas = new List<RespuestaUsuario>();

        static DatosEncuestas()
        {
            // Inicializar con una encuesta de ejemplo
            if (!Encuestas.Any())
            {
                var e1 = new Encuesta { Id = 1, Titulo = "Preferencias de Desarrollo", Descripcion = "Encuesta sobre tecnologías favoritas." };
                Encuestas.Add(e1);

                var p1 = new Pregunta { Id = 1, EncuestaId = 1, Texto = "¿Cuál es tu lenguaje de programación favorito?", Tipo = 1 };
                Preguntas.Add(p1);
                Opciones.Add(new OpcionRespuesta { Id = 1, PreguntaId = 1, Texto = "C#" });
                Opciones.Add(new OpcionRespuesta { Id = 2, PreguntaId = 1, Texto = "Python" });
                Opciones.Add(new OpcionRespuesta { Id = 3, PreguntaId = 1, Texto = "JavaScript" });

                var p2 = new Pregunta { Id = 2, EncuestaId = 1, Texto = "¿Qué frameworks web has usado?", Tipo = 2 };
                Preguntas.Add(p2);
                Opciones.Add(new OpcionRespuesta { Id = 4, PreguntaId = 2, Texto = "React" });
                Opciones.Add(new OpcionRespuesta { Id = 5, PreguntaId = 2, Texto = "Angular" });
                Opciones.Add(new OpcionRespuesta { Id = 6, PreguntaId = 2, Texto = "Vue" });

                // Simular algunas respuestas
                Respuestas.Add(new RespuestaUsuario { OpcionId = 1, EncuestaId = 1, PreguntaId = 1 });
                Respuestas.Add(new RespuestaUsuario { OpcionId = 1, EncuestaId = 1, PreguntaId = 1 });
                Respuestas.Add(new RespuestaUsuario { OpcionId = 2, EncuestaId = 1, PreguntaId = 1 });
                Respuestas.Add(new RespuestaUsuario { OpcionId = 4, EncuestaId = 1, PreguntaId = 2 });
                Respuestas.Add(new RespuestaUsuario { OpcionId = 5, EncuestaId = 1, PreguntaId = 2 });
            }
        }

        public static int ObtenerNuevoEncuestaId() => Encuestas.Any() ? Encuestas.Max(e => e.Id) + 1 : 1;
        public static int ObtenerNuevoPreguntaId() => Preguntas.Any() ? Preguntas.Max(p => p.Id) + 1 : 1;
        public static int ObtenerNuevoOpcionId() => Opciones.Any() ? Opciones.Max(o => o.Id) + 1 : 1;

        public static void AgregarEncuesta(Encuesta nuevaEncuesta)
        {
            nuevaEncuesta.Id = ObtenerNuevoEncuestaId();
            Encuestas.Add(nuevaEncuesta);
        }
    }

    // Modelo simple para guardar las respuestas de los usuarios
    public class RespuestaUsuario
    {
        public int EncuestaId { get; set; }
        public int PreguntaId { get; set; }
        public int OpcionId { get; set; }
        public DateTime FechaRespuesta { get; set; } = DateTime.Now;
    }
}
