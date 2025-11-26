using CalculadoraPropinas.Models;

namespace CalculadoraPropinas.Services
{
    public class CalculadoraService : ICalculadoraService
    {
        public CalculadoraPropina CalcularPropina(decimal montoCuenta, decimal porcentajePropina, int numeroPersonas)
        {
            if (montoCuenta <= 0)
                throw new ArgumentException("El monto de la cuenta debe ser mayor a cero");

            if (numeroPersonas <= 0)
                throw new ArgumentException("El número de personas debe ser mayor a cero");

            var propina = CalcularPropinaSimple(montoCuenta, porcentajePropina);
            var totalConPropina = montoCuenta + propina;
            var totalPorPersona = totalConPropina / numeroPersonas;

            return new CalculadoraPropina
            {
                MontoCuenta = montoCuenta,
                PorcentajePropina = porcentajePropina,
                NumeroPersonas = numeroPersonas,
                Propina = propina,
                TotalConPropina = totalConPropina,
                TotalPorPersona = totalPorPersona
            };
        }

        public decimal CalcularPropinaSimple(decimal montoCuenta, decimal porcentajePropina)
        {
            return montoCuenta * (porcentajePropina / 100);
        }
    }
}
