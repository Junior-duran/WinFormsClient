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
    public partial class PanelDeDoctol : Form
    {
        private readonly apiClient api;
        private readonly string doctorEmail = "medico.centro.uce@gmail.com"; // TEMP: usar el identificador que manejes
        private readonly System.Windows.Forms.Timer refreshTimer = new() { Interval = 15000 };
        public PanelDeDoctol()
        {
            InitializeComponent();
            api = new apiClient("http://localhost:8081", "http://localhost:8082");
            flowNotificaciones.AutoScroll = true;
            flowNotificaciones.WrapContents = false;
            flowNotificaciones.FlowDirection = FlowDirection.TopDown;

            refreshTimer.Tick += async (_, __) => await CargarNotificaciones();
            refreshTimer.Start();
        }
        private async Task CargarNotificaciones()
        {
            flowNotificaciones.Controls.Clear(); // Limpia las tarjetas anteriores

            var list = await api.GetNotificationsAsync(doctorEmail);
            var ordenadas = list.OrderByDescending(n => n.createdAt).ToList();

            // Resumen
            lblNoLeidasDato.Text = ordenadas.Count(n => !n.read).ToString();
            lblCitasDato.Text = ordenadas.Count(n => (n.title ?? "").ToLower().Contains("cita")).ToString();
            lblInformesDato.Text = ordenadas.Count(n => (n.title ?? "").ToLower().Contains("informe")).ToString();

            // Generar tarjetas visuales
            foreach (var n in ordenadas)
            {
                var tarjeta = CrearTarjetaNotificacion(n);
                flowNotificaciones.Controls.Add(tarjeta);
            }
        }

        private Panel CrearTarjetaNotificacion(NotificationDto n)
        {
            // Panel contenedor
            var panel = new Panel
            {
                Width = flowNotificaciones.ClientSize.Width - 35,
                Height = 80,
                BackColor = n.read ? Color.FromArgb(240, 240, 240) : Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(8)
            };

            // Icono a la izquierda
            var icono = new PictureBox
            {
                Size = new Size(48, 48),
                Location = new Point(10, 15),
                SizeMode = PictureBoxSizeMode.CenterImage,
            };
            panel.Controls.Add(icono);

            // Título
            var lblTitulo = new Label
            {
                Text = n.title,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(70, 10),
                AutoSize = true
            };
            panel.Controls.Add(lblTitulo);

            // Mensaje (una línea resumida)
            var lblMensaje = new Label
            {
                Text = n.message.Length > 60 ? n.message.Substring(0, 60) + "..." : n.message,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                Location = new Point(70, 35),
                ForeColor = Color.DimGray,
                AutoSize = true
            };
            panel.Controls.Add(lblMensaje);

            // Fecha/Hora
            var lblHora = new Label
            {
                Text = n.createdAt.ToLocalTime().ToString("hh:mm tt"),
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = Color.Gray,
                Location = new Point(panel.Width - 80, 10),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            panel.Controls.Add(lblHora);

            // Botón Marcar como leída
            var btnLeer = new Button
            {
                Text = "Marcar leída",
                Size = new Size(100, 28),
                Location = new Point(panel.Width - 220, 40),
                BackColor = Color.FromArgb(59, 130, 246),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLeer.FlatAppearance.BorderSize = 0;
            btnLeer.Click += async (s, e) =>
            {
                await api.MarkAsReadAsync(n.id);
                await CargarNotificaciones();
            };
            panel.Controls.Add(btnLeer);

            // Botón Eliminar
            var btnEliminar = new Button
            {
                Text = "Eliminar",
                Size = new Size(100, 28),
                Location = new Point(panel.Width - 110, 40),
                BackColor = Color.FromArgb(239, 68, 68),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Click += async (s, e) =>
            {
                await api.DeleteNotificationAsync(n.id);
                await CargarNotificaciones();
            };
            panel.Controls.Add(btnEliminar);

            return panel;
        }


        private async void PanelDeDoctol_Load(object sender, EventArgs e)
        {
            await CargarNotificaciones();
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
