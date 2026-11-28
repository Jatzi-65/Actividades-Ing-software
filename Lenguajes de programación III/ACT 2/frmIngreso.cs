using System;
using System.Windows.Forms;
using ACTIVIDAD_2._0;

namespace Actividad_2
{
    public partial class frmIngreso : Form
    {
        public frmIngreso()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (txtContrasena.Text == "1234")
            {
                this.Hide();
                Form1 menu = new Form1();
                menu.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Contraseña incorrecta. Intenta de nuevo.", "Acceso denegado",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtContrasena.Clear();
                txtContrasena.Focus();
            }
        }
    }
}