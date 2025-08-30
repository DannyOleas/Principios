using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios.ISP
{

    public class Humano : IComer, ICorrer
    {
        public void Comer() => Console.WriteLine("El humano está comiendo.");
        public void Correr() => Console.WriteLine("El humano está corriendo.");
    }
}
