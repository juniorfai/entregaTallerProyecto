using Microsoft.AspNetCore.Mvc;

namespace Cronometro.Controllers // Asegúrate de usar tu namespace
{
    public class StopwatchController : Controller
    {
        // GET: /Stopwatch/Index (Página principal del cronómetro)
        public IActionResult Index()
        {
            return View();
        }
    }
}
