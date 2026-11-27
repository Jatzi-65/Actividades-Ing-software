using System;
using System.Windows.Forms;

namespace Actividad_1_Parte_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] estadosMexico = {
                "Aguascalientes", "Baja California", "Baja California Sur", "Campeche",
                "Chiapas", "Chihuahua", "Ciudad de México", "Coahuila",
                "Colima", "Durango", "Estado de México", "Guanajuato",
                "Guerrero", "Hidalgo", "Jalisco", "Michoacán",
                "Morelos", "Nayarit", "Nuevo León", "Oaxaca",
                "Puebla", "Querétaro", "Quintana Roo", "San Luis Potosí",
                "Sinaloa", "Sonora", "Tabasco", "Tamaulipas",
                "Tlaxcala", "Veracruz", "Yucatán", "Zacatecas"
            };

            lstEstados.Items.AddRange(estadosMexico);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string horario = "No seleccionado";
            if (rbMatutino.Checked)
            {
                horario = "Matutino";
            }
            {
                horario = "Vespertino";
            }

            string estado = lstEstados.SelectedItem != null
                ? lstEstados.SelectedItem.ToString()
                : "No seleccionado";

            string mensaje = $"Expediente guardado:\n\n" +
                             $"Nombre completo: {txtNombre.Text}\n" +
                             $"Fecha de nacimiento: {txtFechaNacimiento.Text}\n" +
                             $"Dirección: {txtDireccion.Text}\n" +
                             $"Estado: {estado}\n" +
                             $"Horario: {horario}";

            MessageBox.Show(mensaje, "Expediente de alumno", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
