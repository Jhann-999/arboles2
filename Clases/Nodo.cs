using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Nodo
    {
        public string Nombres {  get; set; }
        public int Codigo { get; set; }
        public int Edad { get; set; }
        public Nodo izquierda { get; set; }
        public Nodo derecha { get; set; }
    }
}
