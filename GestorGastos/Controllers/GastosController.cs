using GestorGastos.Models;
using GestorGastos.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestorGastos.Controllers
{
    public class GastosController : Controller
    {
        private readonly IGastoService _gastoService;

        public GastosController(IGastoService gastoService)
        {
            _gastoService = gastoService;
        }

        // GET: Gastos/Crear
        public IActionResult Crear()
        {
            // Crear una nueva instancia del modelo
            var model = new Gasto();
            return View(model);
        }

        // POST: Gastos/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Gasto gasto)
        {
            if (ModelState.IsValid)
            {
                _gastoService.AgregarGasto(gasto);
                TempData["SuccessMessage"] = "Gasto agregado correctamente";
                return RedirectToAction(nameof(Index));
            }

            // Si hay errores de validación, retornar la vista con el modelo
            return View(gasto);
        }

        // GET: Gastos/Editar/5
        public IActionResult Editar(int id)
        {
            var gasto = _gastoService.ObtenerGastoPorId(id);
            if (gasto == null)
            {
                return NotFound();
            }
            return View(gasto);
        }

        // POST: Gastos/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(int id, Gasto gasto)
        {
            if (id != gasto.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _gastoService.ActualizarGasto(gasto);
                TempData["SuccessMessage"] = "Gasto actualizado correctamente";
                return RedirectToAction(nameof(Index));
            }

            return View(gasto);
        }

        // GET: Gastos
        public IActionResult Index()
        {
            var gastos = _gastoService.ObtenerTodosLosGastos();
            return View(gastos);
        }

        // POST: Gastos/Eliminar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            var gasto = _gastoService.ObtenerGastoPorId(id);
            if (gasto == null)
            {
                return NotFound();
            }

            _gastoService.EliminarGasto(id);
            TempData["SuccessMessage"] = "Gasto eliminado correctamente";
            return RedirectToAction(nameof(Index));
        }

        // GET: Gastos/Resumen
        public IActionResult Resumen(int? año, int? mes)
        {
            var fechaActual = DateTime.Today;
            var añoSeleccionado = año ?? fechaActual.Year;
            var mesSeleccionado = mes ?? fechaActual.Month;

            var resumen = _gastoService.ObtenerResumenMensual(añoSeleccionado, mesSeleccionado);

            ViewBag.AñoSeleccionado = añoSeleccionado;
            ViewBag.MesSeleccionado = mesSeleccionado;
            ViewBag.Meses = Enumerable.Range(1, 12).Select(m => new { Valor = m, Nombre = new DateTime(añoSeleccionado, m, 1).ToString("MMMM") });
            ViewBag.Años = Enumerable.Range(DateTime.Today.Year - 5, 10); // Últimos 5 años y próximos 5

            return View(resumen);
        }
    }
}
