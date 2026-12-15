using System;
using System.Collections.Generic;
using System.Text;

namespace PracticaGitHub
{
	internal class Numeros
	{
		// funcion que recibe un número y devuelve una lista de números primos menores o iguales a ese número
		public static List<int> NumerosPrimos(int numero)
		{
			List<int> primos = new List<int>();
			for (int i = 2; i <= numero; i++)
			{
				bool esPrimo = true;
				for (int j = 2; j <= Math.Sqrt(i); j++)
				{
					if (i % j == 0)
					{
						esPrimo = false;
						break;
					}
				}
				if (esPrimo)
				{
					primos.Add(i);
				}
			}
			return primos;
		}

		// funcion que recibe un número y devuelve una lista de números pares menores o iguales a ese número
		public static List<int> NumerosPares(int numero)
		{
			List<int> pares = new List<int>();
			for (int i = 2; i <= numero; i += 2)
			{
				pares.Add(i);
			}
			return pares;
		}
	}
}
