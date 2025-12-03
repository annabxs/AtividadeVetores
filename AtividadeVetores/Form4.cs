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
    public partial class frmexercicio3 : Form
    {
        public frmexercicio3()
        {
            InitializeComponent();
        }

        private void frmexercicio3_Load(object sender, EventArgs e)
        {

        }
        double areatotal = 0.0, largura = 0.0, comprimento = 0.0, area = 0.0;

        private void txtqtdcom_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            txtlarg.Clear();
            txtcomp.Clear();
            txtarea.Clear();
            txtareatotal.Clear();
            txtlarg.Focus();
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            Hide();
            frmmenu frmmenu = new frmmenu();
            frmmenu.Show();
        }

        private void lblareacom_Click(object sender, EventArgs e)
        {

        }

        DialogResult resultado = DialogResult.Yes;
        private void btncalcwhile_Click(object sender, EventArgs e)
        {
            largura = Convert.ToDouble(txtlarg.Text);
            comprimento = Convert.ToDouble(txtcomp.Text);
            area = largura * comprimento;
            areatotal += area;
            txtarea.Text += area.ToString() + "\r\n";

            resultado = MessageBox.Show("Deseja calcular a área de outro comodo?", "Continuar", MessageBoxButtons.YesNo);
            if (resultado == DialogResult.Yes)
            {
                txtlarg.Clear();
                txtcomp.Clear();
                txtarea.Clear();
                txtlarg.Focus();
            }
            else if (resultado == DialogResult.No)
            {
                txtareatotal.Text = areatotal.ToString();
            }
        }
    }
}

