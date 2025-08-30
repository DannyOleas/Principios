using System;
using System.Collections.Generic;

// SRP
using Principios.SRP;

// OCP
using Principios.OCP;

// LSP
using Principios.LSP;

// ISP
using Principios.ISP;

// DIP
using Principios.DIP;

namespace Principios
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("===== DEMO PRINCIPIOS SOLID =====");

            // ===== SRP =====
            var estudiante = new Estudiante(1, "Danny Oleas", "ana@example.com", 33);
            var validador = new ValidadorEstudiante();
            if (validador.EsValido(estudiante, out List<string> errores))
            {
                new ImpresorEstudiante().Imprimir(estudiante);
            }
            else
            {
                Console.WriteLine("Errores de validación:");
                errores.ForEach(e => Console.WriteLine($"- {e}"));
            }

            // ===== OCP =====
            CalculadoraBeca beca = new BecaAcademica();
            Console.WriteLine($"Beca académica: {beca.Calcular(9.5m)}");
            beca = new BecaDeportiva();
            Console.WriteLine($"Beca deportiva: {beca.Calcular(8.2m)}");

            // ===== LSP =====
            Animal perro = new Perro();
            Animal gato = new Gato();
            perro.HacerSonido();
            gato.HacerSonido();

            // ===== ISP =====
            var humano = new Humano();
            humano.Comer();
            humano.Correr();

            // ===== DIP =====
            var servicio = new ServicioEstudiante(new NotificadorEmail());
            servicio.Registrar("Danny Oleas");

            Console.WriteLine("===== FIN DEMO =====");
        }
    }
}
