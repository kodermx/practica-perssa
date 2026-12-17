using System;
using PracticaGitHub;

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== MENÚ PRINCIPAL ===");
    Console.WriteLine("1. Mostrar números primos");
    Console.WriteLine("2. Mostrar números pares");
    Console.WriteLine("3. Ver la hora local y en Tokio");
    Console.WriteLine("4. Saludar en español y mandarín");
    Console.WriteLine("5. Calcular días de vacaciones");
    Console.WriteLine("6. Calcular años de vida restantes");
    Console.WriteLine("0. Salir");
    Console.Write("Seleccione una opción: ");

    var opcion = Console.ReadLine()?.Trim();

    switch (opcion)
    {
        case "1":
        case "2":
            Console.Write("Ingrese un número entero: ");

            if (!int.TryParse(Console.ReadLine(), out int numero))
            {
                Console.WriteLine("Por favor, ingrese un número entero válido.");
                break;
            }

            if (opcion == "1")
            {
                var primos = Numeros.NumerosPrimos(numero);
                Console.WriteLine($"Números primos hasta {numero}:");
                Console.WriteLine(string.Join(", ", primos));
            }
            else
            {
                var pares = Numeros.NumerosPares(numero);
                Console.WriteLine($"Números pares hasta {numero}:");
                Console.WriteLine(string.Join(", ", pares));
            }

            break;

        case "3":
        case "4":
        case "5":
        case "6":
            Console.WriteLine("Esta opción está pendiente de implementar.");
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

// solicita un número al usuario y muestra los números primos hasta ese número

Console.WriteLine("Ingrese un número:");
var input = Console.ReadLine();
if (!int.TryParse(input, out int numero))
{
	Console.WriteLine("Por favor, ingrese un número válido.");
	return;
}

// calcula los número primos hasta el número ingresado por el usuario
var primos = PracticaGitHub.Numeros.NumerosPrimos(numero);
Console.WriteLine($"Números primos hasta {numero}:");
Console.WriteLine(string.Join(", ", primos));

// calcula los números pares hasta el número ingresado por el usuario
var pares = PracticaGitHub.Numeros.NumerosPares(numero);
Console.WriteLine($"Números pares hasta {numero}:");
Console.WriteLine(string.Join(", ", pares));

// Agregar función para hacer lo mismo pero con números pares
Console.WriteLine("Números pares hasta 10:");
Console.WriteLine("Números pares hasta 50:");
Console.WriteLine("Números pares hasta 30:");

// imprimiros un saludo al usuario
Expectativas.ObtenerSaludo();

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