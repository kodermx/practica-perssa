using System;
using System.Collections.Generic;
using System.Text;

namespace PracticaGitHub
{
    // Estaserá una utilería para el manejo de fechas.

    internal class Fechas
    {
        public static void MostrarHora(int opcion)
        {
            // Obtener la hora local
            DateTime horaLocal = DateTime.Now;

            // Obtener la zona horaria de Tokio
            TimeZoneInfo zonaTokio =
                TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time");

            // Convertir la hora local a la hora de Tokio
            DateTime horaTokio =
                TimeZoneInfo.ConvertTime(horaLocal, zonaTokio);

            // Seleccionar el formato de hora
            switch (opcion)
            {
                case 1:
                    Console.WriteLine($"Hora local: {horaLocal:HH:mm:ss}");
                    Console.WriteLine($"Hora en Tokio: {horaTokio:HH:mm:ss}");
                    break;

                case 2:
                    Console.WriteLine($"Hora local: {horaLocal:HH:mm}");
                    Console.WriteLine($"Hora en Tokio: {horaTokio:HH:mm}");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }
    }


}
