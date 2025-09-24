using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TOERÍA_DE_PILAS_SEM4
{
    internal class Pila
    {
        Nodo ulti;
        public Pila()
        {
            ulti = null;
        }
        public void Apilar(int valor)
        {
            Nodo nuevo = new Nodo();
            nuevo.Dato = valor;
            nuevo.Sgnt = ulti;
            ulti = nuevo;
        }
        public void Desapilar()
        {
            if (ulti == null) MessageBox.Show("La pila está vacía.");
            else ulti = ulti.Sgnt;
        }
        public void Listar(ListBox lista)
        {
            Nodo actual = ulti;
            if (actual == null) MessageBox.Show("Pila vacía.");
            while (actual != null)
            {
                lista.Items.Add(actual.Dato);
                actual = actual.Sgnt;
            }
        }
        public bool Buscar(int valor)
        {
            Nodo actual = ulti;
            while (actual != null)
            {
                if(actual.Dato == valor) return true;
                actual = actual.Sgnt;
            }
            return false;
        }
        public void Modificar(int d1, int d2)
        {
            Nodo actual = ulti;
            if (actual == null) MessageBox.Show("Pila vacía.");
            while (actual != null)
            {
                if (actual.Dato == d1) actual.Dato = d2;
                actual = actual.Sgnt;
            }
        }
        public void Contar()
        {
            Nodo actual = ulti;
            int cant = 0;
            if (actual == null) MessageBox.Show("Pila vacía.");
            while (actual != null)
            {
                cant++;
                actual = actual.Sgnt;
            }
            MessageBox.Show($"La pila tiene {cant} elementos.");
        }
        public void LimpiarPila()
        {
            while (ulti != null)
            {
                ulti = ulti.Sgnt;
            }
        }
    }
}
