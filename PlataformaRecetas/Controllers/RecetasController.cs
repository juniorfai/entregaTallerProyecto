using Microsoft.AspNetCore.Mvc;
using PlataformaRecetas.Models;
using System.Collections.Generic;
using System.Linq;

namespace PlataformaRecetas.Controllers
{
    public class RecetasController : Controller
    {
        // 1. GET: /Recetas/Index (Listar, Buscar y Filtrar)
        public IActionResult Index(string query, int? categoriaId)
        {
            IEnumerable<Receta> recetas = DatosRecetas.Recetas;

            // --- Filtrado por Categoría ---
            if (categoriaId.HasValue && categoriaId.Value > 0)
            {
                recetas = recetas.Where(r => r.CategoriaId == categoriaId.Value);
                ViewBag.CategoriaSeleccionada = categoriaId.Value;
            }

            // --- Búsqueda por Texto (Título o Ingredientes) ---
            if (!string.IsNullOrEmpty(query))
            {
                string term = query.ToLower();
                recetas = recetas.Where(r => r.Titulo.ToLower().Contains(term) ||
                                             r.Ingredientes.ToLower().Contains(term));
                ViewBag.Query = query;
            }

            // Mapear recetas con nombres de categoría para la vista
            var modeloVista = recetas.Select(r => new RecetaViewModel
            {
                Receta = r,
                CategoriaNombre = DatosRecetas.Categorias
                        .FirstOrDefault(c => c.Id == r.CategoriaId)?.Nombre ?? "N/A"
            }).ToList();

            ViewBag.Categorias = DatosRecetas.Categorias;

            return View(modeloVista);
        }

        // 2. GET: /Recetas/Detalle/{id} (FUNCIONALIDAD EXTRA: Para ver el detalle completo)
        public IActionResult Detalle(int id)
        {
            var receta = DatosRecetas.Recetas.FirstOrDefault(r => r.Id == id);
            if (receta == null) return NotFound();

            var categoria = DatosRecetas.Categorias.FirstOrDefault(c => c.Id == receta.CategoriaId);
            ViewBag.CategoriaNombre = categoria?.Nombre ?? "Sin Categoría";

            // Convertir la cadena de ingredientes en una lista (si están separados por salto de línea)
            ViewBag.IngredientesLista = receta.Ingredientes.Split(new[] { '\r', '\n', ';' }, System.StringSplitOptions.RemoveEmptyEntries).ToList();

            return View(receta);
        }

        // --- Acciones CRUD de Creación ---
        public IActionResult Crear()
        {
            ViewBag.Categorias = DatosRecetas.Categorias;
            return View();
        }

        [HttpPost]
        public IActionResult Crear(Receta nuevaReceta)
        {
            if (ModelState.IsValid)
            {
                DatosRecetas.AgregarReceta(nuevaReceta);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categorias = DatosRecetas.Categorias;
            return View(nuevaReceta);
        }

        // --- Acciones CRUD de Edición ---
        public IActionResult Editar(int id)
        {
            var receta = DatosRecetas.Recetas.FirstOrDefault(r => r.Id == id);
            if (receta == null) return NotFound();
            ViewBag.Categorias = DatosRecetas.Categorias;
            return View(receta);
        }

        [HttpPost]
        public IActionResult Editar(Receta recetaEditada)
        {
            if (ModelState.IsValid)
            {
                DatosRecetas.ActualizarReceta(recetaEditada);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categorias = DatosRecetas.Categorias;
            return View(recetaEditada);
        }

        // --- Acciones CRUD de Eliminación ---
        public IActionResult Eliminar(int id)
        {
            var receta = DatosRecetas.Recetas.FirstOrDefault(r => r.Id == id);
            if (receta == null) return NotFound();
            return View(receta);
        }

        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarConfirmado(int id)
        {
            DatosRecetas.EliminarReceta(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
