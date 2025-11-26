using CalendarioEventos.Models; // Asegúrate de usar el namespace correcto
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace CalendarioEventos.Controllers
{
    public class EventosController : Controller
    {
        // 1. GET: /Eventos/Index (Listar Eventos - Ordenado por fecha)
        public IActionResult Index()
        {
            var eventos = DatosEventos.Eventos.OrderBy(e => e.FechaHora).ToList();
            return View(eventos);
        }

        // 2. GET: /Eventos/Crear (Muestra el formulario)
        public IActionResult Crear()
        {
            return View();
        }

        // 3. POST: /Eventos/Crear (Procesa el formulario)
        [HttpPost]
        public IActionResult Crear(Evento nuevoEvento)
        {
            if (ModelState.IsValid)
            {
                DatosEventos.AgregarEvento(nuevoEvento);
                return RedirectToAction(nameof(Index));
            }
            return View(nuevoEvento);
        }

        // 4. GET: /Eventos/Editar/{id}
        public IActionResult Editar(int id)
        {
            var evento = DatosEventos.Eventos.FirstOrDefault(e => e.Id == id);
            if (evento == null) return NotFound();
            return View(evento);
        }

        // 5. POST: /Eventos/Editar
        [HttpPost]
        public IActionResult Editar(Evento eventoEditado)
        {
            if (ModelState.IsValid)
            {
                DatosEventos.ActualizarEvento(eventoEditado);
                return RedirectToAction(nameof(Index));
            }
            return View(eventoEditado);
        }

        // 6. GET: /Eventos/Eliminar/{id} (Confirmación)
        public IActionResult Eliminar(int id)
        {
            var evento = DatosEventos.Eventos.FirstOrDefault(e => e.Id == id);
            if (evento == null) return NotFound();
            return View(evento);
        }

        // 7. POST: /Eventos/Eliminar (Ejecutar)
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarConfirmado(int id)
        {
            DatosEventos.EliminarEvento(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
