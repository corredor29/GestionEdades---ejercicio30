using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<int> Edades = new List<int>();
        int Edad;

        while (true)
        {
            Console.Write("Ingrese una edad (-1 para terminar): ");
            Edad = int.Parse(Console.ReadLine()??"");

            if (Edad == -1)
            {
                break;
            }

            Edades.Add(Edad);
        }

        if (Edades.Count == 0)
        {
            Console.WriteLine("No se registraron edades.");
            return;
        }

        int Suma = 0;
        int Mayores = 0;
        int Menores = 0;

        foreach (int e in Edades)
        {
            Suma += e;

            if (e >= 18)
            {
                Mayores++;
            }
            else
            {
                Menores++;
            }
        }

        double Promedio = (double)Suma / Edades.Count;

        // Mostrar resultados
        Console.WriteLine("\nCantidad de edades: " + Edades.Count);
        Console.WriteLine("Promedio: " + Promedio);
        Console.WriteLine("Mayores de edad: " + Mayores);
        Console.WriteLine("Menores de edad: " + Menores);
    }
}