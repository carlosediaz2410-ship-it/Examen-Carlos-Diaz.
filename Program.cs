using System;
using static System.Console;

class Program
{
    static void Main()
    {
        string opcion;
        bool continuar = true;

        while (continuar)
        {
            Clear();
            WriteLine("Examen Final - 008 Algoritmos\n");
            WriteLine("UMG 2024\n");
            WriteLine("Bienvenido al sistema. Seleccione una opción:\n");
            WriteLine("1. Mostrar Nombre Completo");
            WriteLine("2. Mostrar Carné");
            WriteLine("3. Mostrar DPI");
            WriteLine("4. Mostrar Fecha de Nacimiento");
            WriteLine("5. Calcular Serie de Factorial");
            WriteLine("6. Salir\n");

            opcion = ReadLine();

            switch (opcion)
            {
                case "1":
                    WriteLine("\nOpción: 1");
                    WriteLine("Nombre Completo: Carlos Enrique Díaz Santos");
                    break;

                case "2":
                    WriteLine("\nOpción: 2");
                    WriteLine("Carné: 1790-25-29900");
                    break;

                case "3":
                    WriteLine("\nOpción: 3");
                    WriteLine("DPI: 2923-31983-0609");
                    break;

                case "4":
                    WriteLine("\nOpción: 4");
                    WriteLine("Fecha de Nacimiento: 24 de Octubre de 2006");
                    break;

                case "5":
                    WriteLine("\nOpción: 5");
                    Factorial.Calcular();
                    break;

                case "6":
                    WriteLine("\nSaliendo del Programa...");
                    continuar = false;
                    break;

                default:
                    WriteLine("\nOpción no válida, intenta de nuevo.");
                    break;
            }

            if (continuar)
            {
                WriteLine("\nPresione cualquier tecla para continuar...");
                ReadKey();   
            }
        }
    }
}


