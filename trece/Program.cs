// Cree un diccionario de notas y calcule el promedio general recorriéndolo con foreach.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<string, double> notas = new Dictionary<string, double>();
        
            notas.Add("Matemáticas III", 85.5);
            notas.Add("Física III", 90.0);
            notas.Add("Programación III", 78.0);
            notas.Add("Matemática IV", 92.5);
            notas.Add("Proceso Económico I", 92.5);
            notas.Add("Circuitos Electricos I", 92.5);

        Console.WriteLine("Mis Notas:");

        foreach (var nota in notas)
        {
            Console.WriteLine(" " + nota.Key + ": " + nota.Value);
        }


        double suma = 0;// Calcular el promedio general
        int cantidad = 0;
        foreach (var nota in notas)
        {
            suma += nota.Value; // Sumar las notas
            cantidad++; // Contar la cantidad de notas
        }
        double promedio = suma / cantidad; // sacar el promedio
        
        Console.WriteLine("El promedio general es: "  + promedio);
    }
}
