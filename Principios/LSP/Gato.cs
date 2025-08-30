using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios.LSP
{
    public class Gato : Animal
    {
        public override void HacerSonido() => Console.WriteLine("Miau!");
    }
}
