using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ColaCircular
{
    public partial class Form1 : Form
    {
        ColaCircular cola = new ColaCircular(5);
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnEncolar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtElemento.Text, out int valor))
            {
                cola.Encolar(valor);
                txtElemento.Clear();
                MostrarCola();
            }
            else
            {
                MessageBox.Show("PORFAVOR INGRSR NUMERO VALIDO");
            }
        }

        private void btnDesencolar_Click(object sender, EventArgs e)
        {
            cola.Desencolar();
            MostrarCola();

        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            MostrarCola();
        }
        private void MostrarCola()
        {
            lstCola.Items.Clear();
            int[] elementos = cola.ObtenerElementos();
            int frenteActual = cola.frente;
            int tamaño = cola.tamaño;
            for (int i = 0:i < elemntos.Length;i++)
            {
                int indiceReal = (frenteActual + i) % tamaño;
                lstCola.Items.Add($"Indice [{indiceReal}] Valor:{elementos[i]}");
            }
            if (elementos.Length == 0)
                lstCola.Items.Add("La cola esta vacia.");
        }
    }
}
    

    

