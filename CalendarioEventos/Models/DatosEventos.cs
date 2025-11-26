using CalendarioEventos.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CalendarioEventos.Models
{
    // Clase estática para simular la base de datos de Eventos
    public static class DatosEventos
    {
        public static List<Evento> Eventos = new List<Evento>
        {
            // Evento inicial para probar el listado
            new Evento {
                Id = 1,
                Titulo = "Reunión de Diseño UX",
                Descripcion = "Revisar los nuevos mockups de la aplicación.",
                FechaHora = DateTime.Now.AddDays(2).AddHours(10), // En dos días a las 10:00
                RequiereRecordatorio = true
            },
            new Evento {
                Id = 2,
                Titulo = "Entrega del Proyecto Final",
                Descripcion = "Subir los archivos finales al repositorio.",
                FechaHora = DateTime.Now.AddDays(7).AddHours(14), // En una semana
                RequiereRecordatorio = false
            }
        };

        public static int ObtenerNuevoEventoId()
        {
            return Eventos.Any() ? Eventos.Max(e => e.Id) + 1 : 1;
        }

        public static void AgregarEvento(Evento nuevoEvento)
        {
            nuevoEvento.Id = ObtenerNuevoEventoId();
            Eventos.Add(nuevoEvento);
        }

        public static void ActualizarEvento(Evento eventoEditado)
        {
            var eventoOriginal = Eventos.FirstOrDefault(e => e.Id == eventoEditado.Id);
            if (eventoOriginal != null)
            {
                eventoOriginal.Titulo = eventoEditado.Titulo;
                eventoOriginal.Descripcion = eventoEditado.Descripcion;
                eventoOriginal.FechaHora = eventoEditado.FechaHora;
                eventoOriginal.RequiereRecordatorio = eventoEditado.RequiereRecordatorio;
            }
        }

        public static void EliminarEvento(int id)
        {
            var evento = Eventos.FirstOrDefault(e => e.Id == id);
            if (evento != null)
            {
                Eventos.Remove(evento);
            }
        }
    }
}