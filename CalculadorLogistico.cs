using System;
using System.Collections.Generic;
using System.Linq;

public class CalculadorLogistico
{
    private const decimal RecargoRutaInversa = 1.10m; // 10% de recargo

    public decimal CalcularTarifaEnvio(
        decimal kilogramos,
        string origen,
        string destino,
        Dictionary<(string, string), decimal> tarifasBase,
        out string log)
    {
        log = ""; // Inicializar log
        ValidarZonas(origen, destino, tarifasBase);

        decimal costo = 0;
        string logDetalle = "";

        // 1. Ruta directa
        if (tarifasBase.TryGetValue((origen, destino), out decimal tarifaDirecta))
        {
            costo = kilogramos * tarifaDirecta;
            logDetalle = $"Se encontró una ruta directa con tarifa {tarifaDirecta}.";
        }
        // 2. Ruta inversa
        else if (tarifasBase.TryGetValue((destino, origen), out decimal tarifaInversa))
        {
            costo = kilogramos * tarifaInversa * RecargoRutaInversa;
            logDetalle = $"No se encontró ruta directa. Se usó la ruta inversa con un recargo del 10%. Tarifa base: {tarifaInversa}.";
        }
        // 3. Ruta intermedia
        else
        {
            var rutaIntermedia = EncontrarRutaIntermedia(origen, destino, tarifasBase);
            if (rutaIntermedia != null)
            {
                var (ciudadIntermedia, tarifaPrimerTramo, tarifaSegundoTramo) = rutaIntermedia.Value;
                costo = (kilogramos * tarifaPrimerTramo) + (kilogramos * tarifaSegundoTramo);
                logDetalle = $"No se encontró ruta directa ni inversa. Se usó una ruta intermedia a través de {ciudadIntermedia}. Tarifas: {tarifaPrimerTramo} y {tarifaSegundoTramo}.";
            }
        }

        costo = Math.Round(costo, 2);
        
        if (costo == 0 && string.IsNullOrWhiteSpace(logDetalle))
        {
            logDetalle = "No se encontró ninguna ruta disponible.";
        }

        log = $"En la fecha {DateTime.Now:dd-MM-yyyy HH:mm:ss} se procesó un envío de {kilogramos} kg desde {origen} hacia {destino}. Costo total calculado: {costo:F2}. {logDetalle}";

        return costo;
    }

    private void ValidarZonas(string origen, string destino, Dictionary<(string, string), decimal> tarifasBase)
    {
        var todasLasZonas = new HashSet<string>(tarifasBase.Keys.SelectMany(k => new[] { k.Item1, k.Item2 }));

        if (!todasLasZonas.Contains(origen))
        {
            throw new ZonaNoEncontradaException($"La zona de origen '{origen}' es desconocida.");
        }

        if (!todasLasZonas.Contains(destino))
        {
            throw new ZonaNoEncontradaException($"La zona de destino '{destino}' es desconocida.");
        }
    }

    private (string CiudadIntermedia, decimal TarifaPrimerTramo, decimal TarifaSegundoTramo)? EncontrarRutaIntermedia(
        string origen, string destino, Dictionary<(string, string), decimal> tarifasBase)
    {
        var posiblesIntermedios = tarifasBase.Keys
            .Where(k => k.Item1 == origen)
            .Select(k => k.Item2)
            .ToList();

        foreach (var ciudadIntermedia in posiblesIntermedios)
        {
            if (tarifasBase.TryGetValue((ciudadIntermedia, destino), out decimal tarifaSegundoTramo))
            {
                decimal tarifaPrimerTramo = tarifasBase[(origen, ciudadIntermedia)];
                return (ciudadIntermedia, tarifaPrimerTramo, tarifaSegundoTramo);
            }
        }

        return null;
    }
}
