using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ.Clases
{
    internal class Asistencia
    {
        /// <summary>
        /// DEGM 22/03/2026
        /// ESTA CLASE REPRESENTA UN REGISTRO DE ASISTENCIA DE UN EMPLEADO, INCLUYENDO HORA DE ENTRADA Y SALIDA
        /// </summary>
        public int Id { get; set; }
        public int IdEmpleado { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime HoraEntrada { get; set; }
        public DateTime? HoraSalida { get; set; }

        public Asistencia(int id, int idEmpleado, DateTime fecha, DateTime horaEntrada)
        {
            Id = id;
            IdEmpleado = idEmpleado;
            Fecha = fecha;
            HoraEntrada = horaEntrada;
            HoraSalida = null;
        }

        public void RegistrarSalida()
        {
            HoraSalida = DateTime.Now;
        }

        public double CalcularHorasTrabajadas()
        {
            if (HoraSalida.HasValue)
                return (HoraSalida.Value - HoraEntrada).TotalHours;
            else
                return 0;
        }

        public void MostrarInfoBasica()
        {
            Console.WriteLine($"[{Id}] Empleado: {IdEmpleado}, Fecha: {Fecha.ToShortDateString()}, Entrada: {HoraEntrada:HH:mm}, Salida: {(HoraSalida.HasValue ? HoraSalida.Value.ToString("HH:mm") : "Pendiente")}");
        }
    }
}

