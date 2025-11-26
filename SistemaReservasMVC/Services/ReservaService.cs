using SistemaReservasMVC.Models;

namespace SistemaReservasMVC.Services
{
    public class ReservaService
    {
        private readonly List<Servicio> servicios;
        private readonly List<Reserva> reservas;

        public ReservaService()
        {
            servicios = new()
            {
                new Servicio
                {
                    Id = 1,
                    Nombre = "Corte de Cabello",
                    Disponibilidad = GenerarDisponibilidad()
                },
                new Servicio
                {
                    Id = 2,
                    Nombre = "Consulta Médica",
                    Disponibilidad = GenerarDisponibilidad()
                }
            };

            reservas = new();
        }

        private List<DateTime> GenerarDisponibilidad()
        {
            var lista = new List<DateTime>();
            var h = DateTime.Today;

            for (int i = 1; i <= 5; i++)
                lista.Add(h.AddDays(i).AddHours(9));

            return lista;
        }

        public List<Servicio> GetServicios() => servicios;

        public Servicio GetServicio(int id)
            => servicios.First(x => x.Id == id);

        public List<DateTime> GetDisponibilidad(int servicioId)
            => GetServicio(servicioId).Disponibilidad;

        public Reserva CrearReserva(string usuario, int servicioId, DateTime fecha)
        {
            var servicio = GetServicio(servicioId);

            if (!servicio.Disponibilidad.Contains(fecha))
                return null;

            var reserva = new Reserva
            {
                Id = reservas.Count + 1,
                NombreUsuario = usuario,
                ServicioId = servicioId,
                Fecha = fecha
            };

            reservas.Add(reserva);
            servicio.Disponibilidad.Remove(fecha);

            return reserva;
        }

        public List<Reserva> GetReservas() => reservas;
    }
}
