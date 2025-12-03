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
    public partial class frmexercicio2 : Form
    {
        public frmexercicio2()
        {
            InitializeComponent();
        }

        private void btncalcwhile_Click(object sender, EventArgs e)
        {
            int i = 10;
            double ce = 10, fh;
            while (i <= 100)
            {
                i = i + 10;
                fh = (ce * 1.8) + 32;
                ce = i + 0;
                txtf.Text += fh.ToString() + "\r\n";
            }
        }

        private void lbltitulo_Click(object sender, EventArgs e)
        {

        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            txtf.Clear();


        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            Hide();
            frmmenu frmmenu = new frmmenu();
            frmmenu.Show();
        }

        private void btncalcdowhile_Click(object sender, EventArgs e)
        {
            int i = 10;
            double ce = 10, fh;
            do
            {
                i = i + 10;
                fh = (ce * 1.8) + 32;
                ce = i + 0;
                txtf.Text += fh.ToString() + "\r\n";
            }
            while (i <= 100);
        }

        private void btncalcfor_Click(object sender, EventArgs e)
        {
            
            double ce = 10, fh;
            for (int i = 10; i <= 100; i += 10)
            {
                ce = i;
                fh = (ce * 1.8) + 32;
                txtf.Text += fh.ToString() + "\r\n";
            }
        }
    }
}
