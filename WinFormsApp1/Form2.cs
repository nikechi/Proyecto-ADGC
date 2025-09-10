using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        private async void MostrarMensaje(string texto, Color color)
        {
            label3.Text = texto;
            label3.ForeColor = color;
            label3.Visible = true;

            await Task.Delay(2000); // espera 2 segundos
            label3.Visible = false;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            MessageBox.Show("Aceptaste los términos y condiciones");
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            MessageBox.Show("Has seleccionado la opción 1");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == textBox2.Text)
            {
        
              MostrarMensaje("Nueva contraseña exitosa", Color.LightGreen);
            }
            else
            {
                MostrarMensaje("Las contraseñas no coinciden, intente nuevamente", Color.Red);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
