using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace ColaCircular
{
    public class ColaCircular
    {
        private int[] cola;
        private int frente;
        private int final;
        private int tamaño;
        private int cantidad;

        public ColaCircular(int tamaño)
        {
            this.tamaño = tamaño;
            cola = new int[tamaño];
            frente = 0;
            final = -1;
            cantidad = 0;
        }

        public void Encolar(int elemento)
        {
            if (EstaLlena())
            {
                MessageBox.Show(" La cola está llena.");
                return;
            }

            final = (final + 1) % tamaño;
            cola[final] = elemento;
            cantidad++;
            MessageBox.Show($"Elemento {elemento} encolado.");
        }

        public void Desencolar()
        {
            if (EstaVacia())
            {
                MessageBox.Show(" La cola está vacía.");
                return;
            }

            int elemento = cola[frente];
            frente = (frente + 1) % tamaño;
            cantidad--;
            MessageBox.Show($"Elemento {elemento} desencolado.");
        }

        public int[] ObtenerElementos()
        {
            int[] elementos = new int[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                elementos[i] = cola[(frente + i) % tamaño];
            }
            return elementos;
        }

        private bool EstaVacia()
        {
            return cantidad == 0;
        }

        private bool EstaLlena()
        {
            return cantidad == tamaño;
        }
    }
}
