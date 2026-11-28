using System;
using System.Windows.Forms;
using ACTIVIDAD_2._0;

namespace Actividad_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void saludoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmSaludo ventanaSaludo = new frmSaludo();
            ventanaSaludo.ShowDialog();
            this.Show();
        }

        private void datosPersonalesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmDatos ventanaDatos = new frmDatos();
            ventanaDatos.ShowDialog();
            this.Show();
        }

        private void operacionesBásicasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmOperaciones ventanaOp = new frmOperaciones();
            ventanaOp.ShowDialog();
            this.Show();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void salirToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }
    }
}