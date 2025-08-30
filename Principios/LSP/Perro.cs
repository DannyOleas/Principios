using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios.LSP
{
    public class Perro : Animal
    {
        public override void HacerSonido() => Console.WriteLine("Guau!");
    }
}
