using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios.SRP
{
    public class Estudiante
    {
        public int Id { get; }
        public string Nombre { get; }
        public string Correo { get; }
        public int Edad { get; }

        public Estudiante(int id, string nombre, string correo, int edad)
        {
            Id = id;
            Nombre = nombre;
            Correo = correo;
            Edad = edad;
        }
    }
}
