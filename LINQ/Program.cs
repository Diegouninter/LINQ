using LINQ.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ
{
    /// <summary>
    /// DEGM 22/03/2026
    /// ESTE ES EL MENU DEL SISTEMA DE CONTROL DE ASISTENCIA, PERMITE VER EL CATALOGO DE
    /// EMPLEADOS, LOS REGISTROS DE ASISTENCIA, REALIZAR CONSULTAS Y REGISTRAR SALIDAS
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        { 
            var empleados = Datos.GetEmpleados();
            var asistencias = Datos.GetAsistencias();

            int opcion;
            do
            {
                Console.WriteLine("\n=== SISTEMA DE CONTROL DE ASISTENCIA ===");
                Console.WriteLine("1. Ver catálogo de empleados");
                Console.WriteLine("2. Ver todos los registros de asistencia");
                Console.WriteLine("3. Ver asistencias completas (JOIN)");
                Console.WriteLine("4. Buscar asistencias por empleado");
                Console.WriteLine("5. Buscar asistencias por fecha");
                Console.WriteLine("6. Ver empleados sin salida registrada");
                Console.WriteLine("7. Registrar salida de empleado");
                Console.WriteLine("8. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion)) opcion = 0;

                switch (opcion)
                {
                    case 1:
                        empleados.ForEach(e => e.MostrarInfo());
                        break;

                    case 2:
                        asistencias.ForEach(a => a.MostrarInfoBasica());
                        break;

                    case 3:
                        var consulta = from a in asistencias
                                       join e in empleados on a.IdEmpleado equals e.Id
                                       select new
                                       {
                                           e.NombreCompleto,
                                           e.Puesto,
                                           a.Fecha,
                                           a.HoraEntrada,
                                           HoraSalida = a.HoraSalida.HasValue ? a.HoraSalida.Value.ToString("HH:mm") : "Pendiente",
                                           HorasTrabajadas = a.HoraSalida.HasValue ? a.CalcularHorasTrabajadas().ToString("F2") : "En curso"
                                       };

                        foreach (var registro in consulta)
                        {
                            Console.WriteLine($"{registro.NombreCompleto} - {registro.Puesto} | Fecha: {registro.Fecha.ToShortDateString()} | Entrada: {registro.HoraEntrada:HH:mm} | Salida: {registro.HoraSalida} | Horas: {registro.HorasTrabajadas}");
                        }
                        break;

                    case 4:
                        Console.Write("Ingrese Id del empleado: ");
                        int idEmpleado = int.Parse(Console.ReadLine());
                        var asistenciasEmpleado = asistencias.Where(a => a.IdEmpleado == idEmpleado);
                        foreach (var a in asistenciasEmpleado) a.MostrarInfoBasica();
                        break;

                    case 5:
                        Console.Write("Ingrese fecha (yyyy-MM-dd): ");
                        DateTime fecha = DateTime.Parse(Console.ReadLine());
                        var asistenciasFecha = asistencias.Where(a => a.Fecha.Date == fecha.Date);
                        foreach (var a in asistenciasFecha) a.MostrarInfoBasica();
                        break;

                    case 6:
                        var enCurso = asistencias.Where(a => !a.HoraSalida.HasValue);
                        foreach (var a in enCurso) a.MostrarInfoBasica();
                        break;

                    case 7:
                        Console.Write("Ingrese Id de asistencia: ");
                        int idAsistencia = int.Parse(Console.ReadLine());
                        var registroSalida = asistencias.FirstOrDefault(a => a.Id == idAsistencia);
                        if (registroSalida != null)
                        {
                            registroSalida.RegistrarSalida();
                            Console.WriteLine("Salida registrada correctamente.");
                        }
                        else
                        {
                            Console.WriteLine("Asistencia no encontrada.");
                        }
                        break;
                }

            } while (opcion != 8);
        }
    }

}

