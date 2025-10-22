namespace WinFormsViews // Asegúrate que este sea tu namespace
{
    // CAMBIO 1: Nombre de la clase actualizado
    partial class PanelDeDoctol
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PanelDeDoctol));
            picLogo = new PictureBox();
            lblTitle = new Label();
            lblSubtitle = new Label();
            linkCerrarSesion = new LinkLabel();
            panelResumen = new Panel();
            lblResumenTitulo = new Label();
            panelCitas = new Panel();
            lblCitasDato = new Label();
            lblCitasTitulo = new Label();
            picCitasIcon = new PictureBox();
            panelNoLeidas = new Panel();
            lblNoLeidasDato = new Label();
            lblNoLeidasTitulo = new Label();
            picNoLeidasIcon = new PictureBox();
            panelInformes = new Panel();
            lblInformesDato = new Label();
            lblInformesTitulo = new Label();
            picInformesIcon = new PictureBox();
            panelNotificaciones = new Panel();
            lblNotificacionesTitulo = new Label();
            lblNuevasBadge = new Label();
            flowLayoutPanelNotificaciones = new FlowLayoutPanel();
            panelNotif1 = new Panel();
            lblNotif1Hora = new Label();
            lblNotif1Titulo = new Label();
            picNotif1Icon = new PictureBox();
            panelNotif2 = new Panel();
            lblNotif2Hora = new Label();
            lblNotif2Titulo = new Label();
            picNotif2Icon = new PictureBox();
            panelNotif3 = new Panel();
            lblNotif3Hora = new Label();
            lblNotif3Titulo = new Label();
            picNotif3Icon = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            panelResumen.SuspendLayout();
            panelCitas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCitasIcon).BeginInit();
            panelNoLeidas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picNoLeidasIcon).BeginInit();
            panelInformes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picInformesIcon).BeginInit();
            panelNotificaciones.SuspendLayout();
            flowLayoutPanelNotificaciones.SuspendLayout();
            panelNotif1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picNotif1Icon).BeginInit();
            panelNotif2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picNotif2Icon).BeginInit();
            panelNotif3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picNotif3Icon).BeginInit();
            SuspendLayout();
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.DodgerBlue;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(25, 19);
            picLogo.Margin = new Padding(3, 4, 3, 4);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(61, 50);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(92, 19);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(170, 28);
            lblTitle.TabIndex = 5;
            lblTitle.Text = "Panel del Doctor";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Location = new Point(92, 49);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(185, 20);
            lblSubtitle.TabIndex = 4;
            lblSubtitle.Text = "Centro Médico Punta Cana";
            // 
            // linkCerrarSesion
            // 
            linkCerrarSesion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            linkCerrarSesion.AutoSize = true;
            linkCerrarSesion.Font = new Font("Segoe UI", 10F);
            linkCerrarSesion.Location = new Point(990, 31);
            linkCerrarSesion.Name = "linkCerrarSesion";
            linkCerrarSesion.Size = new Size(109, 23);
            linkCerrarSesion.TabIndex = 3;
            linkCerrarSesion.TabStop = true;
            linkCerrarSesion.Text = "Cerrar sesión";
            // 
            // panelResumen
            // 
            panelResumen.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panelResumen.BackColor = Color.White;
            panelResumen.Controls.Add(lblResumenTitulo);
            panelResumen.Controls.Add(panelCitas);
            panelResumen.Controls.Add(panelNoLeidas);
            panelResumen.Controls.Add(panelInformes);
            panelResumen.Location = new Point(25, 112);
            panelResumen.Margin = new Padding(3, 4, 3, 4);
            panelResumen.Name = "panelResumen";
            panelResumen.Size = new Size(300, 812);
            panelResumen.TabIndex = 1;
            // 
            // lblResumenTitulo
            // 
            lblResumenTitulo.AutoSize = true;
            lblResumenTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblResumenTitulo.Location = new Point(20, 25);
            lblResumenTitulo.Name = "lblResumenTitulo";
            lblResumenTitulo.Size = new Size(205, 32);
            lblResumenTitulo.TabIndex = 0;
            lblResumenTitulo.Text = "Resumen del Día";
            // 
            // panelCitas
            // 
            panelCitas.BackColor = Color.FromArgb(230, 242, 255);
            panelCitas.Controls.Add(lblCitasDato);
            panelCitas.Controls.Add(lblCitasTitulo);
            panelCitas.Controls.Add(picCitasIcon);
            panelCitas.Location = new Point(25, 88);
            panelCitas.Margin = new Padding(3, 4, 3, 4);
            panelCitas.Name = "panelCitas";
            panelCitas.Size = new Size(250, 125);
            panelCitas.TabIndex = 0;
            // 
            // lblCitasDato
            // 
            lblCitasDato.AutoSize = true;
            lblCitasDato.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblCitasDato.Location = new Point(70, 44);
            lblCitasDato.Name = "lblCitasDato";
            lblCitasDato.Size = new Size(40, 46);
            lblCitasDato.TabIndex = 0;
            lblCitasDato.Text = "3";
            // 
            // lblCitasTitulo
            // 
            lblCitasTitulo.AutoSize = true;
            lblCitasTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCitasTitulo.Location = new Point(74, 19);
            lblCitasTitulo.Name = "lblCitasTitulo";
            lblCitasTitulo.Size = new Size(86, 23);
            lblCitasTitulo.TabIndex = 1;
            lblCitasTitulo.Text = "Citas Hoy";
            // 
            // picCitasIcon
            // 
            picCitasIcon.BackColor = Color.DeepSkyBlue;
            picCitasIcon.Image = (Image)resources.GetObject("picCitasIcon.Image");
            picCitasIcon.Location = new Point(15, 19);
            picCitasIcon.Margin = new Padding(3, 4, 3, 4);
            picCitasIcon.Name = "picCitasIcon";
            picCitasIcon.Size = new Size(49, 50);
            picCitasIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picCitasIcon.TabIndex = 0;
            picCitasIcon.TabStop = false;
            // 
            // panelNoLeidas
            // 
            panelNoLeidas.BackColor = Color.FromArgb(255, 248, 230);
            panelNoLeidas.Controls.Add(lblNoLeidasDato);
            panelNoLeidas.Controls.Add(lblNoLeidasTitulo);
            panelNoLeidas.Controls.Add(picNoLeidasIcon);
            panelNoLeidas.Location = new Point(25, 231);
            panelNoLeidas.Margin = new Padding(3, 4, 3, 4);
            panelNoLeidas.Name = "panelNoLeidas";
            panelNoLeidas.Size = new Size(250, 125);
            panelNoLeidas.TabIndex = 1;
            // 
            // lblNoLeidasDato
            // 
            lblNoLeidasDato.AutoSize = true;
            lblNoLeidasDato.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblNoLeidasDato.Location = new Point(70, 44);
            lblNoLeidasDato.Name = "lblNoLeidasDato";
            lblNoLeidasDato.Size = new Size(40, 46);
            lblNoLeidasDato.TabIndex = 0;
            lblNoLeidasDato.Text = "4";
            // 
            // lblNoLeidasTitulo
            // 
            lblNoLeidasTitulo.AutoSize = true;
            lblNoLeidasTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNoLeidasTitulo.Location = new Point(74, 19);
            lblNoLeidasTitulo.Name = "lblNoLeidasTitulo";
            lblNoLeidasTitulo.Size = new Size(88, 23);
            lblNoLeidasTitulo.TabIndex = 1;
            lblNoLeidasTitulo.Text = "No Leídas";
            // 
            // picNoLeidasIcon
            // 
            picNoLeidasIcon.BackColor = Color.Orange;
            picNoLeidasIcon.Image = (Image)resources.GetObject("picNoLeidasIcon.Image");
            picNoLeidasIcon.Location = new Point(11, 19);
            picNoLeidasIcon.Margin = new Padding(3, 4, 3, 4);
            picNoLeidasIcon.Name = "picNoLeidasIcon";
            picNoLeidasIcon.Size = new Size(53, 50);
            picNoLeidasIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picNoLeidasIcon.TabIndex = 0;
            picNoLeidasIcon.TabStop = false;
            // 
            // panelInformes
            // 
            panelInformes.BackColor = Color.FromArgb(230, 255, 237);
            panelInformes.Controls.Add(lblInformesDato);
            panelInformes.Controls.Add(lblInformesTitulo);
            panelInformes.Controls.Add(picInformesIcon);
            panelInformes.Location = new Point(25, 375);
            panelInformes.Margin = new Padding(3, 4, 3, 4);
            panelInformes.Name = "panelInformes";
            panelInformes.Size = new Size(250, 125);
            panelInformes.TabIndex = 2;
            // 
            // lblInformesDato
            // 
            lblInformesDato.AutoSize = true;
            lblInformesDato.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblInformesDato.Location = new Point(70, 44);
            lblInformesDato.Name = "lblInformesDato";
            lblInformesDato.Size = new Size(40, 46);
            lblInformesDato.TabIndex = 0;
            lblInformesDato.Text = "2";
            // 
            // lblInformesTitulo
            // 
            lblInformesTitulo.AutoSize = true;
            lblInformesTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblInformesTitulo.Location = new Point(74, 19);
            lblInformesTitulo.Name = "lblInformesTitulo";
            lblInformesTitulo.Size = new Size(81, 23);
            lblInformesTitulo.TabIndex = 1;
            lblInformesTitulo.Text = "Informes";
            // 
            // picInformesIcon
            // 
            picInformesIcon.BackColor = Color.MediumSeaGreen;
            picInformesIcon.Image = (Image)resources.GetObject("picInformesIcon.Image");
            picInformesIcon.Location = new Point(15, 19);
            picInformesIcon.Margin = new Padding(3, 4, 3, 4);
            picInformesIcon.Name = "picInformesIcon";
            picInformesIcon.Size = new Size(49, 50);
            picInformesIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picInformesIcon.TabIndex = 0;
            picInformesIcon.TabStop = false;
            // 
            // panelNotificaciones
            // 
            panelNotificaciones.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelNotificaciones.BackColor = Color.White;
            panelNotificaciones.Controls.Add(lblNotificacionesTitulo);
            panelNotificaciones.Controls.Add(lblNuevasBadge);
            panelNotificaciones.Controls.Add(flowLayoutPanelNotificaciones);
            panelNotificaciones.Location = new Point(340, 112);
            panelNotificaciones.Margin = new Padding(3, 4, 3, 4);
            panelNotificaciones.Name = "panelNotificaciones";
            panelNotificaciones.Size = new Size(760, 812);
            panelNotificaciones.TabIndex = 2;
            // 
            // lblNotificacionesTitulo
            // 
            lblNotificacionesTitulo.AutoSize = true;
            lblNotificacionesTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblNotificacionesTitulo.Location = new Point(20, 25);
            lblNotificacionesTitulo.Name = "lblNotificacionesTitulo";
            lblNotificacionesTitulo.Size = new Size(293, 32);
            lblNotificacionesTitulo.TabIndex = 0;
            lblNotificacionesTitulo.Text = "Notificaciones Recientes";
            // 
            // lblNuevasBadge
            // 
            lblNuevasBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNuevasBadge.AutoSize = true;
            lblNuevasBadge.BackColor = Color.Gainsboro;
            lblNuevasBadge.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblNuevasBadge.ForeColor = Color.Black;
            lblNuevasBadge.Location = new Point(0, 0);
            lblNuevasBadge.Name = "lblNuevasBadge";
            lblNuevasBadge.Padding = new Padding(5, 2, 5, 2);
            lblNuevasBadge.Size = new Size(77, 23);
            lblNuevasBadge.TabIndex = 1;
            lblNuevasBadge.Text = "4 nuevas";
            // 
            // flowLayoutPanelNotificaciones
            // 
            flowLayoutPanelNotificaciones.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanelNotificaciones.AutoScroll = true;
            flowLayoutPanelNotificaciones.Controls.Add(panelNotif1);
            flowLayoutPanelNotificaciones.Controls.Add(panelNotif2);
            flowLayoutPanelNotificaciones.Controls.Add(panelNotif3);
            flowLayoutPanelNotificaciones.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelNotificaciones.Location = new Point(25, 88);
            flowLayoutPanelNotificaciones.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanelNotificaciones.Name = "flowLayoutPanelNotificaciones";
            flowLayoutPanelNotificaciones.Size = new Size(710, 700);
            flowLayoutPanelNotificaciones.TabIndex = 0;
            flowLayoutPanelNotificaciones.WrapContents = false;
            // 
            // panelNotif1
            // 
            panelNotif1.BackColor = Color.FromArgb(248, 248, 248);
            panelNotif1.Controls.Add(lblNotif1Hora);
            panelNotif1.Controls.Add(lblNotif1Titulo);
            panelNotif1.Controls.Add(picNotif1Icon);
            panelNotif1.Location = new Point(3, 4);
            panelNotif1.Margin = new Padding(3, 4, 3, 4);
            panelNotif1.Name = "panelNotif1";
            panelNotif1.Size = new Size(680, 88);
            panelNotif1.TabIndex = 0;
            // 
            // lblNotif1Hora
            // 
            lblNotif1Hora.AutoSize = true;
            lblNotif1Hora.Font = new Font("Segoe UI", 9F);
            lblNotif1Hora.ForeColor = Color.Gray;
            lblNotif1Hora.Location = new Point(70, 48);
            lblNotif1Hora.Name = "lblNotif1Hora";
            lblNotif1Hora.Size = new Size(71, 20);
            lblNotif1Hora.TabIndex = 0;
            lblNotif1Hora.Text = "10:00 AM";
            // 
            // lblNotif1Titulo
            // 
            lblNotif1Titulo.AutoSize = true;
            lblNotif1Titulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNotif1Titulo.Location = new Point(70, 19);
            lblNotif1Titulo.Name = "lblNotif1Titulo";
            lblNotif1Titulo.Size = new Size(250, 23);
            lblNotif1Titulo.TabIndex = 1;
            lblNotif1Titulo.Text = "Cita pendiente con Juan Pérez";
            // 
            // picNotif1Icon
            // 
            picNotif1Icon.BackColor = Color.LightSkyBlue;
            picNotif1Icon.Image = (Image)resources.GetObject("picNotif1Icon.Image");
            picNotif1Icon.Location = new Point(15, 19);
            picNotif1Icon.Margin = new Padding(3, 4, 3, 4);
            picNotif1Icon.Name = "picNotif1Icon";
            picNotif1Icon.Size = new Size(49, 50);
            picNotif1Icon.SizeMode = PictureBoxSizeMode.Zoom;
            picNotif1Icon.TabIndex = 0;
            picNotif1Icon.TabStop = false;
            // 
            // panelNotif2
            // 
            panelNotif2.BackColor = Color.FromArgb(248, 248, 248);
            panelNotif2.Controls.Add(lblNotif2Hora);
            panelNotif2.Controls.Add(lblNotif2Titulo);
            panelNotif2.Controls.Add(picNotif2Icon);
            panelNotif2.Location = new Point(3, 100);
            panelNotif2.Margin = new Padding(3, 4, 3, 4);
            panelNotif2.Name = "panelNotif2";
            panelNotif2.Size = new Size(680, 88);
            panelNotif2.TabIndex = 1;
            // 
            // lblNotif2Hora
            // 
            lblNotif2Hora.AutoSize = true;
            lblNotif2Hora.Font = new Font("Segoe UI", 9F);
            lblNotif2Hora.ForeColor = Color.Gray;
            lblNotif2Hora.Location = new Point(70, 48);
            lblNotif2Hora.Name = "lblNotif2Hora";
            lblNotif2Hora.Size = new Size(71, 20);
            lblNotif2Hora.TabIndex = 0;
            lblNotif2Hora.Text = "11:30 AM";
            // 
            // lblNotif2Titulo
            // 
            lblNotif2Titulo.AutoSize = true;
            lblNotif2Titulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNotif2Titulo.Location = new Point(70, 19);
            lblNotif2Titulo.Name = "lblNotif2Titulo";
            lblNotif2Titulo.Size = new Size(283, 23);
            lblNotif2Titulo.TabIndex = 1;
            lblNotif2Titulo.Text = "Informe de laboratorio disponible";
            // 
            // picNotif2Icon
            // 
            picNotif2Icon.BackColor = Color.LightGreen;
            picNotif2Icon.Image = (Image)resources.GetObject("picNotif2Icon.Image");
            picNotif2Icon.Location = new Point(15, 19);
            picNotif2Icon.Margin = new Padding(3, 4, 3, 4);
            picNotif2Icon.Name = "picNotif2Icon";
            picNotif2Icon.Size = new Size(49, 50);
            picNotif2Icon.SizeMode = PictureBoxSizeMode.Zoom;
            picNotif2Icon.TabIndex = 0;
            picNotif2Icon.TabStop = false;
            // 
            // panelNotif3
            // 
            panelNotif3.BackColor = Color.FromArgb(248, 248, 248);
            panelNotif3.Controls.Add(lblNotif3Hora);
            panelNotif3.Controls.Add(lblNotif3Titulo);
            panelNotif3.Controls.Add(picNotif3Icon);
            panelNotif3.Location = new Point(3, 196);
            panelNotif3.Margin = new Padding(3, 4, 3, 4);
            panelNotif3.Name = "panelNotif3";
            panelNotif3.Size = new Size(680, 88);
            panelNotif3.TabIndex = 2;
            // 
            // lblNotif3Hora
            // 
            lblNotif3Hora.AutoSize = true;
            lblNotif3Hora.Font = new Font("Segoe UI", 9F);
            lblNotif3Hora.ForeColor = Color.Gray;
            lblNotif3Hora.Location = new Point(70, 48);
            lblNotif3Hora.Name = "lblNotif3Hora";
            lblNotif3Hora.Size = new Size(69, 20);
            lblNotif3Hora.TabIndex = 0;
            lblNotif3Hora.Text = "02:00 PM";
            // 
            // lblNotif3Titulo
            // 
            lblNotif3Titulo.AutoSize = true;
            lblNotif3Titulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNotif3Titulo.Location = new Point(70, 19);
            lblNotif3Titulo.Name = "lblNotif3Titulo";
            lblNotif3Titulo.Size = new Size(288, 23);
            lblNotif3Titulo.TabIndex = 1;
            lblNotif3Titulo.Text = "Cita pendiente con María González";
            // 
            // picNotif3Icon
            // 
            picNotif3Icon.BackColor = Color.LightSkyBlue;
            picNotif3Icon.Image = (Image)resources.GetObject("picNotif3Icon.Image");
            picNotif3Icon.Location = new Point(15, 19);
            picNotif3Icon.Margin = new Padding(3, 4, 3, 4);
            picNotif3Icon.Name = "picNotif3Icon";
            picNotif3Icon.Size = new Size(49, 50);
            picNotif3Icon.SizeMode = PictureBoxSizeMode.Zoom;
            picNotif3Icon.TabIndex = 0;
            picNotif3Icon.TabStop = false;
            // 
            // PanelDeDoctol
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(1124, 960);
            Controls.Add(panelNotificaciones);
            Controls.Add(panelResumen);
            Controls.Add(linkCerrarSesion);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Controls.Add(picLogo);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(900, 738);
            Name = "PanelDeDoctol";
            Text = "Panel del Doctor";
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            panelResumen.ResumeLayout(false);
            panelResumen.PerformLayout();
            panelCitas.ResumeLayout(false);
            panelCitas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCitasIcon).EndInit();
            panelNoLeidas.ResumeLayout(false);
            panelNoLeidas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picNoLeidasIcon).EndInit();
            panelInformes.ResumeLayout(false);
            panelInformes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picInformesIcon).EndInit();
            panelNotificaciones.ResumeLayout(false);
            panelNotificaciones.PerformLayout();
            flowLayoutPanelNotificaciones.ResumeLayout(false);
            panelNotif1.ResumeLayout(false);
            panelNotif1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picNotif1Icon).EndInit();
            panelNotif2.ResumeLayout(false);
            panelNotif2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picNotif2Icon).EndInit();
            panelNotif3.ResumeLayout(false);
            panelNotif3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picNotif3Icon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // --- Declaración de variables de controles ---
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.LinkLabel linkCerrarSesion;
        private System.Windows.Forms.Panel panelResumen;
        private System.Windows.Forms.Label lblResumenTitulo;
        private System.Windows.Forms.Panel panelCitas;
        private System.Windows.Forms.Label lblCitasDato;
        private System.Windows.Forms.Label lblCitasTitulo;
        private System.Windows.Forms.PictureBox picCitasIcon;
        private System.Windows.Forms.Panel panelNoLeidas;
        private System.Windows.Forms.Label lblNoLeidasDato;
        private System.Windows.Forms.Label lblNoLeidasTitulo;
        private System.Windows.Forms.PictureBox picNoLeidasIcon;
        private System.Windows.Forms.Panel panelInformes;
        private System.Windows.Forms.Label lblInformesDato;
        private System.Windows.Forms.Label lblInformesTitulo;
        private System.Windows.Forms.PictureBox picInformesIcon;
        private System.Windows.Forms.Panel panelNotificaciones;
        private System.Windows.Forms.Label lblNotificacionesTitulo;
        private System.Windows.Forms.Label lblNuevasBadge;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelNotificaciones;
        private System.Windows.Forms.Panel panelNotif1;
        private System.Windows.Forms.Label lblNotif1Hora;
        private System.Windows.Forms.Label lblNotif1Titulo;
        private System.Windows.Forms.PictureBox picNotif1Icon;
        private System.Windows.Forms.Panel panelNotif2;
        private System.Windows.Forms.Label lblNotif2Hora;
        private System.Windows.Forms.Label lblNotif2Titulo;
        private System.Windows.Forms.PictureBox picNotif2Icon;
        private System.Windows.Forms.Panel panelNotif3;
        private System.Windows.Forms.Label lblNotif3Hora;
        private System.Windows.Forms.Label lblNotif3Titulo;
        private System.Windows.Forms.PictureBox picNotif3Icon;
    }
}