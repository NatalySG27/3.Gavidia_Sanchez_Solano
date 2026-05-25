using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Cola
    {
        Nodo frente = null;
        Nodo final = null;

        public void Encolar(Persona p)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = p;

            if (frente == null)
            {
                frente = nuevo;
                final = nuevo;
            }
            else
            {
                final.sig = nuevo;
                final = nuevo;
            }
        }

        public Persona Desencolar()
        {
            Persona p = null;

            if (frente != null)
            {
                p = frente.dato;
                frente = frente.sig;

                if (frente == null)
                {
                    final = null;
                }
            }
            return p;
        }

        public bool Vacia()
        {
            return frente == null;
        }

        public void MostrarCola()
        {
            Console.WriteLine("======== FRENTE ========");

            Nodo temp = frente;

            while (temp != null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.sig;
            }

            Console.WriteLine("======== FINAL ========");
        }
    }
}
