using System;
using System.IO;
using System.Windows.Forms;

namespace _3MLIDTS_DamianRamos_04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
            string nombre = txtnombre.Text;
            string apellidos = txtapellidos.Text;
            string edad = txtedad.Text;
            string estatura = txtestatura.Text;
            string telefono = txttelefono.Text;

            string genero = "";

            if (rbhombre.Checked == true)
            {
                genero = "Masculino";
            }

            if (rbmujer.Checked == true)
            {
                genero = "Femenino";
            }

            if (nombre == "" || apellidos == "" || edad == "" ||
                estatura == "" || telefono == "" || genero == "")
            {
                MessageBox.Show("Todos los campos son obligatorios.");
                return;
            }

            string rutaArchivo = "C:\\Users\\HP 650 G4\\Desktop\\programas\\3MLIDTS - DamianRamos - 04.txt";

            string datos = "Nombre: " + nombre + "\r\n" +
                           "Apellidos: " + apellidos + "\r\n" +
                           "Edad: " + edad + "\r\n" +
                           "Estatura: " + estatura + "\r\n" +
                           "Telefono: " + telefono + "\r\n" +
                           "Genero: " + genero + "\r\n" +
                           "----------------------------\r\n";

            try
            {
                StreamWriter escritor = new StreamWriter(rutaArchivo, true);
                escritor.WriteLine(datos);
                escritor.Close();

                MessageBox.Show("Datos guardados correctamente.");
            }
            catch
            {
                MessageBox.Show("Error al guardar el archivo.");
            }
        }

        private void btncancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}