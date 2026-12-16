using System;
using System.Collections.Generic;
using System.Text;

namespace PracticaGitHub
{
    public class EsperanzaVida
    {
        public static void CalcularVida(int edad, double horasSueno)
        {
            const int esperanzaVida = 80;

            int aniosRestantes = Math.Max(0, esperanzaVida - edad);

            double aniosDurmiendo = aniosRestantes * (horasSueno / 24);
            double aniosDespierto = aniosRestantes - aniosDurmiendo;

            Console.WriteLine($"Edad actual: {edad} años");
            Console.WriteLine($"Años restantes estimados: {aniosRestantes}");
            Console.WriteLine($"Años durmiendo: {aniosDurmiendo:F2}");
            Console.WriteLine($"Años despierto: {aniosDespierto:F2}");
        }
    }
}
