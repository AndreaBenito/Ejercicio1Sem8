using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio1Sem8
{
    public partial class Form1 : Form
    {
        Pila _pila = new Pila();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnApilar_Click(object sender, EventArgs e)
        {
            _pila.Apilar(new Libro(int.Parse(txtCodigo.Text), txtNombre.Text, txtISBN.Text, int.Parse(txtPaginas.Text), int.Parse(txtStock.Text), double.Parse(txtPrecio.Text)));
            _pila.Mostrar(dgvLista);

            txtCodigo.Clear();
            txtNombre.Clear();
            txtISBN.Clear();
            txtPaginas.Clear();
            txtStock.Clear();
            txtPrecio.Clear();
        }
    }
}
