namespace SistemaReservasMVC.Models
{
    public class Servicio
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public List<DateTime> Disponibilidad { get; set; } = new();
    }
}
