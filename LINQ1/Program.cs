using LINQ1.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<EMPLEADO> empleados = new List<EMPLEADO>()
        {
            new EMPLEADO(1, "Juan Pérez", "Gerente", new DateTime(2020,1,10)),
            new EMPLEADO(2, "Ana López", "Contador", new DateTime(2021,3,5)),
            new EMPLEADO(3, "Carlos Ruiz", "Programador", new DateTime(2022,6,15)),
            new EMPLEADO(4, "María Torres", "Diseñador", new DateTime(2019,9,20)),
            new EMPLEADO(5, "Luis Gómez", "Soporte", new DateTime(2023,2,1)),
            new EMPLEADO(6, "Sofía Díaz", "RH", new DateTime(2021,11,11))
        };

            List<Asistencia> asistencias = new List<Asistencia>()
        {
            new Asistencia(1,1,DateTime.Today.AddDays(-1),DateTime.Today.AddDays(-1).AddHours(8)),
            new Asistencia(2,2,DateTime.Today.AddDays(-2),DateTime.Today.AddDays(-2).AddHours(9)),
            new Asistencia(3,3,DateTime.Today.AddDays(-3),DateTime.Today.AddDays(-3).AddHours(8)),
            new Asistencia(4,4,DateTime.Today.AddDays(-1),DateTime.Today.AddDays(-1).AddHours(7)),
            new Asistencia(5,5,DateTime.Today,DateTime.Today.AddHours(8)),
            new Asistencia(6,6,DateTime.Today,DateTime.Today.AddHours(9)),
            new Asistencia(7,1,DateTime.Today,DateTime.Today.AddHours(8)),
            new Asistencia(8,3,DateTime.Today.AddDays(-2),DateTime.Today.AddDays(-2).AddHours(10))
        };

            // Registrar algunas salidas
            asistencias[0].HoraSalida = asistencias[0].HoraEntrada.AddHours(8);
            asistencias[1].HoraSalida = asistencias[1].HoraEntrada.AddHours(7);
            asistencias[2].HoraSalida = asistencias[2].HoraEntrada.AddHours(6);

            int opcion;

            do
            {
                Console.WriteLine("\n=== SISTEMA DE ASISTENCIA ===");
                Console.WriteLine("1. Ver empleados");
                Console.WriteLine("2. Ver asistencias");
                Console.WriteLine("3. Ver asistencias completas (JOIN)");
                Console.WriteLine("4. Buscar por empleado");
                Console.WriteLine("5. Buscar por fecha");
                Console.WriteLine("6. Empleados sin salida");
                Console.WriteLine("7. Registrar salida");
                Console.WriteLine("8. Salir");

                Console.Write("Opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        empleados.ForEach(e => e.MostrarInfo());
                        break;

                    case 2:
                        asistencias.ForEach(a => a.MostrarInfoBasica());
                        break;

                    case 3:
                        var join = from a in asistencias
                                   join e in empleados
                                   on a.IdEmpleado equals e.Id
                                   select new
                                   {
                                       e.NombreCompleto,
                                       e.Puesto,
                                       a.Fecha,
                                       a.HoraEntrada,
                                       a.HoraSalida,
                                       Horas = a.HoraSalida != null ? a.CalcularHorasTrabajadas() : -1
                                   };

                        foreach (var item in join)
                        {
                            Console.WriteLine("\nEmpleado: " + item.NombreCompleto);
                            Console.WriteLine("Puesto: " + item.Puesto);
                            Console.WriteLine("Fecha: " + item.Fecha.ToShortDateString());
                            Console.WriteLine("Entrada: " + item.HoraEntrada.ToShortTimeString());

                            Console.WriteLine("Salida: " + (item.HoraSalida != null
                                ? item.HoraSalida.Value.ToShortTimeString()
                                : "Pendiente"));

                            Console.WriteLine("Horas: " + (item.Horas >= 0
                                ? item.Horas.ToString("0.00")
                                : "En curso"));
                        }
                        break;

                    case 4:
                        Console.Write("ID empleado: ");
                        int idEmp = int.Parse(Console.ReadLine());

                        var filtroEmp = asistencias.Where(a => a.IdEmpleado == idEmp);

                        foreach (var a in filtroEmp)
                        {
                            Console.WriteLine($"Fecha: {a.Fecha.ToShortDateString()}");
                        }
                        break;

                    case 5:
                        Console.Write("Fecha (yyyy-mm-dd): ");
                        DateTime fecha = DateTime.Parse(Console.ReadLine());

                        var filtroFecha = asistencias.Where(a => a.Fecha.Date == fecha.Date);

                        foreach (var a in filtroFecha)
                        {
                            Console.WriteLine($"Empleado: {a.IdEmpleado}");
                        }
                        break;

                    case 6:
                        var sinSalida = asistencias.Where(a => a.HoraSalida == null);

                        foreach (var a in sinSalida)
                        {
                            Console.WriteLine($"Empleado {a.IdEmpleado} sigue trabajando");
                        }
                        break;

                    case 7:
                        Console.Write("ID asistencia: ");
                        int idAsis = int.Parse(Console.ReadLine());

                        var asistencia = asistencias.FirstOrDefault(a => a.Id == idAsis);

                        if (asistencia != null)
                        {
                            asistencia.RegistrarSalida();
                            Console.WriteLine("Salida registrada");
                        }
                        break;
                }

            } while (opcion != 8);
        }
    }
}
    

