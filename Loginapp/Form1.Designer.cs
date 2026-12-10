namespace Loginapp
{
    partial class Startfenster
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.status_text = new System.Windows.Forms.Label();
            this.btn_registration_submit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_registration_username = new System.Windows.Forms.TextBox();
            this.lbl_left_username = new System.Windows.Forms.Label();
            this.lbl_left_password = new System.Windows.Forms.Label();
            this.txt_registration_password = new System.Windows.Forms.TextBox();
            this.txt_login_username = new System.Windows.Forms.TextBox();
            this.lbl_right_username = new System.Windows.Forms.Label();
            this.lbl_right_password = new System.Windows.Forms.Label();
            this.txt_login_password = new System.Windows.Forms.TextBox();
            this.btn_login = new System.Windows.Forms.Button();
            this.bnt_logout = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // status_text
            // 
            this.status_text.AutoSize = true;
            this.status_text.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.status_text.Location = new System.Drawing.Point(12, 9);
            this.status_text.Name = "status_text";
            this.status_text.Size = new System.Drawing.Size(636, 21);
            this.status_text.TabIndex = 0;
            this.status_text.Tag = "coollabels";
            this.status_text.Text = "Diese Anwendung benötigt Ihre Zugangsdaten um die gewünschte Anfrage zu verarbeit" +
    "en.";
            // 
            // btn_registration_submit
            // 
            this.btn_registration_submit.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btn_registration_submit.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
            this.btn_registration_submit.FlatAppearance.BorderSize = 0;
            this.btn_registration_submit.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_registration_submit.Location = new System.Drawing.Point(83, 318);
            this.btn_registration_submit.Name = "btn_registration_submit";
            this.btn_registration_submit.Size = new System.Drawing.Size(136, 42);
            this.btn_registration_submit.TabIndex = 1;
            this.btn_registration_submit.Text = "Absenden";
            this.btn_registration_submit.UseVisualStyleBackColor = false;
            this.btn_registration_submit.Click += new System.EventHandler(this.btn_registration_submit_Click_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(79, 135);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(160, 21);
            this.label1.TabIndex = 2;
            this.label1.Tag = "coollabels";
            this.label1.Text = "Nutzerkonto erstellen";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(439, 135);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(261, 21);
            this.label2.TabIndex = 3;
            this.label2.Tag = "coollabels";
            this.label2.Text = "Anmeldung mit bestehendem Konto";
            // 
            // txt_registration_username
            // 
            this.txt_registration_username.Location = new System.Drawing.Point(83, 186);
            this.txt_registration_username.Name = "txt_registration_username";
            this.txt_registration_username.Size = new System.Drawing.Size(100, 20);
            this.txt_registration_username.TabIndex = 4;
            // 
            // lbl_left_username
            // 
            this.lbl_left_username.AutoSize = true;
            this.lbl_left_username.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_left_username.Location = new System.Drawing.Point(80, 166);
            this.lbl_left_username.Name = "lbl_left_username";
            this.lbl_left_username.Size = new System.Drawing.Size(90, 17);
            this.lbl_left_username.TabIndex = 5;
            this.lbl_left_username.Tag = "coollabels";
            this.lbl_left_username.Text = "Benutzername";
            // 
            // lbl_left_password
            // 
            this.lbl_left_password.AutoSize = true;
            this.lbl_left_password.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_left_password.Location = new System.Drawing.Point(80, 220);
            this.lbl_left_password.Name = "lbl_left_password";
            this.lbl_left_password.Size = new System.Drawing.Size(60, 17);
            this.lbl_left_password.TabIndex = 6;
            this.lbl_left_password.Tag = "coollabels";
            this.lbl_left_password.Text = "Passwort";
            // 
            // txt_registration_password
            // 
            this.txt_registration_password.Location = new System.Drawing.Point(83, 240);
            this.txt_registration_password.Name = "txt_registration_password";
            this.txt_registration_password.Size = new System.Drawing.Size(100, 20);
            this.txt_registration_password.TabIndex = 7;
            this.txt_registration_password.UseSystemPasswordChar = true;
            // 
            // txt_login_username
            // 
            this.txt_login_username.Location = new System.Drawing.Point(456, 186);
            this.txt_login_username.Name = "txt_login_username";
            this.txt_login_username.Size = new System.Drawing.Size(100, 20);
            this.txt_login_username.TabIndex = 8;
            // 
            // lbl_right_username
            // 
            this.lbl_right_username.AutoSize = true;
            this.lbl_right_username.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_right_username.Location = new System.Drawing.Point(453, 166);
            this.lbl_right_username.Name = "lbl_right_username";
            this.lbl_right_username.Size = new System.Drawing.Size(90, 17);
            this.lbl_right_username.TabIndex = 9;
            this.lbl_right_username.Tag = "coollabels";
            this.lbl_right_username.Text = "Benutzername";
            // 
            // lbl_right_password
            // 
            this.lbl_right_password.AutoSize = true;
            this.lbl_right_password.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_right_password.Location = new System.Drawing.Point(453, 220);
            this.lbl_right_password.Name = "lbl_right_password";
            this.lbl_right_password.Size = new System.Drawing.Size(60, 17);
            this.lbl_right_password.TabIndex = 10;
            this.lbl_right_password.Tag = "coollabels";
            this.lbl_right_password.Text = "Passwort";
            // 
            // txt_login_password
            // 
            this.txt_login_password.Location = new System.Drawing.Point(456, 240);
            this.txt_login_password.Name = "txt_login_password";
            this.txt_login_password.Size = new System.Drawing.Size(100, 20);
            this.txt_login_password.TabIndex = 11;
            this.txt_login_password.UseSystemPasswordChar = true;
            // 
            // btn_login
            // 
            this.btn_login.BackColor = System.Drawing.Color.Green;
            this.btn_login.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
            this.btn_login.FlatAppearance.BorderSize = 0;
            this.btn_login.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btn_login.Location = new System.Drawing.Point(468, 318);
            this.btn_login.Name = "btn_login";
            this.btn_login.Size = new System.Drawing.Size(75, 23);
            this.btn_login.TabIndex = 12;
            this.btn_login.Text = "Absenden";
            this.btn_login.UseVisualStyleBackColor = false;
            this.btn_login.Click += new System.EventHandler(this.btn_login_Click);
            // 
            // bnt_logout
            // 
            this.bnt_logout.BackColor = System.Drawing.Color.Crimson;
            this.bnt_logout.FlatAppearance.BorderColor = System.Drawing.Color.Lime;
            this.bnt_logout.FlatAppearance.BorderSize = 0;
            this.bnt_logout.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.bnt_logout.Location = new System.Drawing.Point(713, 7);
            this.bnt_logout.Name = "bnt_logout";
            this.bnt_logout.Size = new System.Drawing.Size(75, 23);
            this.bnt_logout.TabIndex = 13;
            this.bnt_logout.Text = "Logout";
            this.bnt_logout.UseVisualStyleBackColor = false;
            this.bnt_logout.Click += new System.EventHandler(this.bnt_logout_Click);
            // 
            // Startfenster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Tan;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.bnt_logout);
            this.Controls.Add(this.btn_login);
            this.Controls.Add(this.txt_login_password);
            this.Controls.Add(this.lbl_right_password);
            this.Controls.Add(this.lbl_right_username);
            this.Controls.Add(this.txt_login_username);
            this.Controls.Add(this.txt_registration_password);
            this.Controls.Add(this.lbl_left_password);
            this.Controls.Add(this.lbl_left_username);
            this.Controls.Add(this.txt_registration_username);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_registration_submit);
            this.Controls.Add(this.status_text);
            this.Name = "Startfenster";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label status_text;
        private System.Windows.Forms.Button btn_registration_submit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_registration_username;
        private System.Windows.Forms.Label lbl_left_username;
        private System.Windows.Forms.Label lbl_left_password;
        private System.Windows.Forms.TextBox txt_registration_password;
        private System.Windows.Forms.TextBox txt_login_username;
        private System.Windows.Forms.Label lbl_right_username;
        private System.Windows.Forms.Label lbl_right_password;
        private System.Windows.Forms.TextBox txt_login_password;
        private System.Windows.Forms.Button btn_login;
        private System.Windows.Forms.Button bnt_logout;
    }
}

