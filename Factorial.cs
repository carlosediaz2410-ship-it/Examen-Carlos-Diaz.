using System;
using static System.Console;

class Factorial
{
    public static void Calcular()
    {
        try
        {
            Write("Ingrese un número entero positivo: ");
            int n = int.Parse(ReadLine());

            if (n < 1)
            {
                WriteLine("Dato incorrecto: se requiere un número entero positivo.");
                return;
            }

            WriteLine($"\nFactorial de {n}:");
            WriteLine($"{n}! = {ObtenerFactorial(n)}");
        }
        catch (FormatException)
        {
            WriteLine("Dato incorrecto: se requiere un número entero positivo.");
        }
        catch (OverflowException)
        {
            WriteLine("Overflow: el número supera el valor máximo soportado.");
        }
    }

    static long ObtenerFactorial(int num)
    {
        if (num <= 1) return 1;
        return num * ObtenerFactorial(num - 1);
    }
}
