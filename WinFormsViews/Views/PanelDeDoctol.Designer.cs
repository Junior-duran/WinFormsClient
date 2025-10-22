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
            lblCitasHoy = new Label();
            picCitasIcon = new PictureBox();
            panelNoLeidas = new Panel();
            lblNoLeidasDato = new Label();
            lblNoLeidas = new Label();
            picNoLeidasIcon = new PictureBox();
            panelInformes = new Panel();
            lblInformesDato = new Label();
            lblInformes = new Label();
            picInformesIcon = new PictureBox();
            panelNotificaciones = new Panel();
            lblNotificacionesTitulo = new Label();
            flowNotificaciones = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            panelResumen.SuspendLayout();
            panelCitas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCitasIcon).BeginInit();
            panelNoLeidas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picNoLeidasIcon).BeginInit();
            panelInformes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picInformesIcon).BeginInit();
            panelNotificaciones.SuspendLayout();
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
            linkCerrarSesion.LinkClicked += linkCerrarSesion_LinkClicked;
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
            panelCitas.Controls.Add(lblCitasHoy);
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
            // lblCitasHoy
            // 
            lblCitasHoy.AutoSize = true;
            lblCitasHoy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCitasHoy.Location = new Point(74, 19);
            lblCitasHoy.Name = "lblCitasHoy";
            lblCitasHoy.Size = new Size(86, 23);
            lblCitasHoy.TabIndex = 1;
            lblCitasHoy.Text = "Citas Hoy";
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
            panelNoLeidas.Controls.Add(lblNoLeidas);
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
            // lblNoLeidas
            // 
            lblNoLeidas.AutoSize = true;
            lblNoLeidas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNoLeidas.Location = new Point(74, 19);
            lblNoLeidas.Name = "lblNoLeidas";
            lblNoLeidas.Size = new Size(88, 23);
            lblNoLeidas.TabIndex = 1;
            lblNoLeidas.Text = "No Leídas";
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
            panelInformes.Controls.Add(lblInformes);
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
            // lblInformes
            // 
            lblInformes.AutoSize = true;
            lblInformes.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblInformes.Location = new Point(74, 19);
            lblInformes.Name = "lblInformes";
            lblInformes.Size = new Size(81, 23);
            lblInformes.TabIndex = 1;
            lblInformes.Text = "Informes";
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
            panelNotificaciones.Controls.Add(flowNotificaciones);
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
            // flowNotificaciones
            // 
            flowNotificaciones.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowNotificaciones.AutoScroll = true;
            flowNotificaciones.FlowDirection = FlowDirection.TopDown;
            flowNotificaciones.Location = new Point(25, 88);
            flowNotificaciones.Margin = new Padding(3, 4, 3, 4);
            flowNotificaciones.Name = "flowNotificaciones";
            flowNotificaciones.Size = new Size(710, 700);
            flowNotificaciones.TabIndex = 0;
            flowNotificaciones.WrapContents = false;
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
            Load += PanelDeDoctol_Load;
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
        private System.Windows.Forms.Label lblCitasHoy;
        private System.Windows.Forms.PictureBox picCitasIcon;
        private System.Windows.Forms.Panel panelNoLeidas;
        private System.Windows.Forms.Label lblNoLeidasDato;
        private System.Windows.Forms.Label lblNoLeidas;
        private System.Windows.Forms.PictureBox picNoLeidasIcon;
        private System.Windows.Forms.Panel panelInformes;
        private System.Windows.Forms.Label lblInformesDato;
        private System.Windows.Forms.Label lblInformes;
        private System.Windows.Forms.PictureBox picInformesIcon;
        private System.Windows.Forms.Panel panelNotificaciones;
        private System.Windows.Forms.Label lblNotificacionesTitulo;
        private System.Windows.Forms.FlowLayoutPanel flowNotificaciones;
    }
}