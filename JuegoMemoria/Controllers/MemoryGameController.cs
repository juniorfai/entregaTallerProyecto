using Microsoft.AspNetCore.Mvc;

namespace JuegoMemoria.Controllers 
{
    public class MemoryGameController : Controller
    {
        // GET: /MemoryGame/Index (Página principal del juego)
        public IActionResult Index()
        {
            return View();
        }
    }
}
