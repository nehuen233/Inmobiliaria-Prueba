using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inmobiliaria
{
    public class Propiedad
{
    public string Direccion { get; private set; }
    public double MetrosCuadrados { get; private set; }
    public string TipoOperacion { get; private set; } // "Venta" o "Alquiler"
    public string TipoPropiedad { get; private set; } // "Casa", "Departamento", "PH"
    public Barrio Ubicacion { get; private set; }

    public Propiedad(string direccion, double metros, string operacion, string tipoPropiedad, Barrio barrio)
    {
        Direccion = direccion;
        MetrosCuadrados = metros;
        TipoOperacion = operacion;
        TipoPropiedad = tipoPropiedad;
        Ubicacion = barrio;
    }

    public double CalcularValorTotal()
    {
        double valorBase = MetrosCuadrados * Ubicacion.ValorMetroCuadrado;

        switch (TipoPropiedad)
        {
            case "PH":
                valorBase = Math.Max(valorBase, 500000); // Asegura mínimo para PH
                break;
            case "Departamento":
                if (Ubicacion.EsCentrico)
                    valorBase *= 1.10; // +10% si es céntrico
                break;
            case "Casa":
                valorBase *= 1.25;
                break;
        }

        return valorBase;
    }

    public override string ToString()
    {
        // Personaliza cómo se muestra la propiedad en consola
        return $"Dirección: {Direccion}, Tipo: {TipoPropiedad}, Operación: {TipoOperacion}, Metros: {MetrosCuadrados}, Barrio: {Ubicacion.Nombre}";
    }
}



}
