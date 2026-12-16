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