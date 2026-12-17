using System;
using System.Collections.Generic;
using System.Text;

namespace PracticaGitHub
{
	internal class Expectativas
	{
		/// <summary>
		/// Rutina que solicita el nombre al usuario y que imprime un saludo en pantalla.
		/// </summary>
		/// <history>
		/// [eferron]	16.12.2026	Creación de la rutina ObtenerSaludo.
		/// </history>
		public static void ObtenerSaludo()
		{
			// solicitamos el nombre del usuario
			Console.WriteLine("Ingrese su nombre:");
			string? nombre = Console.ReadLine();
			if (string.IsNullOrWhiteSpace(nombre))
			{
				return;
			}
			// imprimirmos el saludo en pantalla
			Console.OutputEncoding = System.Text.Encoding.UTF8;
			Console.WriteLine($"Hola, {nombre}! o si lo prefieres 你好 {nombre}");
		}

	}
}
