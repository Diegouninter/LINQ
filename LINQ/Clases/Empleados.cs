using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ.Clases
{
    internal class Empleados
    {
        /// <summary>
        /// DEGM 22/03/2026
        /// ESTA CLASE REPRESENTA A UN EMPLEADO, INCLUYENDO SU NOMBRE COMPLETO, PUESTO Y FECHA DE INGRESO
        /// </summary>
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Puesto { get; set; }
        public DateTime FechaIngreso { get; set; }

        public Empleados(int id, string nombreCompleto, string puesto, DateTime fechaIngreso)
        {
            Id = id;
            NombreCompleto = nombreCompleto;
            Puesto = puesto;
            FechaIngreso = fechaIngreso;
        }

        public void MostrarInfo()
        {
            Console.WriteLine($"[{Id}] {NombreCompleto} - {Puesto}, Ingreso: {FechaIngreso.ToShortDateString()}");
        }
    }
}

