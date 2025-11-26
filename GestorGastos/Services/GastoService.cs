using GestorGastos.Models;

namespace GestorGastos.Services
{
    public class GastoService : IGastoService
    {
        private static List<Gasto> _gastos = new List<Gasto>();
        private static int _contadorId = 1;

        public void AgregarGasto(Gasto gasto)
        {
            gasto.Id = _contadorId++;
            _gastos.Add(gasto);
        }

        public void EliminarGasto(int id)
        {
            var gasto = _gastos.FirstOrDefault(g => g.Id == id);
            if (gasto != null)
            {
                _gastos.Remove(gasto);
            }
        }

        public void ActualizarGasto(Gasto gastoActualizado)
        {
            var gastoExistente = _gastos.FirstOrDefault(g => g.Id == gastoActualizado.Id);
            if (gastoExistente != null)
            {
                gastoExistente.Descripcion = gastoActualizado.Descripcion;
                gastoExistente.Monto = gastoActualizado.Monto;
                gastoExistente.Categoria = gastoActualizado.Categoria;
                gastoExistente.Fecha = gastoActualizado.Fecha;
                gastoExistente.Notas = gastoActualizado.Notas;
            }
        }

        public Gasto ObtenerGastoPorId(int id)
        {
            return _gastos.FirstOrDefault(g => g.Id == id);
        }

        public List<Gasto> ObtenerTodosLosGastos()
        {
            return _gastos.OrderByDescending(g => g.Fecha).ThenByDescending(g => g.Id).ToList();
        }

        public List<Gasto> ObtenerGastosDelMes(int año, int mes)
        {
            return _gastos
                .Where(g => g.Fecha.Year == año && g.Fecha.Month == mes)
                .OrderByDescending(g => g.Fecha)
                .ThenByDescending(g => g.Id)
                .ToList();
        }

        public ResumenMensual ObtenerResumenMensual(int año, int mes)
        {
            var gastosDelMes = ObtenerGastosDelMes(año, mes);
            var totalGastos = gastosDelMes.Sum(g => g.Monto);
            var diasEnMes = DateTime.DaysInMonth(año, mes);
            var promedioDiario = totalGastos / diasEnMes;

            var gastosPorCategoria = gastosDelMes
                .GroupBy(g => g.Categoria)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Monto));

            return new ResumenMensual
            {
                Año = año,
                Mes = mes,
                TotalGastos = totalGastos,
                PromedioDiario = promedioDiario,
                GastosPorCategoria = gastosPorCategoria,
                Gastos = gastosDelMes
            };
        }

        public Dictionary<string, decimal> ObtenerTotalPorCategoria(int año, int mes)
        {
            return ObtenerGastosDelMes(año, mes)
                .GroupBy(g => g.Categoria)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Monto));
        }
    }
}
