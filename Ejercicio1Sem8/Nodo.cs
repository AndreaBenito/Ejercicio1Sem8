using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1Sem8
{
    internal class Nodo
    {
        public Libro dato;
        public Nodo siguiente;

        public Nodo(Libro dato)
        {
            this.dato = dato;
            this.siguiente = null;
        }
    }
}
