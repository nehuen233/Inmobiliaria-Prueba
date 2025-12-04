using System.Collections.Generic;
using System.Linq;

namespace Inmobiliaria
{
    internal class Inmobiliaria
    {
        private string NombreEmpresa;
        private List<Empleado> EmpleadoList;
        private List<Propiedad> Propiedades;

        public Inmobiliaria(string nombreEmpresa)
        {
            NombreEmpresa = nombreEmpresa;
            EmpleadoList = new List<Empleado>();
            Propiedades = new List<Propiedad>();
        }

        public void AgregarEmpleado(Empleado empleado)
        {
            EmpleadoList.Add(empleado);
        }

        public void AgregarPropiedad(Propiedad propiedad)
        {
            Propiedades.Add(propiedad);
        }

        public List<string> ListarOperacionesPorTipo(string tipo)
        {
            return Propiedades
                .Where(p => p.TipoOperacion == tipo)
                .Select(p => $"{p.Direccion} - {p.TipoOperacion}")
                .ToList();
        }

        public List<Propiedad> ObtenerPropiedades()
        {
            return Propiedades;
        }

        public List<Empleado> ObtenerEmpleados()
        {
            return EmpleadoList;
        }

        public Empleado BuscarEmpleadoPorId(int id)
        {
            return EmpleadoList.FirstOrDefault(e => e.Id == id);
        }

        public Empleado EmpleadoConMayorSueldo()
        {
            return EmpleadoList.OrderByDescending(e => e.Sueldo).FirstOrDefault();
        }
    }
}
