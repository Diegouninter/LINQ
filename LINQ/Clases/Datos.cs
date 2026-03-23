using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ.Clases
{
    internal class Datos
    {
        /// <summary>
        /// DEGM 22/03/2026
        /// ESTA CLASE PROPORCIONA DATOS DE PRUEBA PARA LOS EMPLEADOS Y SUS ASISTENCIAS
        /// </summary>
        /// <returns></returns>
            public static List<Empleados> GetEmpleados()
            {
                return new List<Empleados>
            {
                new Empleados(1, "Ana López", "Recursos Humanos", new DateTime(2020, 5, 10)),
                new Empleados(2, "Carlos Pérez", "Desarrollador", new DateTime(2021, 3, 15)),
                new Empleados(3, "María Torres", "Diseñadora", new DateTime(2019, 7, 1)),
                new Empleados(4, "José Ramírez", "Contador", new DateTime(2018, 11, 20)),
                new Empleados(5, "Lucía Fernández", "Gerente", new DateTime(2017, 1, 5)),
                new Empleados(6, "Miguel Sánchez", "Soporte Técnico", new DateTime(2022, 9, 30))
            };
            }

            public static List<Asistencia> GetAsistencias()
            {
                var asistencias = new List<Asistencia>
            {
                new Asistencia(1, 1, DateTime.Today.AddDays(-1), DateTime.Today.AddDays(-1).AddHours(9)),
                new Asistencia(2, 2, DateTime.Today.AddDays(-2), DateTime.Today.AddDays(-2).AddHours(8)),
                new Asistencia(3, 3, DateTime.Today.AddDays(-3), DateTime.Today.AddDays(-3).AddHours(9)),
                new Asistencia(4, 4, DateTime.Today.AddDays(-4), DateTime.Today.AddDays(-4).AddHours(10)),
                new Asistencia(5, 5, DateTime.Today.AddDays(-5), DateTime.Today.AddDays(-5).AddHours(9)),
                new Asistencia(6, 6, DateTime.Today.AddDays(-6), DateTime.Today.AddDays(-6).AddHours(8)),
                new Asistencia(7, 2, DateTime.Today.AddDays(-1), DateTime.Today.AddDays(-1).AddHours(9)),
                new Asistencia(8, 3, DateTime.Today, DateTime.Today.AddHours(8))
            };

                // Registrar algunas salidas
                asistencias[0].HoraSalida = asistencias[0].HoraEntrada.AddHours(8);
                asistencias[1].HoraSalida = asistencias[1].HoraEntrada.AddHours(7);
                asistencias[2].HoraSalida = asistencias[2].HoraEntrada.AddHours(9);

                return asistencias;
            }
        }
    }

