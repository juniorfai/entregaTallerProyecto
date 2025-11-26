using CalculadoraPropinas.Models;
using CalculadoraPropinas.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CalculadoraPropinas.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICalculadoraService _calculadoraService;

        public HomeController(ICalculadoraService calculadoraService)
        {
            _calculadoraService = calculadoraService;
        }

        public IActionResult Index()
        {
            var model = new CalculadoraPropina();
            return View(model);
        }

        [HttpPost]
        public IActionResult Calcular(CalculadoraPropina model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var resultado = _calculadoraService.CalcularPropina(
                        model.MontoCuenta,
                        model.PorcentajePropina,
                        model.NumeroPersonas
                    );

                    // Actualizar el modelo con los resultados
                    model.Propina = resultado.Propina;
                    model.TotalConPropina = resultado.TotalConPropina;
                    model.TotalPorPersona = resultado.TotalPorPersona;
                }
                catch (ArgumentException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            return View("Index", model);
        }

        [HttpPost]
        public IActionResult CalcularConPorcentaje(decimal montoCuenta, decimal porcentajePropina, int numeroPersonas)
        {
            var model = new CalculadoraPropina
            {
                MontoCuenta = montoCuenta,
                PorcentajePropina = porcentajePropina,
                NumeroPersonas = numeroPersonas
            };

            return Calcular(model);
        }
    }
}
