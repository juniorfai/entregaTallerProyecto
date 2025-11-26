using GestorGastos.Models;

namespace GestorGastos.Services
{
    public interface IGastoService
    {
        void AgregarGasto(Gasto gasto);
        void EliminarGasto(int id);
        void ActualizarGasto(Gasto gasto);
        Gasto ObtenerGastoPorId(int id);
        List<Gasto> ObtenerTodosLosGastos();
        List<Gasto> ObtenerGastosDelMes(int año, int mes);
        ResumenMensual ObtenerResumenMensual(int año, int mes);
        Dictionary<string, decimal> ObtenerTotalPorCategoria(int año, int mes);
    }
}
