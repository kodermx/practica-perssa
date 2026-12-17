using System;
using System.Collections.Generic;
using System.Text;

namespace PracticaGitHub
{
    public class EsperanzaVida
    {
        //Agregar una opción para que el programa calcule cuantos años de vida le quedan al usuario según su edad y las horas de sueño diarias promedio.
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
