using TallerEntrega.Models;

namespace TallerEntrega.Services
{
    public interface ITareasService
    {
        List<Tarea> ObtenerTodas();
        void AgregarTarea(Tarea tarea);
        void EliminarTarea(int id);
        void MarcarComoCompletada(int id);
        Tarea ObtenerTareaPorId(int id);
    }
}
