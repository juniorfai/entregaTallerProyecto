using GeneradorContraseñas.Models;
using GeneradorContraseñas.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GeneradorContraseñas.Controllers
{
    public class HomeController : Controller
    {
        private readonly IGeneradorContraseñasService _generadorService;

        public HomeController(IGeneradorContraseñasService generadorService)
        {
            _generadorService = generadorService;
        }

        public IActionResult Index()
        {
            var model = new ConfiguracionContraseña();
            return View(model);
        }

        [HttpPost]
        public IActionResult Generar(ConfiguracionContraseña model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (!_generadorService.ValidarConfiguracion(model))
                    {
                        ModelState.AddModelError("", "Debe seleccionar al menos un tipo de carácter");
                        return View("Index", model);
                    }

                    var resultado = _generadorService.GenerarContraseña(model);

                    // Actualizar el modelo con los resultados
                    model.ContraseñaGenerada = resultado.Contraseña;
                    model.FuerzaContraseña = resultado.Fuerza;
                    model.MensajeFuerza = resultado.MensajeFuerza;

                    ViewData["CombinacionesPosibles"] = resultado.CombinacionesPosibles;
                    ViewData["TiempoDescifrado"] = resultado.TiempoDescifrado;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error al generar la contraseña: {ex.Message}");
                }
            }

            return View("Index", model);
        }

        [HttpPost]
        public IActionResult GenerarRapido(int longitud = 12)
        {
            var model = new ConfiguracionContraseña
            {
                Longitud = longitud,
                IncluirMayusculas = true,
                IncluirMinusculas = true,
                IncluirNumeros = true,
                IncluirSimbolos = true,
                ExcluirCaracteresAmbiguos = true
            };

            return Generar(model);
        }
    }
}
