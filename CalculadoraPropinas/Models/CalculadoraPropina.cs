namespace CalculadoraPropinas.Models
{
    public class CalculadoraPropina
    {
        public decimal MontoCuenta { get; set; }
        public decimal PorcentajePropina { get; set; }
        public int NumeroPersonas { get; set; } = 1;
        public decimal Propina { get; set; }
        public decimal TotalConPropina { get; set; }
        public decimal TotalPorPersona { get; set; }

        // Porcentajes predefinidos
        public static readonly Dictionary<string, decimal> PorcentajesPredefinidos = new()
        {
            { "10%", 10m },
            { "15%", 15m },
            { "18%", 18m },
            { "20%", 20m },
            { "25%", 25m }
        };
    }
}
