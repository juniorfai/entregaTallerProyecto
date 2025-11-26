using GeneradorContraseñas.Models;

namespace GeneradorContraseñas.Services
{
    public interface IGeneradorContraseñasService
    {
        ResultadoContraseña GenerarContraseña(ConfiguracionContraseña configuracion);
        int CalcularFuerzaContraseña(string contraseña);
        long CalcularCombinacionesPosibles(ConfiguracionContraseña configuracion);
        string EstimarTiempoDescifrado(long combinaciones);
        bool ValidarConfiguracion(ConfiguracionContraseña configuracion);
    }
}
