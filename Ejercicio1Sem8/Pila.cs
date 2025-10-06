using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio1Sem8
{
    internal class Pila
    {
        public int tope, limite;
        public Nodo inicio, fin;

        public Pila()
        {
            inicio = fin = null;
            tope = 0;
            limite = 10;
        }

        public bool estaLlena()
        {
            return (tope == limite);
        }

        public void Apilar(Libro dato)
        {
            if (!estaLlena())
            {
                Nodo aux = new Nodo(dato);
                if (inicio == null)
                {
                    inicio = fin = aux;
                }
                else
                {
                    fin.siguiente = aux;
                    fin = aux;
                }
                tope++;
            }
        }

        public void Mostrar(DataGridView dataGridView)
        {
            dataGridView.Rows.Clear();
            Nodo actual = inicio;
            while (actual != null)
            {
                Libro dato = actual.dato;
                dataGridView.Rows.Add(
                    dato.Codigo,
                    dato.Nombre,
                    dato.Isbn,
                    dato.Paginas,
                    dato.Stock,
                    dato.Precio
                );
                actual = actual.siguiente;
            }

        }
    }
}
