using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios.DIP
{
    public class NotificadorEmail : INotificador
    {
        public void Enviar(string mensaje) => Console.WriteLine($"Enviando email: {mensaje}");
    }
}
