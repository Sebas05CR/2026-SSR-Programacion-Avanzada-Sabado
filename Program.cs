using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        var calculador = new CalculadorLogistico();

        var tarifas = new Dictionary<(string, string), decimal>
        {
            { ("Ciudad A", "Ciudad B"), 2.5m },
            { ("Ciudad B", "Ciudad C"), 3.0m },
            { ("Ciudad C", "Ciudad D"), 1.5m }
        };

        Console.WriteLine("--- Ejemplo 1: Ruta directa ---");
        decimal costo1 = calculador.CalcularTarifaEnvio(10, "Ciudad A", "Ciudad B", tarifas, out string log1);
        Console.WriteLine($"Costo: ${costo1}");
        Console.WriteLine($"Log: {log1}\n");

        Console.WriteLine("--- Ejemplo 2: Ruta inversa (B->A no existe, pero A->B sí) ---");
        decimal costo2 = calculador.CalcularTarifaEnvio(5, "Ciudad B", "Ciudad A", tarifas, out string log2);
        Console.WriteLine($"Costo: ${costo2}");
        Console.WriteLine($"Log: {log2}\n");

        Console.WriteLine("--- Ejemplo 3: Ruta intermedia (A->C no existe, pero A->B y B->C sí) ---");
        decimal costo3 = calculador.CalcularTarifaEnvio(12, "Ciudad A", "Ciudad C", tarifas, out string log3);
        Console.WriteLine($"Costo: ${costo3}");
        Console.WriteLine($"Log: {log3}\n");

        Console.WriteLine("--- Ejemplo 4: Zona de origen no encontrada ---");
        try
        {
            calculador.CalcularTarifaEnvio(8, "Ciudad X", "Ciudad A", tarifas, out string log4);
        }
        catch (ZonaNoEncontradaException ex)
        {
            Console.WriteLine($"Error: {ex.Message}\n");
        }

        Console.WriteLine("--- Ejemplo 5: Ruta no encontrada ---");
        decimal costo5 = calculador.CalcularTarifaEnvio(7, "Ciudad D", "Ciudad A", tarifas, out string log5);
        Console.WriteLine($"Costo: ${costo5}");
        Console.WriteLine($"Log: {log5}\n");
    }
}
