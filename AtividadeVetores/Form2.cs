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
    public partial class frmexercicio1 : Form
    {
        public frmexercicio1()
        {
            InitializeComponent();
        }
        
        private void btncalcwhile_Click(object sender, EventArgs e)
        {
            int i = 1;
            double num, result;
            num = Convert.ToDouble(txtnum.Text);
            if (num >= 10)
            {
                MessageBox.Show("Valor Inválido! Digite um número menor que 10.");
            }
            else
            {
                while (i <= 10)
                {
                    result = num * i;
                    i++;
                    txttabuada.Text += result.ToString() + "\r\n";
                }
            }
           
        } 
    

        private void btncalcdowhile_Click(object sender, EventArgs e)
        {
            int i = 1;
            double num, result;
            num = Convert.ToDouble(txtnum.Text);
            if (num >= 10)
            {
                MessageBox.Show("Valor Inválido! Digite um número menor que 10.");
            }
            else
            {
                do
                {
                    result = num * i;
                    i++;
                    txttabuada.Text += result.ToString() + "\r\n";
                } while (i <= 10);
            }
        }

        private void btncalcfor_Click(object sender, EventArgs e)
        {
            int i = 1;
            double num, result;
            num = Convert.ToDouble(txtnum.Text);
            if (num >= 10)
            {
                MessageBox.Show("Valor Inválido! Digite um número menor que 10.");
            }
            else
            {
                for (i = 1; i <= 10; i++)
                {
                    result = num * i;
                    txttabuada.Text += result.ToString() + "\r\n";
                }
            }
        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            txtnum.Clear();
            txttabuada.Clear();
            txtnum.Focus();
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            Hide();
            frmmenu frmmenu = new frmmenu();
            frmmenu.Show();
        }

        private void txtnum_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
