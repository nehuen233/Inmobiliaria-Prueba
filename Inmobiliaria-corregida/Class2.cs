using System;
using System.Threading;

namespace Inmobiliaria
{
    internal class Propiedad
    {
        public string Direccion { get; private set; }
        public double MetrosCuadrados { get; private set; }
        public string TipoOperacion { get; private set; }
        public string TipoPropiedad { get; private set; }
        public Barrio Ubicacion { get; private set; }

        public Propiedad(string direccion, double metros, string tipoOperacion, string tipoPropiedad, Barrio barrio)
        {
            Direccion = direccion;
            MetrosCuadrados = metros;
            TipoOperacion = tipoOperacion;
            TipoPropiedad = tipoPropiedad;
            Ubicacion = barrio;
        }

        public double CalcularValorTotal()
        {
            double valorBase = MetrosCuadrados * Ubicacion.ValorMetroCuadrado;
            double valorFinal = valorBase;

            switch (TipoPropiedad)
            {
                case "Casa":
                    valorFinal = valorBase;
                    break;
                case "PH":
                    valorFinal = Math.Max(500000, valorBase);
                    break;
                case "Departamento":
                    valorFinal = valorBase * 0.9;
                    break;
            }

            if (Ubicacion.EsPeligroso)
                valorFinal *= 0.85;

            return valorFinal;
        }

        public override string ToString()
        {
            return $"Direccion: {Direccion}, Metros: {MetrosCuadrados}, Tipo: {TipoPropiedad}, Operacion: {TipoOperacion}, Barrio: {Ubicacion.Nombre}";
        }
    }
}
