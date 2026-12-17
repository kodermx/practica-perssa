using System;
using PracticaGitHub;

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== MENÚ PRINCIPAL ===");
    Console.WriteLine("1. Mostrar números primos");
    Console.WriteLine("2. Ver la hora local y en Tokio");
    Console.WriteLine("3. Mostrar números pares");
    Console.WriteLine("4. Saludar en español y mandarín");
    Console.WriteLine("5. Calcular años de vida restantes");
    Console.WriteLine("6. Calcular días de vacaciones");
    Console.WriteLine("0. Salir");
    Console.Write("Seleccione una opción: ");

    var opcion = Console.ReadLine()?.Trim();

    switch (opcion)
    {
        case "1":

            Console.Write("Ingrese un número entero: ");

            if (!int.TryParse(Console.ReadLine(), out int numeros))
            {
                Console.WriteLine("Por favor, ingrese un número entero válido.");
                break;
            }

            if (opcion == "1")
            {
                var primos2 = Numeros.NumerosPrimos(numeros);
                Console.WriteLine($"Números primos hasta {numeros}:");
                Console.WriteLine(string.Join(", ", primos2));
            }
            else
            {
                var pares2 = Numeros.NumerosPares(numeros);
                Console.WriteLine($"Números pares hasta {numeros}:");
                Console.WriteLine(string.Join(", ", pares2));
            }

            break;
        case "2":


            Console.WriteLine("Seleccione el formato de hora:");
            Console.WriteLine("1. Formato largo");
            Console.WriteLine("2. Formato corto");

            var inputFormato = Console.ReadLine();

            if (!int.TryParse(inputFormato, out int formato))
            {
                Console.WriteLine("Por favor, ingrese una opción válida.");
                return;
            }

            // Llamar al método de la clase Fechas
            PracticaGitHub.Fechas.MostrarHora(formato);

            break;

        case "3":
            break;
        case "4":
            // imprimiros un saludo al usuario
            Expectativas.ObtenerSaludo();
            break;

        case "5":
            // Solicita la edad del usuario
            Console.WriteLine("Ingrese su edad:");
            var inputEdad = Console.ReadLine();

            if (!int.TryParse(inputEdad, out int edad) || edad < 0)
            {
                Console.WriteLine("Por favor, ingrese una edad válida.");
                return;
            }

            // Solicita las horas de sueño diarias
            Console.WriteLine("¿Cuántas horas duerme al día?");
            var inputSueno = Console.ReadLine();

            if (!double.TryParse(inputSueno, out double horasSueno)
                || double.IsNaN(horasSueno)
                || horasSueno < 0 || horasSueno > 24)
            {
                Console.WriteLine("Ingrese un número de horas entre 0 y 24.");
                return;
            }

            // Calcula los años de vida restantes
            PracticaGitHub.EsperanzaVida.CalcularVida(edad, horasSueno);

            break;
        case "6":
           

            PracticaGitHub.Vacaciones.MostrarDiasDeVacaciones();
            break;

        case "0":
        case null:
            Console.WriteLine("Programa finalizado.");
            return;

        default:
            Console.WriteLine("Opción no válida. Elija un número del 0 al 6.");
            break;
    }
}

/** 
 * Opciones para el curso:
 * 1) Construir un menú para todas las opciones que agregremos
 * 2) Agregar una opción para que el usuario vea la hora local y en Tokio. El usuario puede elegir entre un formato largo y corto.
 * 3) Agregar una opción para que el programa salude al usuario por su nombre en español y Mandarín. El programa debe solicitar el nombre del usuario y luego mostrar el saludo en ambos idiomas.
 * 4) Agregar una opción para que el programa calcule cuantos días de vacaciones le corresponden al usuario según su antigüedad en la empresa. El programa debe solicitar la fecha de ingreso del usuario y calcular los días de vacaciones según la siguiente tabla: 
		Años > Días de vacaciones
		1	12 días
		2	14 días
		3	16 días
		4	18 días
		5	20 días
		6 a 10	22 días
		11 a 15	24 días
		16 a 20	26 días
		21 a 25	28 días
		26 a 30	30 días
		31 a 35	32 días
 * 5) Agregar una opción para que el programa calcule cuantos años de vida le quedan al usuario según su edad y las horas de sueño diarias promedio.
 */