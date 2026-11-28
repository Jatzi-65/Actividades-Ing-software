using System;
using System.Windows.Forms;

namespace ACTIVIDAD_2._0
{
    public partial class frmDatos : Form
    {
        public frmDatos()
        {
            InitializeComponent();
        }

        private void frmDatos_Load(object sender, EventArgs e)
        {
            // Opciones de la pestaña 1 (Datos Personales)
            cmbEstadoCivil.Items.AddRange(new string[] {
                "Soltero", "Casado", "Divorciado", "Viudo"
            });

            // Opciones de la pestaña 2 (Datos clínicos)
            cmbEnfermedad.Items.AddRange(new string[] {
                "Ninguna", "Diabetes", "Hipertensión", "Asma", "Gastritis", "Otra"
            });

            cmbAlergia.Items.AddRange(new string[] {
                "Ninguna", "Polen", "Polvo", "Penicilina", "Mariscos", "Otra"
            });

            cmbOperacion.Items.AddRange(new string[] {
                "Ninguna", "Apéndice", "Amígdalas", "Vesícula", "Fractura", "Otra"
            });

            cmbEjercicio.Items.AddRange(new string[] {
                "Ninguno", "Gimnasio / Pesas", "Correr", "Natación", "Fútbol", "Ciclismo"
            });
        }

        private void btnGuardar1_Click(object sender, EventArgs e)
        {
            string sexo = rbHombre.Checked ? "Hombre" : (rbMujer.Checked ? "Mujer" : "No especificado");
            string resumen = $"Datos Personales:\n\n" +
                             $"Nombre: {txtNombre.Text} {txtApellido.Text}\n" +
                             $"Dirección: {txtDireccion.Text}, {txtCiudad.Text}\n" +
                             $"Fecha de Nacimiento: {dtpFechaNacimiento.Value.ToShortDateString()}\n" +
                             $"Estado civil: {cmbEstadoCivil.Text}\n" +
                             $"Sexo: {sexo}";

            MessageBox.Show(resumen, "Información personal", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnGuardar2_Click(object sender, EventArgs e)
        {
            string p1 = rbEnfermedadSi.Checked ? $"Sí ({cmbEnfermedad.Text})" : "No";
            string p2 = rbAlergiaSi.Checked ? $"Sí ({cmbAlergia.Text})" : "No";
            string p3 = rbOperacionSi.Checked ? $"Sí ({cmbOperacion.Text})" : "No";
            string p4 = rbEjercicioSi.Checked ? $"Sí ({cmbEjercicio.Text})" : "No";
            string p5 = rbDepresionSi.Checked ? "Sí" : "No";

            string resumenClinico = $"Datos Clínicos:\n\n" +
                                    $"1. Enfermedad: {p1}\n" +
                                    $"2. Alergias: {p2}\n" +
                                    $"3. Operaciones: {p3}\n" +
                                    $"4. Ejercicio: {p4}\n" +
                                    $"5. Depresión: {p5}";

            MessageBox.Show(resumenClinico, "Datos clínicos", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRegresar1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRegresar2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}