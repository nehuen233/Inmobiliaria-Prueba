using System;

namespace Inmobiliaria
{
    internal class Empleado
    {
        public string Nombre { get; private set; }
        public string Apellido { get; private set; }
        public int Id { get; private set; }
        public double Sueldo { get; private set; }

        public Empleado(string nombre, string apellido, int id)
        {
            Nombre = nombre;
            Apellido = apellido;
            Id = id;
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

        public override string ToString()
        {
            return $"ID: {Id}, Nombre: {Nombre} {Apellido}, Sueldo: ${Sueldo:F2}";
        }
    }
}
