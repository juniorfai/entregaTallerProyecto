namespace SistemaReservasMVC.Models
{
    public class Reserva
    {
        public int Id { get; set; }
        public string NombreUsuario { get; set; }
        public int ServicioId { get; set; }
        public DateTime Fecha { get; set; }
    }
}
