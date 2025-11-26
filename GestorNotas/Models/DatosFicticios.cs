using System.Collections.Generic;
using System.Linq;
using System; // Para usar DateTime.Now si es necesario inicializar

namespace GestorNotas.Models
{
    // Clase estática para simular la base de datos
    public static class DatosFicticios
    {
        // Almacenamiento estático de Categorías
        public static List<Categoria> Categorias = new List<Categoria>
        {
            new Categoria { Id = 1, Nombre = "Personal" },
            new Categoria { Id = 2, Nombre = "Trabajo" },
            new Categoria { Id = 3, Nombre = "Estudios" }
        };

        // Almacenamiento estático de Notas (inicialmente vacía)
        public static List<Nota> Notas = new List<Nota>();

        // Lógica para obtener el próximo ID para una nueva nota
        public static int ObtenerNuevoNotaId()
        {
            // Busca el ID máximo existente y le suma 1. Si no hay notas, empieza en 1.
            return Notas.Any() ? Notas.Max(n => n.Id) + 1 : 1;
        }

        // Método para agregar una nueva nota
        public static void AgregarNota(Nota nuevaNota)
        {
            nuevaNota.Id = ObtenerNuevoNotaId();
            nuevaNota.FechaCreacion = DateTime.Now; // Asegurar que la fecha se establezca
            Notas.Add(nuevaNota);
        }
    }
}
