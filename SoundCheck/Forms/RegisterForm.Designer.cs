namespace SoundCheck.Forms
{
    partial class RegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.UserBox = new Guna.UI.WinForms.GunaTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.EmailBox = new Guna.UI.WinForms.GunaTextBox();
            this.PassBox = new Guna.UI.WinForms.GunaTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.ShowPasswordBtn = new RoundedButton();
            this.RegBtn = new RoundedButton();
            this.BackToLoginBtn = new RoundedButton();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-1, -2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(360, 511);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(422, 276);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 22);
            this.label3.TabIndex = 10;
            this.label3.Text = "Password";
            // 
            // UserBox
            // 
            this.UserBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.UserBox.BackColor = System.Drawing.Color.Transparent;
            this.UserBox.BaseColor = System.Drawing.Color.SteelBlue;
            this.UserBox.BorderColor = System.Drawing.SystemColors.ControlLightLight;
            this.UserBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.UserBox.FocusedBaseColor = System.Drawing.Color.SteelBlue;
            this.UserBox.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.UserBox.FocusedForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.UserBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.UserBox.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.UserBox.Location = new System.Drawing.Point(426, 138);
            this.UserBox.Name = "UserBox";
            this.UserBox.PasswordChar = '\0';
            this.UserBox.Radius = 10;
            this.UserBox.SelectedText = "";
            this.UserBox.Size = new System.Drawing.Size(261, 39);
            this.UserBox.TabIndex = 9;
            this.UserBox.Text = "Username";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(422, 113);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 22);
            this.label2.TabIndex = 8;
            this.label2.Text = "Username";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Courier New", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(462, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(194, 27);
            this.label1.TabIndex = 7;
            this.label1.Text = "Register form";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(422, 196);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 22);
            this.label4.TabIndex = 12;
            this.label4.Text = "Email";
            // 
            // EmailBox
            // 
            this.EmailBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.EmailBox.BackColor = System.Drawing.Color.Transparent;
            this.EmailBox.BaseColor = System.Drawing.Color.SteelBlue;
            this.EmailBox.BorderColor = System.Drawing.SystemColors.ControlLightLight;
            this.EmailBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.EmailBox.FocusedBaseColor = System.Drawing.Color.SteelBlue;
            this.EmailBox.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.EmailBox.FocusedForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.EmailBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.EmailBox.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.EmailBox.Location = new System.Drawing.Point(426, 221);
            this.EmailBox.Name = "EmailBox";
            this.EmailBox.PasswordChar = '\0';
            this.EmailBox.Radius = 10;
            this.EmailBox.SelectedText = "";
            this.EmailBox.Size = new System.Drawing.Size(261, 39);
            this.EmailBox.TabIndex = 16;
            this.EmailBox.Text = "Email";
            // 
            // PassBox
            // 
            this.PassBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.PassBox.BackColor = System.Drawing.Color.Transparent;
            this.PassBox.BaseColor = System.Drawing.Color.SteelBlue;
            this.PassBox.BorderColor = System.Drawing.SystemColors.ControlLightLight;
            this.PassBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.PassBox.FocusedBaseColor = System.Drawing.Color.SteelBlue;
            this.PassBox.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.PassBox.FocusedForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.PassBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.PassBox.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.PassBox.Location = new System.Drawing.Point(426, 301);
            this.PassBox.Name = "PassBox";
            this.PassBox.PasswordChar = '●';
            this.PassBox.Radius = 10;
            this.PassBox.SelectedText = "";
            this.PassBox.Size = new System.Drawing.Size(261, 39);
            this.PassBox.TabIndex = 17;
            this.PassBox.Text = "Password";
            this.PassBox.UseSystemPasswordChar = true;
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Courier New", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Location = new System.Drawing.Point(399, 435);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(309, 20);
            this.label5.TabIndex = 18;
            this.label5.Text = "After creating account, please";
            // 
            // ShowPasswordBtn
            // 
            this.ShowPasswordBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ShowPasswordBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.ShowPasswordBtn.BorderRadius = 20;
            this.ShowPasswordBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.ShowPasswordBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ShowPasswordBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ShowPasswordBtn.ForeColor = System.Drawing.Color.Cyan;
            this.ShowPasswordBtn.Location = new System.Drawing.Point(588, 346);
            this.ShowPasswordBtn.Name = "ShowPasswordBtn";
            this.ShowPasswordBtn.Size = new System.Drawing.Size(99, 42);
            this.ShowPasswordBtn.TabIndex = 25;
            this.ShowPasswordBtn.Text = "Show Password";
            this.ShowPasswordBtn.UseVisualStyleBackColor = false;
            this.ShowPasswordBtn.Click += new System.EventHandler(this.ShowPasswordBtn_Click);
            // 
            // RegBtn
            // 
            this.RegBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.RegBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.RegBtn.BorderRadius = 20;
            this.RegBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.RegBtn.FlatAppearance.BorderSize = 5;
            this.RegBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RegBtn.Font = new System.Drawing.Font("Courier New", 7.8F);
            this.RegBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.RegBtn.Location = new System.Drawing.Point(494, 394);
            this.RegBtn.Name = "RegBtn";
            this.RegBtn.Size = new System.Drawing.Size(119, 38);
            this.RegBtn.TabIndex = 15;
            this.RegBtn.Text = "Register";
            this.RegBtn.UseVisualStyleBackColor = false;
            this.RegBtn.Click += new System.EventHandler(this.RegBtn_Click);
            // 
            // BackToLoginBtn
            // 
            this.BackToLoginBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BackToLoginBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.BackToLoginBtn.BorderRadius = 20;
            this.BackToLoginBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.BackToLoginBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BackToLoginBtn.Font = new System.Drawing.Font("Courier New", 7.8F);
            this.BackToLoginBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.BackToLoginBtn.Location = new System.Drawing.Point(494, 458);
            this.BackToLoginBtn.Name = "BackToLoginBtn";
            this.BackToLoginBtn.Size = new System.Drawing.Size(119, 38);
            this.BackToLoginBtn.TabIndex = 14;
            this.BackToLoginBtn.Text = "Login";
            this.BackToLoginBtn.UseVisualStyleBackColor = false;
            this.BackToLoginBtn.Click += new System.EventHandler(this.BackToLoginBtn_Click);
            // 
            // RegisterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkTurquoise;
            this.ClientSize = new System.Drawing.Size(732, 508);
            this.Controls.Add(this.ShowPasswordBtn);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.PassBox);
            this.Controls.Add(this.EmailBox);
            this.Controls.Add(this.RegBtn);
            this.Controls.Add(this.BackToLoginBtn);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.UserBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "RegisterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RegisterForm";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label3;
        private Guna.UI.WinForms.GunaTextBox UserBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
      //  private System.Windows.Forms.Button BackToLoginBtn;
        //private System.Windows.Forms.Button RegBtn;
        private Guna.UI.WinForms.GunaTextBox EmailBox;
        private Guna.UI.WinForms.GunaTextBox PassBox;
        private System.Windows.Forms.Label label5;
        private RoundedButton ShowPasswordBtn,RegBtn, BackToLoginBtn;
    }
}