using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
                .Where(p => p.TipoOperacion == tipo)// Filtra las propiedades según el tipo de operación (Venta o Alquiler)
                .Select(p => $"{p.Direccion} - {p.TipoOperacion}") // transforma cada resultado en un string con dirección y tipo
                .ToList();// y los devuelve como una lista de strings.
        }

        public List<Propiedad> ObtenerPropiedades()
        {
            return Propiedades; // Devuelve la lista completa de propiedades cargadas en el sistema.
        }

        public List<Empleado> ObtenerEmpleados()
        {
            return EmpleadoList;
        }

        public Empleado BuscarEmpleadoPorId(int id)
        {
            // Busca un empleado por su ID y devuelve el primero que coincide, o null si no se encuentra.
            return EmpleadoList.FirstOrDefault(e => e.Id == id);
        }

        public Empleado EmpleadoConMayorSueldo()
        {
            return EmpleadoList.OrderByDescending(e => e.Sueldo).FirstOrDefault(); // Ordena los empleados por sueldo y devuelve el de mayor sueldo.
        }
    }
}
