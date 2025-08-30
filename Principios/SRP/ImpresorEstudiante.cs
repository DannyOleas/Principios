using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios.SRP
{
    public class ImpresorEstudiante
    {
        public void Imprimir(Estudiante estudiante)
        {
            Console.WriteLine("=== Ficha del Estudiante ===");
            Console.WriteLine($"Id: {estudiante.Id}");
            Console.WriteLine($"Nombre: {estudiante.Nombre}");
            Console.WriteLine($"Correo: {estudiante.Correo}");
            Console.WriteLine($"Edad: {estudiante.Edad}");
            Console.WriteLine("============================");
        }
    }
}
