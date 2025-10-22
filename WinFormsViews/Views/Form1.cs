using System;
using System.Drawing;
using System.Windows.Forms;

// Asegúrate que este namespace sea 'WinFormsViews'
namespace WinFormsViews
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // --- Evento Load: Se ejecuta 1 vez cuando el formulario carga ---
        private void Form1_Load(object sender, EventArgs e)
        {
            // Llama a nuestro método para centrar todo al iniciar
            CentrarControles();
        }

        // --- Evento Resize: Se ejecuta CADA VEZ que cambias el tamaño de la ventana ---
        private void Form1_Resize(object sender, EventArgs e)
        {
            // Llama a nuestro método para volver a centrar todo
            CentrarControles();
        }

        /// <summary>
        /// Nuestro método personalizado para calcular y aplicar el centrado.
        /// </summary>
        private void CentrarControles()
        {
            /* * NOTA: Si cambiaste los 'Name' de tus controles en el diseñador,
             * debes actualizarlos aquí también.
             */

            // --- 1. Centrado Horizontal ---
            // (Ancho de la ventana - Ancho del control) / 2
            panelLogin.Left = (this.ClientSize.Width - panelLogin.Width) / 2;
            pictureBoxLogo.Left = (this.ClientSize.Width - pictureBoxLogo.Width) / 2;


            // --- 2. Centrado Vertical ---
            int paddingVertical = 20; // Espacio entre controles

            // Calcular la altura total de todo el contenido
            int alturaTotal = pictureBoxLogo.Height + panelLogin.Height + (paddingVertical * 3);

            // Calcular la posición Y inicial (el margen superior)
            int posY_Inicial = (this.ClientSize.Height - alturaTotal) / 2;

            // Evitar que se salga por arriba si la ventana es muy pequeña
            if (posY_Inicial < 10) posY_Inicial = 10;

            // Aplicar las posiciones 'Top' (Y)
            pictureBoxLogo.Top = posY_Inicial;
            panelLogin.Top = pictureBoxLogo.Bottom + paddingVertical;

        }

        private void pictureBoxLogo_Click(object sender, EventArgs e)
        {

        }

        private void lblFooter_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUser.Text.Trim().ToLower();
            string contrasena = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contrasena))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validaciones
            if (usuario == "doctor" && contrasena == "12345")
            {
                MessageBox.Show("Bienvenido Doctor", "Acceso correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);

                PanelDeDoctol formDoctor = new ();
                formDoctor.Show();
                this.Hide();
            }
            else if (usuario == "recepcion" && contrasena == "12345")
            {
                MessageBox.Show("Bienvenido Recepcionista", "Acceso correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);

                AgendarNuevaCitas formRecepcion = new ();
                formRecepcion.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /* * Aquí puedes agregar los eventos de tus botones, por ejemplo:
         * * private void btnLogin_Click(object sender, EventArgs e)
         * {
         * MessageBox.Show("¡Hiciste clic en Iniciar Sesión!");
         * }
         * * (Para crear este evento, solo haz doble clic en el botón en el diseñador)
        */
    }
}