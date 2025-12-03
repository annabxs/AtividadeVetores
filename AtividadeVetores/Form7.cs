using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AtividadeVetores
{
    public partial class frmexercicio3ve : Form
    {
        public frmexercicio3ve()
        {
            InitializeComponent();
        }

        int[] A = new int[30];
        int[] B = new int[30];
        int i = 0, x, j = 0;

        private void btnbuscar_Click(object sender, EventArgs e)
        {
            int valorProcurado = int.Parse(txtbusca.Text);
            int posicao = Array.IndexOf(B, valorProcurado);

            if (posicao >= 0)
            {
                int valorOriginal = B[posicao];
                txtelemento.Text = "Valor encontrado na posição: " + posicao + "\r\n Valor original digitado: " + valorOriginal;
            }
            else
            {
                txtelemento.Text = "Valor não encontrado.";
            }
        }

        private void btnlimparbusca_Click(object sender, EventArgs e)
        {
            txtbusca.Clear();
            txtelemento.Clear();
            txtbusca.Focus();
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            Hide();
            frmmenu menu = new frmmenu();
            menu.Show();
        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            txtcubo.Clear();
            txtdigit.Clear();
            txtvalores.Clear();
            txtvalores.Focus();
            btncalcular.Enabled = true;
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            if (i < 30)
            {
                x = int.Parse(txtvalores.Text);
                A[i] = x;
                txtdigit.Text = String.Concat(txtdigit.Text, "\r\n", A[i]);
                txtvalores.Clear();
                txtvalores.Focus();
                i++;

                if (i == 30)
                {
                    for (j = 0; j < 30; j++)
                    {
                        B[j] = A[j] * A[j] * A[j];
                        txtcubo.Text += "\r\n" + B[j];

                    }
                    btncalcular.Enabled = false;
                }
            }
        }
    }
}

