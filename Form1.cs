using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace HistorialV3
{
    public partial class Form1 : Form
    {

        List<Historial> lista = new List<Historial>();

        ArchivoHistorial archivo = new ArchivoHistorial();
        public Form1()
        {
            InitializeComponent();
        }

        private void Mostrar()
        {
            lstHistorial.Items.Clear();

            foreach (var item in lista)
            {
                lstHistorial.Items.Add(item.Url);
            }
        }
        private void webView21_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lista = archivo.Leer();

            Mostrar();
        }

        private void textUrl_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string url = textUrl.Text;

            bool existe = lista.Any(x => x.Url == url);

            if (!existe)
            {
                Historial nuevo = new Historial();

                nuevo.Url = url;

                lista.Add(nuevo);

                archivo.Guardar(lista);

                Mostrar();

                textUrl.Clear();
            }
            else
            {
                MessageBox.Show("La URL ya existe");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (lstHistorial.SelectedIndex >= 0)
            {
                lista.RemoveAt(lstHistorial.SelectedIndex);

                archivo.Guardar(lista);

                Mostrar();
            }
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            lista = lista.OrderBy(x => x.Url).ToList();

            archivo.Guardar(lista);

            Mostrar();
        }

        private void lstHistorial_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
