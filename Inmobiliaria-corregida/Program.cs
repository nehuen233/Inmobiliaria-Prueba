using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Inmobiliaria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Inmobiliaria inmobiliaria = new Inmobiliaria("Mi Inmobiliaria");

            Barrio centro = new Barrio("Centro", 10000, false);
            Barrio sur = new Barrio("Zona Sur", 8000, true);

            Propiedad casa1 = new Propiedad("Calle Falsa 123", 120, "Venta", "Casa", centro);
            Propiedad depto1 = new Propiedad("Av. Libertador 456", 70, "Alquiler", "Departamento", sur);
            Propiedad ph1 = new Propiedad("San Martín 789", 90, "Venta", "PH", sur);

            inmobiliaria.AgregarPropiedad(casa1);
            inmobiliaria.AgregarPropiedad(depto1);
            inmobiliaria.AgregarPropiedad(ph1);

            Empleado empleado1 = new Empleado("Juan", "Pérez", 1);
            Empleado empleado2 = new Empleado("Ana", "López", 2);

            inmobiliaria.AgregarEmpleado(empleado1);
            inmobiliaria.AgregarEmpleado(empleado2);

            Console.WriteLine("Propiedades en venta:");
            foreach (var linea in inmobiliaria.ListarOperacionesPorTipo("Venta"))
            {
                Console.WriteLine(linea);
            }

            empleado1.ActualizarSueldo(casa1);
            empleado2.ActualizarSueldo(depto1);

            Console.WriteLine($"
Sueldo actualizado de { empleado1.Nombre}: { empleado1.Sueldo}
            ");
            Console.WriteLine($"Sueldo actualizado de {empleado2.Nombre}: {empleado2.Sueldo}");

            Empleado topEmpleado = inmobiliaria.EmpleadoConMayorSueldo();
            Console.WriteLine($"
Empleado con mayor sueldo: { topEmpleado.Nombre}
            { topEmpleado.Apellido}
            ");

            Console.WriteLine("
Listado de empleados: ");
            foreach (var emp in inmobiliaria.ObtenerEmpleados())
            {
                Console.WriteLine(emp);
            }

            Console.WriteLine("
Listado de propiedades: ");
            foreach (var prop in inmobiliaria.ObtenerPropiedades())
            {
                Console.WriteLine(prop);
            }
        }
    }
}
