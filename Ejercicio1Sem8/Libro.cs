using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1Sem8
{
    internal class Libro
    {
        public int Codigo, Stock, Paginas;
        public string Nombre, Isbn;
        public double Precio;

        public Libro(int codigo, string nombre, string isbn, int paginas, int stock, double precio)
        {
            this.Codigo = codigo;
            this.Nombre = nombre;
            this.Isbn = isbn;
            this.Paginas = paginas;
            this.Stock = stock;
            this.Precio = precio;
        }
        
    }
}
