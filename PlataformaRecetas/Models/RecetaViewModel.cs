using PlataformaRecetas.Models;
using System;

namespace PlataformaRecetas.Models // Asegúrate que el namespace sea el correcto
{
    // Clase para agrupar la Receta y el nombre de su Categoría
    public class RecetaViewModel
    {
        public Receta Receta { get; set; }
        public string CategoriaNombre { get; set; }
    }
}