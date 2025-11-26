using Microsoft.AspNetCore.Mvc;
using SistemaReservasMVC.Services;

namespace SistemaReservasMVC.Controllers
{
    public class ReservasController : Controller
    {
        private readonly ReservaService _service;

        public ReservasController(ReservaService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var servicios = _service.GetServicios();
            return View(servicios);
        }

        public IActionResult Disponibilidad(int id)
        {
            var servicio = _service.GetServicio(id);
            var fechas = _service.GetDisponibilidad(id);

            ViewBag.Servicio = servicio;
            return View(fechas);
        }

        public IActionResult Crear(int id, DateTime fecha)
        {
            ViewBag.ServicioId = id;
            ViewBag.Fecha = fecha;
            return View();
        }

        [HttpPost]
        public IActionResult Crear(string nombreUsuario, int servicioId, DateTime fecha)
        {
            var resultado = _service.CrearReserva(nombreUsuario, servicioId, fecha);

            if (resultado == null)
                return Content("La fecha ya no está disponible.");

            return RedirectToAction("Confirmacion", new { id = resultado.Id });
        }

        public IActionResult Confirmacion(int id)
        {
            var reserva = _service.GetReservas().First(x => x.Id == id);
            var servicio = _service.GetServicio(reserva.ServicioId);

            ViewBag.Servicio = servicio;
            return View(reserva);
        }
    }
}
