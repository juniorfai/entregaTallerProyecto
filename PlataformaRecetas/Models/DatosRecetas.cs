using PlataformaRecetas.Models;
using System.Collections.Generic;
using System.Linq;

namespace PlataformaRecetas.Models
{
    public static class DatosRecetas
    {
        // Almacenamiento de Categorías
        public static List<CategoriaReceta> Categorias = new List<CategoriaReceta>
        {
            new CategoriaReceta { Id = 1, Nombre = "Desayunos" },
            new CategoriaReceta { Id = 2, Nombre = "Platos Fuertes" },
            new CategoriaReceta { Id = 3, Nombre = "Postres" },
            new CategoriaReceta { Id = 4, Nombre = "Bebidas" }
        };

        // Almacenamiento de Recetas (con datos iniciales)
        public static List<Receta> Recetas = new List<Receta>
        {
            new Receta {
                Id = 1,
                Titulo = "Omelette Clásico",
                Ingredientes = "2 huevos, 1 cda. mantequilla, sal, pimienta.",
                Instrucciones = "Batir huevos. Derretir mantequilla. Cocinar a fuego lento.",
                TiempoPreparacionMinutos = 10,
                CategoriaId = 1
            },
            new Receta {
                Id = 2,
                Titulo = "Lasaña Boloñesa",
                Ingredientes = "Pasta de lasaña, carne molida, salsa de tomate, queso mozzarella.",
                Instrucciones = "Armar las capas y hornear a 180°C por 40 minutos.",
                TiempoPreparacionMinutos = 80,
                CategoriaId = 2
            },
            new Receta {
                Id = 3,
                Titulo = "Mousse de Chocolate",
                Ingredientes = "Chocolate negro, crema de leche, azúcar.",
                Instrucciones = "Derretir chocolate e incorporar crema batida. Refrigerar 4 horas.",
                TiempoPreparacionMinutos = 30,
                CategoriaId = 3
            }
        };

        public static int ObtenerNuevoRecetaId()
        {
            return Recetas.Any() ? Recetas.Max(e => e.Id) + 1 : 1;
        }

        public static void AgregarReceta(Receta nuevaReceta)
        {
            nuevaReceta.Id = ObtenerNuevoRecetaId();
            Recetas.Add(nuevaReceta);
        }

        public static void ActualizarReceta(Receta recetaEditada)
        {
            var recetaOriginal = Recetas.FirstOrDefault(r => r.Id == recetaEditada.Id);
            if (recetaOriginal != null)
            {
                recetaOriginal.Titulo = recetaEditada.Titulo;
                recetaOriginal.Ingredientes = recetaEditada.Ingredientes;
                recetaOriginal.Instrucciones = recetaEditada.Instrucciones;
                recetaOriginal.TiempoPreparacionMinutos = recetaEditada.TiempoPreparacionMinutos;
                recetaOriginal.CategoriaId = recetaEditada.CategoriaId;
            }
        }

        public static void EliminarReceta(int id)
        {
            var receta = Recetas.FirstOrDefault(r => r.Id == id);
            if (receta != null)
            {
                Recetas.Remove(receta);
            }
        }
    }
}
