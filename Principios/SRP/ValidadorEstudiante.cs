using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Principios.SRP
{
    public class ValidadorEstudiante
    {
        public bool EsValido(Estudiante estudiante, out List<string> errores)
        {
            errores = new List<string>();

            if (estudiante.Id <= 0)
                errores.Add("El Id debe ser mayor a 0.");

            if (string.IsNullOrWhiteSpace(estudiante.Nombre))
                errores.Add("El nombre es obligatorio.");

            if (estudiante.Edad < 16 || estudiante.Edad > 100)
                errores.Add("La edad debe estar entre 16 y 100.");

            if (!Regex.IsMatch(estudiante.Correo ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                errores.Add("El correo no es válido.");

            return errores.Count == 0;
        }
    }
}
