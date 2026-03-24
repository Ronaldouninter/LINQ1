using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ1.Clases
{
    public class Asistencia
    {
        public int Id;
        public int IdEmpleado;
        public DateTime Fecha;
        public DateTime HoraEntrada;
        public DateTime? HoraSalida;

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
            if (HoraSalida != null)
            {
                return (HoraSalida.Value - HoraEntrada).TotalHours;
            }
            return 0;
        }

        public void MostrarInfoBasica()
        {
            Console.WriteLine($"Empleado: {IdEmpleado} - Fecha: {Fecha.ToShortDateString()}");
        }
    }
}
