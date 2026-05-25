using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Persona
    {
        public string nomb;
        public string dni;

        public override string ToString()
        {
            return $"Nombre: {nomb}\n" +
                   $"DNI: {dni}\n";
        }
    }
}
