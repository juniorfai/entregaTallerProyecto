namespace GestorGastos.Models
{
    public class ResumenMensual
    {
        public int Año { get; set; }
        public int Mes { get; set; }
        public decimal TotalGastos { get; set; }
        public decimal PromedioDiario { get; set; }
        public Dictionary<string, decimal> GastosPorCategoria { get; set; } = new();
        public List<Gasto> Gastos { get; set; } = new();

        public string NombreMes => new DateTime(Año, Mes, 1).ToString("MMMM yyyy");
    }
}
