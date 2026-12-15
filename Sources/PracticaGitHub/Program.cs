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