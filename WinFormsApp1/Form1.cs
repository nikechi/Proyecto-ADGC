namespace WinFormsApp1
{
    public partial class Inicio : Form
    {
        public Inicio()
        {
            InitializeComponent();
        }
        private async void MostrarMensaje(string texto, Color color)
        {
            lblMensaje.Text = texto;
            lblMensaje.ForeColor = color;
            lblMensaje.Visible = true;

            await Task.Delay(2000); // espera 2 segundos
            lblMensaje.Visible = false;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Nikechi" && textBox2.Text == "1234")
            {
                MostrarMensaje("Login exitoso", Color.LightGreen);
            }
            else
            {
                MostrarMensaje("Usuario o contraseña incorrectos", Color.Red);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Inicio_Load(object sender, EventArgs e)
        {

        }

        private void nom1_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form2 formRecuperar = new Form2();
            formRecuperar.Show();
        }
    }
}
