using System;
using System.Windows.Forms;

namespace Actividad_2
{
    public partial class frmOperaciones : Form
    {
        public frmOperaciones()
        {
            InitializeComponent();
        }

        private bool ObtenerNumeros(out double n1, out double n2, out double n3,
                                    out double n4, out double n5, out double n6)
        {
            bool ok1 = double.TryParse(txtNum1.Text, out n1);
            bool ok2 = double.TryParse(txtNum2.Text, out n2);
            bool ok3 = double.TryParse(txtNum3.Text, out n3);
            bool ok4 = double.TryParse(txtNum4.Text, out n4);
            bool ok5 = double.TryParse(txtNum5.Text, out n5);
            bool ok6 = double.TryParse(txtNum6.Text, out n6);

            if (!ok1 || !ok2 || !ok3 || !ok4 || !ok5 || !ok6)
            {
                MessageBox.Show("Ingresa números válidos en las 6 casillas.",
                    "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnSuma_Click(object sender, EventArgs e)
        {
            if (ObtenerNumeros(out double n1, out double n2, out double n3, out double n4, out double n5, out double n6))
            {
                txtResultado.Text = (n1 + n2 + n3 + n4 + n5 + n6).ToString();
            }
        }

        private void btnResta_Click(object sender, EventArgs e)
        {
            if (ObtenerNumeros(out double n1, out double n2, out double n3, out double n4, out double n5, out double n6))
            {
                txtResultado.Text = (n1 - n2 - n3 - n4 - n5 - n6).ToString();
            }
        }

        private void btnMultiplicacion_Click(object sender, EventArgs e)
        {
            if (ObtenerNumeros(out double n1, out double n2, out double n3, out double n4, out double n5, out double n6))
            {
                txtResultado.Text = (n1 * n2 * n3 * n4 * n5 * n6).ToString();
            }
        }

        private void btnDivision_Click(object sender, EventArgs e)
        {
            if (ObtenerNumeros(out double n1, out double n2, out double n3, out double n4, out double n5, out double n6))
            {
                if (n2 == 0 || n3 == 0 || n4 == 0 || n5 == 0 || n6 == 0)
                {
                    MessageBox.Show("No se puede dividir entre cero.", "Error matemático",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                txtResultado.Text = (n1 / n2 / n3 / n4 / n5 / n6).ToString("F4");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNum1.Clear();
            txtNum2.Clear();
            txtNum3.Clear();
            txtNum4.Clear();
            txtNum5.Clear();
            txtNum6.Clear();
            txtResultado.Clear();
            txtNum1.Focus();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}