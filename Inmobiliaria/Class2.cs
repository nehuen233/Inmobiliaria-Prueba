using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inmobiliaria
{
    internal class Empleado
    {
        private string Nombre { get; private set; }
        private string Apellido { get; private set; }
        private int IDemp { get; private set; }
        private double Sueldo { get; private set; }

        public Empleado(string nombre, string apellido, int id)
        {
            Nombre = nombre;
            Apellido = apellido;
            IDemp = id;
            Sueldo = 0;
        }

        public double CalcularComision(Propiedad propiedad)
        {
            double valor = propiedad.CalcularValorTotal();

            if (propiedad.TipoOperacion == "Alquiler")
                return (valor * 12) / 50000;
            else if (propiedad.TipoOperacion == "Venta")
                return valor * 0.015;

            return 0;
        }

        public void ActualizarSueldo(Propiedad propiedad)
        {
            double comision = CalcularComision(propiedad);
            Sueldo += comision;
        }

        public override string ToString() // Se sobrescribe el método ToString() para mostrar una descripción legible de la propiedad cuando se imprime.

        {
            return $"ID: {IDemp}, Nombre: {Nombre} {Apellido}, Sueldo: ${Sueldo:F2}";
        }
    }
}
