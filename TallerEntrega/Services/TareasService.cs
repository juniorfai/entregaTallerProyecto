using TallerEntrega.Models;

namespace TallerEntrega.Services
{
    public class TareasService : ITareasService
    {
        private static List<Tarea> _tareas = new List<Tarea>();
        private static int _contadorId = 1;

        public List<Tarea> ObtenerTodas()
        {
            return _tareas.OrderBy(t => t.FechaCreacion).ToList();
        }

        public void AgregarTarea(Tarea tarea)
        {
            tarea.Id = _contadorId++;
            _tareas.Add(tarea);
        }

        public void EliminarTarea(int id)
        {
            var tarea = _tareas.FirstOrDefault(t => t.Id == id);
            if (tarea != null)
            {
                _tareas.Remove(tarea);
            }
        }

        public void MarcarComoCompletada(int id)
        {
            var tarea = _tareas.FirstOrDefault(t => t.Id == id);
            if (tarea != null)
            {
                tarea.Completada = !tarea.Completada;
            }
        }

        public Tarea ObtenerTareaPorId(int id)
        {
            return _tareas.FirstOrDefault(t => t.Id == id);
        }
    }
}
