using GeneradorContraseñas.Models;
using System.Security.Cryptography;

namespace GeneradorContraseñas.Services
{
    
        public class GeneradorContraseñasService : IGeneradorContraseñasService
        {
        public ResultadoContraseña GenerarContraseña(ConfiguracionContraseña configuracion)
        {
            if (!ValidarConfiguracion(configuracion))
                throw new ArgumentException("La configuración debe incluir al menos un tipo de carácter");

            var caracteresPermitidos = ObtenerCaracteresPermitidos(configuracion);

            if (string.IsNullOrEmpty(caracteresPermitidos))
                throw new ArgumentException("No hay caracteres disponibles con la configuración actual");

            var contraseña = new char[configuracion.Longitud];

            // Generar bytes criptográficamente seguros
            using (var rng = RandomNumberGenerator.Create())
            {
                byte[] randomBytes = new byte[configuracion.Longitud * 4]; // Generar más bytes de los necesarios
                rng.GetBytes(randomBytes);

                for (int i = 0; i < configuracion.Longitud; i++)
                {
                    // Usar módulo para asegurar que el índice esté dentro del rango
                    int index = BitConverter.ToInt32(randomBytes, i * 4) % caracteresPermitidos.Length;
                    if (index < 0) index = -index; // Asegurar que sea positivo
                    contraseña[i] = caracteresPermitidos[index];
                }
            }

            // Asegurar que se incluyan los tipos de caracteres seleccionados
            AsegurarTiposDeCaracteres(contraseña, configuracion, caracteresPermitidos);

            var contraseñaGenerada = new string(contraseña);
            var fuerza = CalcularFuerzaContraseña(contraseñaGenerada);
            var combinaciones = CalcularCombinacionesPosibles(configuracion);
            var tiempoDescifrado = EstimarTiempoDescifrado(combinaciones);

            return new ResultadoContraseña
            {
                Contraseña = contraseñaGenerada,
                Fuerza = fuerza,
                MensajeFuerza = ObtenerMensajeFuerza(fuerza),
                CombinacionesPosibles = combinaciones,
                TiempoDescifrado = tiempoDescifrado
            };
        }

        private string ObtenerCaracteresPermitidos(ConfiguracionContraseña configuracion)
        {
            var caracteres = "";

            if (configuracion.IncluirMayusculas)
                caracteres += configuracion.ExcluirCaracteresAmbiguos ?
                    ConfiguracionContraseña.Mayusculas : "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            if (configuracion.IncluirMinusculas)
                caracteres += configuracion.ExcluirCaracteresAmbiguos ?
                    ConfiguracionContraseña.Minusculas : "abcdefghijklmnopqrstuvwxyz";

            if (configuracion.IncluirNumeros)
                caracteres += configuracion.ExcluirCaracteresAmbiguos ?
                    ConfiguracionContraseña.Numeros : "0123456789";

            if (configuracion.IncluirSimbolos)
                caracteres += ConfiguracionContraseña.Simbolos;

            return caracteres;
        }

        private void AsegurarTiposDeCaracteres(char[] contraseña, ConfiguracionContraseña configuracion, string caracteresPermitidos)
        {
            var random = new Random();
            var caracteresDisponibles = new List<(bool condicion, string caracteres)>();

            if (configuracion.IncluirMayusculas)
                caracteresDisponibles.Add((true, configuracion.ExcluirCaracteresAmbiguos ?
                    ConfiguracionContraseña.Mayusculas : "ABCDEFGHIJKLMNOPQRSTUVWXYZ"));

            if (configuracion.IncluirMinusculas)
                caracteresDisponibles.Add((true, configuracion.ExcluirCaracteresAmbiguos ?
                    ConfiguracionContraseña.Minusculas : "abcdefghijklmnopqrstuvwxyz"));

            if (configuracion.IncluirNumeros)
                caracteresDisponibles.Add((true, configuracion.ExcluirCaracteresAmbiguos ?
                    ConfiguracionContraseña.Numeros : "0123456789"));

            if (configuracion.IncluirSimbolos)
                caracteresDisponibles.Add((true, ConfiguracionContraseña.Simbolos));

            // Para cada tipo de carácter requerido, asegurar que al menos uno esté presente
            foreach (var (condicion, chars) in caracteresDisponibles)
            {
                if (!contraseña.Any(c => chars.Contains(c)))
                {
                    // Encontrar una posición que no tenga este tipo de carácter
                    int pos;
                    do
                    {
                        pos = random.Next(contraseña.Length);
                    } while (caracteresDisponibles.Any(cd => cd.caracteres.Contains(contraseña[pos])));

                    contraseña[pos] = chars[random.Next(chars.Length)];
                }
            }
        }

        public int CalcularFuerzaContraseña(string contraseña)
        {
            if (string.IsNullOrEmpty(contraseña)) return 0;

            int score = 0;

            // Longitud
            if (contraseña.Length >= 8) score++;
            if (contraseña.Length >= 12) score++;
            if (contraseña.Length >= 16) score++;

            // Complejidad de caracteres
            if (contraseña.Any(char.IsUpper)) score++;
            if (contraseña.Any(char.IsLower)) score++;
            if (contraseña.Any(char.IsDigit)) score++;
            if (contraseña.Any(c => !char.IsLetterOrDigit(c))) score++;

            // Entropía básica
            var uniqueChars = contraseña.Distinct().Count();
            if (uniqueChars >= contraseña.Length * 0.6) score++;

            return Math.Min(score, 5);
        }

        public long CalcularCombinacionesPosibles(ConfiguracionContraseña configuracion)
        {
            var caracteresPermitidos = ObtenerCaracteresPermitidos(configuracion);
            if (string.IsNullOrEmpty(caracteresPermitidos)) return 0;

            long combinaciones = 1;
            for (int i = 0; i < configuracion.Longitud; i++)
            {
                combinaciones *= caracteresPermitidos.Length;
                if (combinaciones < 0) return long.MaxValue;
            }
            return combinaciones;
        }

        public string EstimarTiempoDescifrado(long combinaciones)
        {
            // Estimación basada en 1 billón de intentos por segundo
            const long intentosPorSegundo = 1_000_000_000;

            if (combinaciones == 0) return "Instantáneo";

            double segundos = (double)combinaciones / intentosPorSegundo;

            if (segundos < 1) return "Menos de 1 segundo";
            if (segundos < 60) return $"{segundos:F0} segundos";
            if (segundos < 3600) return $"{segundos / 60:F0} minutos";
            if (segundos < 86400) return $"{segundos / 3600:F0} horas";
            if (segundos < 31536000) return $"{segundos / 86400:F0} días";
            if (segundos < 3153600000) return $"{segundos / 31536000:F0} años";
            return $"{segundos / 3153600000:F0} milenios";
        }

        public bool ValidarConfiguracion(ConfiguracionContraseña configuracion)
        {
            return configuracion.IncluirMayusculas || configuracion.IncluirMinusculas ||
                   configuracion.IncluirNumeros || configuracion.IncluirSimbolos;
        }

        private string ObtenerMensajeFuerza(int fuerza)
        {
            return fuerza switch
            {
                1 => "Muy Débil",
                2 => "Débil",
                3 => "Moderada",
                4 => "Fuerte",
                5 => "Muy Fuerte",
                _ => "Desconocida"
            };
        }
    }
    }

