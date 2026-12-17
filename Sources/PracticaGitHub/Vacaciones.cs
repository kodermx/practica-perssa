using System;
using System.Globalization;

namespace PracticaGitHub
{
    public static class Vacaciones
    {
        public static void MostrarDiasDeVacaciones()
        {
            Console.Write("Ingrese su fecha de ingreso (dd/MM/aaaa): ");
            string? entrada = Console.ReadLine();

            if (!DateTime.TryParseExact(
                entrada,
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime fechaIngreso))
            {
                Console.WriteLine("Ingrese una fecha válida, por ejemplo, 15/06/2020.");
                return;
            }

            DateTime hoy = DateTime.Today;

            if (fechaIngreso > hoy)
            {
                Console.WriteLine("La fecha de ingreso debe ser hoy o una fecha anterior.");
                return;
            }

            int antiguedad = hoy.Year - fechaIngreso.Year;

            // Si el aniversario todavía no llega, ese año aún no se cumple.
            if (fechaIngreso.AddYears(antiguedad) > hoy)
            {
                antiguedad--;
            }

            Console.WriteLine($"Antigüedad: {antiguedad} año(s) completo(s).");

            if (antiguedad > 35)
            {
                Console.WriteLine("La tabla del ejercicio cubre hasta 35 años de antigüedad.");
                return;
            }

            int dias = CalcularDias(antiguedad);
            Console.WriteLine($"Días de vacaciones: {dias}.");
        }

        private static int CalcularDias(int antiguedad)
        {
            return antiguedad switch
            {
                0 => 0,
                1 => 12,
                2 => 14,
                3 => 16,
                4 => 18,
                5 => 20,
                <= 10 => 22,
                <= 15 => 24,
                <= 20 => 26,
                <= 25 => 28,
                <= 30 => 30,
                _ => 32
            };
        }
    }
}