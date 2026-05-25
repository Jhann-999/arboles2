using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Caso_practico3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Crud a = new Crud();
            Nodo arbol = null;
            int op = 0;
            do
            {
                Console.WriteLine("------ MENU ------");
                Console.WriteLine("1. Insertar persona");
                Console.WriteLine("2. Mostrar arbol familiar");
                Console.WriteLine("3. Buscar persona por codigo");
                Console.WriteLine("4. Salir");

                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1:
                        Console.Write("Ingrese nombre: ");
                        string nombre = Console.ReadLine();
                        Console.Write("Ingrese edad: ");
                        int edad = int.Parse(Console.ReadLine());
                        arbol = a.InsertarPersona(arbol, nombre, edad);
                        break;
                    case 2:
                        Console.WriteLine("ARBOL FAMILIAR");
                        a.MostrarArbol(arbol);
                        break;
                    case 3:
                        Console.Write("Ingrese codigo a buscar: ");
                        int codigo = int.Parse(Console.ReadLine());
                        a.BuscarPersona(arbol, codigo);
                        break;
                    case 4:
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("Opcion incorrecta");
                        break;
                }
            } while (op != 4);
        }
    }
}
