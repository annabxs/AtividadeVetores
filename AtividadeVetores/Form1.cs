using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AtividadeVetores
{
    public partial class frmmenu : Form
    {
        public frmmenu()
        {
            InitializeComponent();
        }

        private void frmmenu_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void msiexerciciolooping_Click(object sender, EventArgs e)
        {

        }

        private void tmsiexercicio1lo_Click(object sender, EventArgs e)
        {
            Hide();
            frmexercicio1 frmexercicio1lo = new frmexercicio1();
            frmexercicio1lo.Show();

        }

        private void tsmiexercicio2lo_Click(object sender, EventArgs e)
        {
            Hide();
            frmexercicio2 frmexercicio2lo = new frmexercicio2();
            frmexercicio2lo.Show();
        }

        private void tsmiexercicio3lo_Click(object sender, EventArgs e)
        {
            Hide(); 
            frmexercicio3 frmexercicio3lo = new frmexercicio3();
            frmexercicio3lo.Show();
        }

        private void tsmiexercicio1ve_Click(object sender, EventArgs e)
        {
            Hide();
            frmexercicio1ve frmexercicio1ve = new frmexercicio1ve();
            frmexercicio1ve.Show();
        }

        private void tsmiexercicio2ve_Click(object sender, EventArgs e)
        {
            Hide();
            frmexercicio2ve frmexercicio2ve = new frmexercicio2ve();
            frmexercicio2ve.Show();
        }

        private void tsmiexercicio3ve_Click(object sender, EventArgs e)
        {
            Hide(); 
            frmexercicio3ve frmexercicio3ve = new frmexercicio3ve();
            frmexercicio3ve.Show();
        }

        private void tsmisair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
