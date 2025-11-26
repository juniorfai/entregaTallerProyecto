using CalculadoraPropinas.Models;

namespace CalculadoraPropinas.Services
{
    public interface ICalculadoraService
    {
        CalculadoraPropina CalcularPropina(decimal montoCuenta, decimal porcentajePropina, int numeroPersonas);
        decimal CalcularPropinaSimple(decimal montoCuenta, decimal porcentajePropina);
    }
}
