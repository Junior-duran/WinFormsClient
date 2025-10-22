using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsViews.Models;
using WinFormsViews.Services;

namespace WinFormsViews
{
    public partial class AgendarNuevaCitas : Form
    {
        private readonly apiClient api;
        public AgendarNuevaCitas()
        {
            InitializeComponent();
            api = new apiClient("http://localhost:8081", "http://localhost:8082");

            // horas de ejemplo
            cmbHora.Items.AddRange(new[] { "09:00", "10:00", "11:30", "14:00" });
            cmbHora.SelectedIndex = 0;
            dtpDia.Format = DateTimePickerFormat.Custom;
            dtpDia.CustomFormat = "yyyy-MM-dd";
        }

        private async void btnAgendar_Click(object sender, EventArgs e)
        {
            var req = new CitaEmailRequest
            {
                pacienteNombre = txtApellido.Text.Trim(),
                pacienteApellido = txtApellido.Text.Trim(),
                to = txtEmail.Text.Trim(),
                fecha = dtpDia.Value.ToString("yyyy-MM-dd"),
                hora = (cmbHora.SelectedItem?.ToString() ?? "09:00")
            };

            try
            {
                await api.SendAppointmentEmailAsync(req); // esto también crea la notificación
                MessageBox.Show("Cita confirmada. Correo enviado y notificación creada.",
                    "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Fallo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario()
        {
            txtApellido.Clear();
            txtApellido.Clear();
            // txtEmail.Clear(); // lo puedes mantener para seguir creando citas a la misma persona
            cmbHora.SelectedIndex = 0;
            dtpDia.Value = DateTime.Today;
            txtEmail.Clear();
        }

        private void AgendarNuevaCitas_Load(object sender, EventArgs e)
        {

        }

        private void linkCerrarSesion_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "¿Desea cerrar sesión?",
        "Confirmación",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Close();
            }
        }
    }
}
