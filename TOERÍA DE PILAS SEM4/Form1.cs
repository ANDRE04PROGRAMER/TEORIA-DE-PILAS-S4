using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TOERÍA_DE_PILAS_SEM4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Pila p = new Pila();
        private void btnApilar_Click(object sender, EventArgs e)
        {
            if (int.Parse(txtNuevo.Text) > 99 || int.Parse(txtNuevo.Text) < 0) MessageBox.Show("El valor debe ser entero positivo de 2 dígitos.");
            else
            {
                if (p.Buscar(int.Parse(txtNuevo.Text))) MessageBox.Show("El dato ya existe");
                else
                {
                    p.Apilar(int.Parse(txtNuevo.Text));
                    txtNuevo.Clear();
                    txtNuevo.Focus();
                }
            }               
        }

        private void btnDesapilar_Click(object sender, EventArgs e)
        {
            p.Desapilar();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (p.Buscar(int.Parse(txtNuevo.Text))) MessageBox.Show("El dato existe.");
            else MessageBox.Show("El dato no existe.");
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            lstBox.Items.Clear();
            p.Listar(lstBox);
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            p.Modificar(int.Parse(txtNuevo.Text), int.Parse(txtModifica.Text));
            txtNuevo.Clear();
            txtModifica.Clear();
        }

        private void btnContar_Click(object sender, EventArgs e)
        {
            p.Contar();
        }

        private void btnLimpiarPila_Click(object sender, EventArgs e)
        {
            p.LimpiarPila();
        }
    }
}
