using System;

namespace GestorNotas.Models
{
    public class Nota
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Contenido { get; set; }
        public DateTime FechaCreacion { get; set; }

        // Clave foránea para la relación con Categoria
        public int CategoriaId { get; set; }
    }
}
