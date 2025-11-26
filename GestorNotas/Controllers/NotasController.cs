using Microsoft.AspNetCore.Mvc;
using GestorNotas.Models;
using System.Linq;

namespace GestorNotas.Controllers
{
    public class NotasController : Controller
    {
        // 1. GET: /Notas/Index (Listar Notas)
        public IActionResult Index()
        {
            // Cargar todas las notas ordenadas por fecha de creación descendente
            var notas = DatosFicticios.Notas.OrderByDescending(n => n.FechaCreacion).ToList();

            // Usamos un tipo anónimo para combinar la Nota con el Nombre de su Categoría
            var notasConCategorias = notas.Select(n => new
            {
                Nota = n,
                CategoriaNombre = DatosFicticios.Categorias
                                    .FirstOrDefault(c => c.Id == n.CategoriaId)?.Nombre ?? "Sin Categoría"
            }).ToList();

            ViewBag.Categorias = DatosFicticios.Categorias;

            return View(notasConCategorias);
        }

        // 2. GET: /Notas/Crear (Muestra el formulario para crear una nota)
        public IActionResult Crear()
        {
            // Pasar la lista de categorías a la vista usando ViewBag
            ViewBag.Categorias = DatosFicticios.Categorias;
            return View();
        }

        // 3. POST: /Notas/Crear (Procesa el envío del formulario)
        [HttpPost]
        public IActionResult Crear(Nota nota)
        {
            // Comprobación de la validación básica del modelo (ej: si se requieren campos)
            if (ModelState.IsValid)
            {
                DatosFicticios.AgregarNota(nota); // Agrega la nota a la lista estática
                return RedirectToAction(nameof(Index)); // Redirige al listado
            }

            // Si hay errores, volvemos a pasar las categorías y mostramos la vista con el error
            ViewBag.Categorias = DatosFicticios.Categorias;
            return View(nota);
        }

        // 4. GET: /Notas/Editar/{id} (Muestra el formulario para editar una nota existente)
        public IActionResult Editar(int id)
        {
            // 1. Lógica del Modelo: Buscar la nota por su Id
            var nota = DatosFicticios.Notas.FirstOrDefault(n => n.Id == id);

            if (nota == null)
            {
                return NotFound(); // Retorna un error 404 si la nota no existe
            }

            // 2. Pasar datos necesarios a la Vista:
            ViewBag.Categorias = DatosFicticios.Categorias;
            return View(nota);
        }

        // 5. POST: /Notas/Editar/{id} (Procesa los cambios del formulario)
        [HttpPost]
        public IActionResult Editar(Nota notaEditada)
        {
            if (ModelState.IsValid)
            {
                // 1. Lógica del Modelo: Buscar y actualizar la nota
                var notaOriginal = DatosFicticios.Notas.FirstOrDefault(n => n.Id == notaEditada.Id);

                if (notaOriginal != null)
                {
                    // Actualizar solo los campos que pueden ser modificados
                    notaOriginal.Titulo = notaEditada.Titulo;
                    notaOriginal.Contenido = notaEditada.Contenido;
                    notaOriginal.CategoriaId = notaEditada.CategoriaId;

                    // Redirige al listado después de guardar
                    return RedirectToAction(nameof(Index));
                }
                return NotFound();
            }

            // Si la validación falla, recarga las categorías y vuelve a mostrar el formulario
            ViewBag.Categorias = DatosFicticios.Categorias;
            return View(notaEditada);
        }

        // 6. GET: /Notas/Eliminar/{id} (Muestra la pantalla de confirmación)
public IActionResult Eliminar(int id)
{
    // 1. Lógica del Modelo: Buscar la nota por su Id
    var nota = DatosFicticios.Notas.FirstOrDefault(n => n.Id == id);
    
    if (nota == null)
    {
        return NotFound();
    }
    
    // Usamos un ViewBag para obtener el nombre de la categoría para la confirmación
    ViewBag.CategoriaNombre = DatosFicticios.Categorias
                                .FirstOrDefault(c => c.Id == nota.CategoriaId)?.Nombre ?? "Sin Categoría";

    return View(nota);
}

// 7. POST: /Notas/EliminarConfirmado/{id} (Ejecuta la eliminación)
// Usamos [ActionName("Eliminar")] para que el formulario POST apunte a /Notas/Eliminar
[HttpPost, ActionName("Eliminar")]
[ValidateAntiForgeryToken] // Recomendado para evitar ataques CSRF en POSTs
public IActionResult EliminarConfirmado(int id)
{
    // 1. Lógica del Modelo: Buscar y eliminar la nota
    var nota = DatosFicticios.Notas.FirstOrDefault(n => n.Id == id);
    
    if (nota != null)
    {
        DatosFicticios.Notas.Remove(nota);
    }
    
    return RedirectToAction(nameof(Index)); // Redirige al listado después de eliminar
}
    }
}
