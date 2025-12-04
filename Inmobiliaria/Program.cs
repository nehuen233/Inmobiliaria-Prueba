using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Inmobiliaria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Crear la inmobiliaria
            Inmobiliaria inmobiliaria = new Inmobiliaria("Mi Inmobiliaria");

            // Crear barrios
            Barrio centro = new Barrio("Centro", 10000, false);
            Barrio sur = new Barrio("Zona Sur", 8000, true);

            // Crear propiedades
            Propiedad casa1 = new Casa("Calle Falsa 123", 120, "Venta", centro);
            Propiedad depto1 = new Departamento("Av. Libertador 456", 70, "Alquiler", sur);
            Propiedad ph1 = new PH("San Martín 789", 90, "Venta", sur);

            // Agregar propiedades
            inmobiliaria.AgregarPropiedad(casa1);
            inmobiliaria.AgregarPropiedad(depto1);
            inmobiliaria.AgregarPropiedad(ph1);

            // Crear empleados
            Empleado empleado1 = new Empleado("Juan", "Pérez", 1);
            Empleado empleado2 = new Empleado("Ana", "López", 2);


            // Agregar empleados
            inmobiliaria.AgregarEmpleado(empleado1);
            inmobiliaria.AgregarEmpleado(empleado2);

            // Mostrar propiedades de tipo "Venta"
            Console.WriteLine("Propiedades en venta:");
            foreach (var linea in inmobiliaria.ListarOperacionesPorTipo("Venta"))
            {
                Console.WriteLine(linea);
            }

            // Delegar cálculo de comisión y actualizar sueldo
            empleado1.ActualizarSueldo(casa1);
            empleado2.ActualizarSueldo(depto1);

            // Mostrar sueldo actualizado
            Console.WriteLine($"\nSueldo actualizado de {empleado1.Nombre}: {empleado1.Sueldo}");
            Console.WriteLine($"Sueldo actualizado de {empleado2.Nombre}: {empleado2.Sueldo}");

            // Mostrar empleado con mayor sueldo
            Empleado topEmpleado = inmobiliaria.EmpleadoConMayorSueldo();
            Console.WriteLine($"\nEmpleado con mayor sueldo: {topEmpleado.Nombre} {topEmpleado.Apellido}");

            // Mostrar info de empleados
            Console.WriteLine("\nListado de empleados:");
            foreach (var emp in inmobiliaria.ObtenerEmpleados())
            {
                Console.WriteLine(emp);
            }

            // Mostrar info de propiedades
            Console.WriteLine("\nListado de propiedades:");
            foreach (var prop in inmobiliaria.ObtenerPropiedades())
            {
                Console.WriteLine(prop);
            }
        }
    }
}
