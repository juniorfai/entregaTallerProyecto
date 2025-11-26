using Microsoft.AspNetCore.Mvc;
using TallerEntrega.Models;
using TallerEntrega.Services;

namespace TallerEntrega.Controllers
{

    public class TareasController : Controller
    {
        private readonly ITareasService _tareaService;

        public TareasController(ITareasService tareaService)
        {
            _tareaService = tareaService;
        }

        public IActionResult Index()
        {
            var tareas = _tareaService.ObtenerTodas();
            return View(tareas);
        }

        [HttpPost]
        public IActionResult AgregarTarea(string descripcion)
        {
            if (!string.IsNullOrWhiteSpace(descripcion))
            {
                var nuevaTarea = new Tarea
                {
                    Descripcion = descripcion.Trim()
                };

                _tareaService.AgregarTarea(nuevaTarea);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult EliminarTarea(int id)
        {
            _tareaService.EliminarTarea(id);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult MarcarComoCompletada(int id)
        {
            _tareaService.MarcarComoCompletada(id);
            return RedirectToAction("Index");
        }
    }
}
