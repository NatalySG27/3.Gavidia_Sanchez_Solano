using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int op;

            Cola cola1 = new Cola();
            Cola cola2 = new Cola();
            Cola colaFinal = new Cola();

            do
            {
                Console.Clear();

                Console.WriteLine("=========== MENU ===========");
                Console.WriteLine("1. Encolar persona en Cola 1");
                Console.WriteLine("2. Encolar persona en Cola 2");
                Console.WriteLine("3. Mostrar Cola 1");
                Console.WriteLine("4. Mostrar Cola 2");
                Console.WriteLine("5. Unir colas intercalando");
                Console.WriteLine("6. Mostrar Cola Final");
                Console.WriteLine("0. Salir");
                Console.Write("Ingrese opcion: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1:
                        Persona p1 = new Persona();

                        Console.Write("Nombre: ");
                        p1.nomb = Console.ReadLine();

                        Console.Write("DNI: ");
                        p1.dni = Console.ReadLine();

                        cola1.Encolar(p1);

                        Console.WriteLine("Persona agregada a Cola 1");
                        break;

                    case 2:
                        Persona p2 = new Persona();

                        Console.Write("Nombre: ");
                        p2.nomb = Console.ReadLine();

                        Console.Write("DNI: ");
                        p2.dni = Console.ReadLine();

                        cola2.Encolar(p2);

                        Console.WriteLine("Persona agregada a Cola 2");
                        break;

                    case 3:
                        Console.WriteLine("=== COLA 1 ===");
                        cola1.MostrarCola();
                        break;

                    case 4:
                        Console.WriteLine("=== COLA 2 ===");
                        cola2.MostrarCola();
                        break;

                    case 5:

                        while (!cola1.Vacia() || !cola2.Vacia())
                        {
                            if (!cola1.Vacia())
                            {
                                colaFinal.Encolar(cola1.Desencolar());
                            }

                            if (!cola2.Vacia())
                            {
                                colaFinal.Encolar(cola2.Desencolar());
                            }
                        }

                        Console.WriteLine("Colas unidas correctamente");
                        break;

                    case 6:
                        Console.WriteLine("=== COLA FINAL ===");
                        colaFinal.MostrarCola();
                        break;

                    case 0:
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opción incorrecta");
                        break;
                }

                Console.ReadKey();

            } while (op != 0);
        }
    }
}
