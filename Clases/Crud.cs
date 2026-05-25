using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Crud
    {
        Random rnd = new Random();
        public Nodo InsertarPersona(Nodo raiz, string nombre, int edad)
        {
            int codigo = rnd.Next(1000, 9999);

            Nodo nuevo = new Nodo();
            nuevo.Codigo = codigo;
            nuevo.Nombres = nombre;
            nuevo.Edad = edad;

            if (raiz == null)
            {
                return nuevo;
            }

            Nodo actual = raiz;

            while (true)
            {
                if (codigo < actual.Codigo)
                {
                    if (actual.izquierda == null)
                    {
                        actual.izquierda = nuevo;
                        break;
                    }

                    actual = actual.izquierda;
                }
                else
                {
                    if (actual.derecha == null)
                    {
                        actual.derecha = nuevo;
                        break;
                    }

                    actual = actual.derecha;
                }
            }

            Console.WriteLine("Persona registrada correctamente");
            Console.WriteLine("Codigo generado: " + codigo);

            return raiz;
        }
        public void MostrarArbol(Nodo raiz, int nivel = 0)
        {
            if (raiz != null)
            {
                MostrarArbol(raiz.derecha, nivel + 1);

                for (int i = 0; i < nivel; i++)
                {
                    Console.Write("   ");
                }

                Console.WriteLine(
                    "Codigo: " + raiz.Codigo +
                    " Nombre: " + raiz.Nombres +
                    " Edad: " + raiz.Edad
                );

                MostrarArbol(raiz.izquierda, nivel + 1);
            }
        }
        public void BuscarPersona(Nodo raiz, int codigo)
        {
            if (raiz == null)
            {
                Console.WriteLine("Persona no encontrada");
                return;
            }

            if (raiz.Codigo == codigo)
            {
                Console.WriteLine("Persona encontrada");
                Console.WriteLine("Codigo: " + raiz.Codigo);
                Console.WriteLine("Nombre: " + raiz.Nombres);
                Console.WriteLine("Edad: " + raiz.Edad);
            }
            else if (codigo < raiz.Codigo)
            {
                BuscarPersona(raiz.izquierda, codigo);
            }
            else
            {
                BuscarPersona(raiz.derecha, codigo);
            }
        }
    }
}
