using System;
using System.IO;
using System.Windows.Forms;

namespace _3OLIDTS_DavidVelasco_actividad04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); // Esto es imprescindible
        }

        private void btguardar_Click(object sender, EventArgs e)
        {
            string nombre = tbnombre.Text.Trim();
            string apellidos = tbapellidos.Text.Trim();
            string edad = tbedad.Text.Trim();
            string estatura = tbestatura.Text.Trim();
            string telefono = tbtelefono.Text.Trim();
            string genero = rbmasculino.Checked ? "Masculino" :
                            rbfemenino.Checked ? "Femenino" : "";

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(apellidos) ||
                string.IsNullOrEmpty(edad) || string.IsNullOrEmpty(estatura) ||
                string.IsNullOrEmpty(telefono) || string.IsNullOrEmpty(genero))
            {
                MessageBox.Show("Por favor, llena todos los campos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string datos = $"Nombre: {nombre}\r\nApellido: {apellidos}\r\n" +
                           $"Teléfono: {telefono}\r\nEstatura: {estatura}\r\n" +
                           $"Edad: {edad}\r\nGénero: {genero}\r\n" +
                           "-----------------------------------";

            // Guardar en archivo
            string ruta = @"C:\Users\velas\OneDrive\Desktop\Tercer Semestre\Programacion_Avanzada.txt";
            using (StreamWriter writer = new StreamWriter(ruta, true))
            {
                writer.WriteLine(datos);
            }

            MessageBox.Show("Datos guardados con éxito:\n\n" + datos, "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimpiarCampos();
        }

        private void btlimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            tbnombre.Clear();
            tbapellidos.Clear();
            tbedad.Clear();
            tbestatura.Clear();
            tbtelefono.Clear();
            rbmasculino.Checked = false;
            rbfemenino.Checked = false;
        }
    }
}
