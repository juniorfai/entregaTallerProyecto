namespace GeneradorContraseñas.Models
{
    public class ConfiguracionContraseña
    {
        public int Longitud { get; set; } = 12;
        public bool IncluirMayusculas { get; set; } = true;
        public bool IncluirMinusculas { get; set; } = true;
        public bool IncluirNumeros { get; set; } = true;
        public bool IncluirSimbolos { get; set; } = true;
        public bool ExcluirCaracteresAmbiguos { get; set; } = true;
        public string ContraseñaGenerada { get; set; }
        public int FuerzaContraseña { get; set; }
        public string MensajeFuerza { get; set; }

        public const string Mayusculas = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        public const string Minusculas = "abcdefghjkmnpqrstuvwxyz";
        public const string Numeros = "23456789";
        public const string Simbolos = "!@#$%^&*()-_=+[]{}|;:,.<>?";
    }

    public class ResultadoContraseña
    {
        public string Contraseña { get; set; }
        public int Fuerza { get; set; }
        public string MensajeFuerza { get; set; }
        public long CombinacionesPosibles { get; set; }
        public string TiempoDescifrado { get; set; }
    }
}

