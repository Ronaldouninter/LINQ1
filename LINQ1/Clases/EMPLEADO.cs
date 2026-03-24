using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ1.Clases
{
    public class EMPLEADO
    {
        public int Id;
        public string NombreCompleto;
        public string Puesto;
        public DateTime FechaIngreso;

        public EMPLEADO(int id, string nombre, string puesto, DateTime fechaIngreso)
        {
            Id = id;
            NombreCompleto = nombre;
            Puesto = puesto;
            FechaIngreso = fechaIngreso;
        }

        public void MostrarInfo()
        {
            Console.WriteLine($"ID: {Id} - {NombreCompleto} - {Puesto} - Ingreso: {FechaIngreso.ToShortDateString()}");
        }
    }
}

