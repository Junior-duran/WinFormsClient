namespace WinFormsViews
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panelLogin = new Panel();
            lblTitle = new Label();
            lblUserLabel = new Label();
            txtUser = new TextBox();
            lblPassLabel = new Label();
            txtPass = new TextBox();
            btnLogin = new Button();
            lblFooter = new Label();
            panelDemo = new Panel();
            lblDemo = new Label();
            pictureBoxLogo = new PictureBox();
            panelLogin.SuspendLayout();
            panelDemo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            SuspendLayout();
            // 
            // panelLogin
            // 
            panelLogin.BackColor = Color.White;
            panelLogin.Controls.Add(lblTitle);
            panelLogin.Controls.Add(lblUserLabel);
            panelLogin.Controls.Add(txtUser);
            panelLogin.Controls.Add(lblPassLabel);
            panelLogin.Controls.Add(txtPass);
            panelLogin.Controls.Add(btnLogin);
            panelLogin.Location = new Point(312, 188);
            panelLogin.Margin = new Padding(3, 4, 3, 4);
            panelLogin.Name = "panelLogin";
            panelLogin.Size = new Size(400, 438);
            panelLogin.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(125, 38);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(184, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Iniciar sesión";
            // 
            // lblUserLabel
            // 
            lblUserLabel.AutoSize = true;
            lblUserLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUserLabel.Location = new Point(36, 138);
            lblUserLabel.Name = "lblUserLabel";
            lblUserLabel.Size = new Size(70, 23);
            lblUserLabel.TabIndex = 1;
            lblUserLabel.Text = "Usuario";
            // 
            // txtUser
            // 
            txtUser.BackColor = Color.WhiteSmoke;
            txtUser.BorderStyle = BorderStyle.None;
            txtUser.Font = new Font("Segoe UI", 10F);
            txtUser.Location = new Point(40, 169);
            txtUser.Margin = new Padding(3, 4, 3, 4);
            txtUser.Multiline = true;
            txtUser.Name = "txtUser";
            txtUser.PlaceholderText = "Ingrese su usuario";
            txtUser.Size = new Size(320, 31);
            txtUser.TabIndex = 2;
            // 
            // lblPassLabel
            // 
            lblPassLabel.AutoSize = true;
            lblPassLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassLabel.Location = new Point(36, 225);
            lblPassLabel.Name = "lblPassLabel";
            lblPassLabel.Size = new Size(99, 23);
            lblPassLabel.TabIndex = 3;
            lblPassLabel.Text = "Contraseña";
            // 
            // txtPass
            // 
            txtPass.BackColor = Color.WhiteSmoke;
            txtPass.BorderStyle = BorderStyle.None;
            txtPass.Font = new Font("Segoe UI", 10F);
            txtPass.Location = new Point(40, 256);
            txtPass.Margin = new Padding(3, 4, 3, 4);
            txtPass.Multiline = true;
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '•';
            txtPass.PlaceholderText = "Ingrese su contraseña";
            txtPass.Size = new Size(320, 31);
            txtPass.TabIndex = 4;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.DodgerBlue;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(40, 325);
            btnLogin.Margin = new Padding(3, 4, 3, 4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(320, 50);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Iniciar sesión";
            btnLogin.UseVisualStyleBackColor = false;
            // 
            // lblFooter
            // 
            lblFooter.AutoSize = true;
            lblFooter.BackColor = Color.Transparent;
            lblFooter.Font = new Font("Segoe UI", 9F);
            lblFooter.ForeColor = Color.Gray;
            lblFooter.Location = new Point(424, 649);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(185, 20);
            lblFooter.TabIndex = 3;
            lblFooter.Text = "Centro Médico Punta Cana";
            lblFooter.Click += lblFooter_Click;
            // 
            // panelDemo
            // 
            panelDemo.BackColor = Color.AliceBlue;
            panelDemo.BorderStyle = BorderStyle.FixedSingle;
            panelDemo.Controls.Add(lblDemo);
            panelDemo.Location = new Point(312, 688);
            panelDemo.Margin = new Padding(3, 4, 3, 4);
            panelDemo.Name = "panelDemo";
            panelDemo.Size = new Size(400, 74);
            panelDemo.TabIndex = 2;
            // 
            // lblDemo
            // 
            lblDemo.Dock = DockStyle.Fill;
            lblDemo.ForeColor = Color.SteelBlue;
            lblDemo.Location = new Point(0, 0);
            lblDemo.Name = "lblDemo";
            lblDemo.Size = new Size(398, 72);
            lblDemo.TabIndex = 0;
            lblDemo.Text = "Demo: Usuario \"doctor\" para panel médico, \"recepcionista\" para panel de citas";
            lblDemo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.BackColor = Color.DodgerBlue;
            pictureBoxLogo.Image = (Image)resources.GetObject("pictureBoxLogo.Image");
            pictureBoxLogo.Location = new Point(467, 62);
            pictureBoxLogo.Margin = new Padding(3, 4, 3, 4);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(99, 100);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 0;
            pictureBoxLogo.TabStop = false;
            pictureBoxLogo.Click += pictureBoxLogo_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(1024, 960);
            Controls.Add(panelDemo);
            Controls.Add(lblFooter);
            Controls.Add(panelLogin);
            Controls.Add(pictureBoxLogo);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(600, 676);
            Name = "Form1";
            Text = "Iniciar sesión - Centro Médico";
            Load += Form1_Load;
            Resize += Form1_Resize;
            panelLogin.ResumeLayout(false);
            panelLogin.PerformLayout();
            panelDemo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panelLogin;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.Panel panelDemo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblDemo;
        private System.Windows.Forms.Label lblUserLabel;
        private System.Windows.Forms.Label lblPassLabel;
        private PictureBox pictureBoxLogo;
    }
}