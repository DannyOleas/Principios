using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Principios.DIP
{
    public class ServicioEstudiante
    {
        private readonly INotificador _notificador;

        public ServicioEstudiante(INotificador notificador)
        {
            _notificador = notificador;
        }

        public void Registrar(string nombre)
        {
            Console.WriteLine($"Registrando estudiante: {nombre}");
            _notificador.Enviar($"Bienvenido {nombre}");
        }
    }
}
