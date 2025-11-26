using Microsoft.AspNetCore.Mvc;
using PlataformaEncuestas.Models;
using System.Collections.Generic;
using System.Linq;

namespace PlataformaEncuestas.Controllers
{
    public class EncuestasController : Controller
    {
        // 1. GET: /Encuestas/Index (Listado)
        public IActionResult Index()
        {
            var modelo = DatosEncuestas.Encuestas;
            return View(modelo);
        }

        // 2. GET: /Encuestas/Crear
        public IActionResult Crear()
        {
            // 🛑 Crear una instancia del ViewModel para evitar la excepción nula en la vista 🛑
            var modeloInicial = new EncuestaCreacionViewModel();

            // La vista usará el código Razor para pre-inicializar las listas de preguntas
            // basándose en este objeto vacío.
            return View(modeloInicial);
        }

        // 3. POST: /Encuestas/Crear
        // 🛑 El método ahora recibe el ViewModel complejo 🛑
        [HttpPost]
        public IActionResult Crear(EncuestaCreacionViewModel modelo)
        {
            // Nota: El modelo de validación es estricto. Si dejas un campo de pregunta o opción en blanco, 
            // fallará. Si quieres que sean opcionales, debes eliminar la anotación [Required] en el ViewModel.
            if (ModelState.IsValid)
            {
                // 1. Guardar la Encuesta principal
                var nuevaEncuesta = new Encuesta
                {
                    Id = DatosEncuestas.ObtenerNuevoEncuestaId(),
                    Titulo = modelo.Titulo,
                    Descripcion = modelo.Descripcion
                };
                DatosEncuestas.Encuestas.Add(nuevaEncuesta);

                // 2. Procesar las Preguntas y Opciones
                foreach (var pViewModel in modelo.Preguntas.Where(p => !string.IsNullOrWhiteSpace(p.Texto)))
                {
                    // Solo procesamos preguntas que tengan texto
                    var nuevaPregunta = new Pregunta
                    {
                        Id = DatosEncuestas.ObtenerNuevoPreguntaId(),
                        EncuestaId = nuevaEncuesta.Id,
                        Texto = pViewModel.Texto,
                        Tipo = pViewModel.Tipo // 1 (Radio Button)
                    };
                    DatosEncuestas.Preguntas.Add(nuevaPregunta);

                    // Procesar las Opciones de la pregunta
                    foreach (var oViewModel in pViewModel.Opciones.Where(o => !string.IsNullOrWhiteSpace(o.Texto)))
                    {
                        // Solo procesamos opciones que tengan texto
                        var nuevaOpcion = new OpcionRespuesta
                        {
                            Id = DatosEncuestas.ObtenerNuevoOpcionId(),
                            PreguntaId = nuevaPregunta.Id,
                            Texto = oViewModel.Texto
                        };
                        DatosEncuestas.Opciones.Add(nuevaOpcion);
                    }
                }

                return RedirectToAction(nameof(Index));
            }

            
            // Aunque si el Model Binding funciona, debería mantener los valores.
            return View(modelo);
        }

        // 4. GET: /Encuestas/Responder/{id} (Mostrar formulario de respuesta)
        public IActionResult Responder(int id)
        {
            var encuesta = DatosEncuestas.Encuestas.FirstOrDefault(e => e.Id == id);
            if (encuesta == null) return NotFound();

            // Cargar preguntas y opciones relacionadas
            encuesta.Preguntas = DatosEncuestas.Preguntas.Where(p => p.EncuestaId == id).ToList();
            foreach (var pregunta in encuesta.Preguntas)
            {
                pregunta.Opciones = DatosEncuestas.Opciones.Where(o => o.PreguntaId == pregunta.Id).ToList();
            }

            return View(encuesta);
        }

        // 5. POST: /Encuestas/GuardarRespuesta
        [HttpPost]
        public IActionResult GuardarRespuesta(RespuestaViewModel modeloRespuesta)
        {
            if (modeloRespuesta.RespuestasPorPregunta != null)
            {
                foreach (var kvp in modeloRespuesta.RespuestasPorPregunta)
                {
                    int preguntaId = kvp.Key;
                    foreach (int opcionId in kvp.Value)
                    {
                        // Guardar cada opción seleccionada como una nueva respuesta
                        DatosEncuestas.Respuestas.Add(new RespuestaUsuario
                        {
                            EncuestaId = modeloRespuesta.EncuestaId,
                            PreguntaId = preguntaId,
                            OpcionId = opcionId,
                        });
                    }
                }
            }

            // Redirigir al informe para ver el impacto
            return RedirectToAction(nameof(Analizar), new { id = modeloRespuesta.EncuestaId });
        }

        // 6. GET: /Encuestas/Analizar/{id} (Generar informes visuales)
        public IActionResult Analizar(int id)
        {
            var encuesta = DatosEncuestas.Encuestas.FirstOrDefault(e => e.Id == id);
            if (encuesta == null) return NotFound();

            var preguntas = DatosEncuestas.Preguntas.Where(p => p.EncuestaId == id).ToList();

            var resultados = preguntas.Select(p => {
                p.Opciones = DatosEncuestas.Opciones.Where(o => o.PreguntaId == p.Id).ToList();

                var totalRespuestas = DatosEncuestas.Respuestas.Count(r => r.PreguntaId == p.Id);

                // Mapear opciones con sus recuentos y porcentajes
                var conteos = p.Opciones.Select(o => new {
                    OpcionTexto = o.Texto,
                    Conteo = DatosEncuestas.Respuestas.Count(r => r.OpcionId == o.Id),
                    Porcentaje = (totalRespuestas > 0) ? (double)DatosEncuestas.Respuestas.Count(r => r.OpcionId == o.Id) / totalRespuestas * 100 : 0
                }).ToList();

                return new { Pregunta = p, Resultados = conteos, TotalRespuestas = totalRespuestas };
            }).ToList();

            ViewBag.Resultados = resultados;
            return View(encuesta);
        }
    }
}
