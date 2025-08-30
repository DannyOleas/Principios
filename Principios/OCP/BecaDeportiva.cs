using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios.OCP
{
    public class BecaDeportiva : CalculadoraBeca
    {
        public override decimal Calcular(decimal promedio)
        {
            return promedio >= 8 ? 500 : 0;
        }
    }
}
