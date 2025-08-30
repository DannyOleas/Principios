using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios.OCP
{
    public abstract class CalculadoraBeca
    {
        public abstract decimal Calcular(decimal promedio);
    }
}
