namespace WinFormsViews // Asegúrate que este sea tu namespace
{
    partial class AgendarNuevaCitas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AgendarNuevaCitas));
            picLogo = new PictureBox();
            lblTitle = new Label();
            lblSubtitle = new Label();
            linkCerrarSesion = new LinkLabel();
            panelAgendar = new Panel();
            lblAgendarTitulo = new Label();
            lblDia = new Label();
            dtpDia = new DateTimePicker();
            lblHora = new Label();
            cmbHora = new ComboBox();
            lblDoctor = new Label();
            cmbDoctor = new ComboBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            btnAgendar = new Button();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            panelAgendar.SuspendLayout();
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
            lblTitle.Size = new Size(196, 28);
            lblTitle.TabIndex = 4;
            lblTitle.Text = "Panel de Recepción";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.Gray;
            lblSubtitle.Location = new Point(92, 49);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(185, 20);
            lblSubtitle.TabIndex = 3;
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
            linkCerrarSesion.TabIndex = 2;
            linkCerrarSesion.TabStop = true;
            linkCerrarSesion.Text = "Cerrar sesión";
            // 
            // panelAgendar
            // 
            panelAgendar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panelAgendar.BackColor = Color.White;
            panelAgendar.Controls.Add(lblAgendarTitulo);
            panelAgendar.Controls.Add(lblDia);
            panelAgendar.Controls.Add(dtpDia);
            panelAgendar.Controls.Add(lblHora);
            panelAgendar.Controls.Add(cmbHora);
            panelAgendar.Controls.Add(lblDoctor);
            panelAgendar.Controls.Add(cmbDoctor);
            panelAgendar.Controls.Add(lblNombre);
            panelAgendar.Controls.Add(txtNombre);
            panelAgendar.Controls.Add(lblEmail);
            panelAgendar.Controls.Add(txtEmail);
            panelAgendar.Controls.Add(lblTelefono);
            panelAgendar.Controls.Add(txtTelefono);
            panelAgendar.Controls.Add(btnAgendar);
            panelAgendar.Location = new Point(25, 112);
            panelAgendar.Margin = new Padding(3, 4, 3, 4);
            panelAgendar.Name = "panelAgendar";
            panelAgendar.Size = new Size(450, 812);
            panelAgendar.TabIndex = 1;
            // 
            // lblAgendarTitulo
            // 
            lblAgendarTitulo.AutoSize = true;
            lblAgendarTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblAgendarTitulo.Location = new Point(20, 25);
            lblAgendarTitulo.Name = "lblAgendarTitulo";
            lblAgendarTitulo.Size = new Size(243, 32);
            lblAgendarTitulo.TabIndex = 0;
            lblAgendarTitulo.Text = "Agendar Nueva Cita";
            // 
            // lblDia
            // 
            lblDia.AutoSize = true;
            lblDia.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDia.Location = new Point(25, 88);
            lblDia.Name = "lblDia";
            lblDia.Size = new Size(37, 23);
            lblDia.TabIndex = 1;
            lblDia.Text = "Día";
            // 
            // dtpDia
            // 
            dtpDia.Font = new Font("Segoe UI", 10F);
            dtpDia.Location = new Point(29, 120);
            dtpDia.Margin = new Padding(3, 4, 3, 4);
            dtpDia.Name = "dtpDia";
            dtpDia.Size = new Size(390, 30);
            dtpDia.TabIndex = 2;
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHora.Location = new Point(25, 175);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(49, 23);
            lblHora.TabIndex = 3;
            lblHora.Text = "Hora";
            // 
            // cmbHora
            // 
            cmbHora.BackColor = Color.WhiteSmoke;
            cmbHora.FlatStyle = FlatStyle.Flat;
            cmbHora.Font = new Font("Segoe UI", 10F);
            cmbHora.FormattingEnabled = true;
            cmbHora.Location = new Point(29, 208);
            cmbHora.Margin = new Padding(3, 4, 3, 4);
            cmbHora.Name = "cmbHora";
            cmbHora.Size = new Size(390, 31);
            cmbHora.TabIndex = 4;
            cmbHora.Text = "Seleccione una hora";
            // 
            // lblDoctor
            // 
            lblDoctor.AutoSize = true;
            lblDoctor.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDoctor.Location = new Point(25, 262);
            lblDoctor.Name = "lblDoctor";
            lblDoctor.Size = new Size(65, 23);
            lblDoctor.TabIndex = 5;
            lblDoctor.Text = "Doctor";
            // 
            // cmbDoctor
            // 
            cmbDoctor.BackColor = Color.WhiteSmoke;
            cmbDoctor.FlatStyle = FlatStyle.Flat;
            cmbDoctor.Font = new Font("Segoe UI", 10F);
            cmbDoctor.FormattingEnabled = true;
            cmbDoctor.Location = new Point(29, 295);
            cmbDoctor.Margin = new Padding(3, 4, 3, 4);
            cmbDoctor.Name = "cmbDoctor";
            cmbDoctor.Size = new Size(390, 31);
            cmbDoctor.TabIndex = 6;
            cmbDoctor.Text = "Seleccione un doctor";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNombre.Location = new Point(25, 350);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(163, 23);
            lblNombre.TabIndex = 7;
            lblNombre.Text = "Nombre y Apellido";
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.WhiteSmoke;
            txtNombre.BorderStyle = BorderStyle.None;
            txtNombre.Font = new Font("Segoe UI", 10F);
            txtNombre.Location = new Point(29, 382);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Multiline = true;
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Ingrese nombre completo";
            txtNombre.Size = new Size(390, 38);
            txtNombre.TabIndex = 8;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEmail.Location = new Point(25, 438);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 23);
            lblEmail.TabIndex = 9;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.WhiteSmoke;
            txtEmail.BorderStyle = BorderStyle.None;
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(29, 470);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Multiline = true;
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "ejemplo@email.com";
            txtEmail.Size = new Size(390, 38);
            txtEmail.TabIndex = 10;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTelefono.Location = new Point(25, 525);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(78, 23);
            lblTelefono.TabIndex = 11;
            lblTelefono.Text = "Teléfono";
            // 
            // txtTelefono
            // 
            txtTelefono.BackColor = Color.WhiteSmoke;
            txtTelefono.BorderStyle = BorderStyle.None;
            txtTelefono.Font = new Font("Segoe UI", 10F);
            txtTelefono.Location = new Point(29, 558);
            txtTelefono.Margin = new Padding(3, 4, 3, 4);
            txtTelefono.Multiline = true;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.PlaceholderText = "809-555-0100";
            txtTelefono.Size = new Size(390, 38);
            txtTelefono.TabIndex = 12;
            // 
            // btnAgendar
            // 
            btnAgendar.Anchor = AnchorStyles.Bottom;
            btnAgendar.BackColor = Color.DodgerBlue;
            btnAgendar.FlatAppearance.BorderSize = 0;
            btnAgendar.FlatStyle = FlatStyle.Flat;
            btnAgendar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAgendar.ForeColor = Color.White;
            btnAgendar.Location = new Point(29, 725);
            btnAgendar.Margin = new Padding(3, 4, 3, 4);
            btnAgendar.Name = "btnAgendar";
            btnAgendar.Size = new Size(390, 50);
            btnAgendar.TabIndex = 13;
            btnAgendar.Text = "Agendar cita";
            btnAgendar.UseVisualStyleBackColor = false;
            // 
            // AgendarNuevaCitas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(1124, 960);
            Controls.Add(panelAgendar);
            Controls.Add(linkCerrarSesion);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Controls.Add(picLogo);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(700, 988);
            Name = "AgendarNuevaCitas";
            Text = "Agendar Nueva Cita";
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            panelAgendar.ResumeLayout(false);
            panelAgendar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // --- Declaración de variables de controles ---
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.LinkLabel linkCerrarSesion;
        private System.Windows.Forms.Panel panelAgendar;
        private System.Windows.Forms.Label lblAgendarTitulo;
        private System.Windows.Forms.Label lblDia;
        private System.Windows.Forms.DateTimePicker dtpDia;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.ComboBox cmbHora;
        private System.Windows.Forms.Label lblDoctor;
        private System.Windows.Forms.ComboBox cmbDoctor;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Button btnAgendar;
    }
}