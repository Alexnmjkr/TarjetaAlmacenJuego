using System;
using System.Windows.Forms;

namespace TarjetaAlmacenJuego
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void btnJugar_Click(object sender, EventArgs e)
        {
            int nivel = 1;
            if (rbNivel2.Checked) nivel = 2;
            if (rbNivel3.Checked) nivel = 3;

            var formJuego = new FormJuego(nivel);
            formJuego.ShowDialog();
        }

        private void btnVerEjemplo_Click(object sender, EventArgs e)
        {
            var formTarjeta = new FormTarjeta();
            formTarjeta.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}