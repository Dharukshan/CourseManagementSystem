namespace CourseManagementSystem
{
    partial class AdminLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminLogin));
            this.AdminBackBtn = new System.Windows.Forms.Button();
            this.AdminshowPassword = new System.Windows.Forms.CheckBox();
            this.AdminLoginInfo = new System.Windows.Forms.Label();
            this.AdminPasswd = new System.Windows.Forms.TextBox();
            this.AdminPassword = new System.Windows.Forms.Label();
            this.AdminID = new System.Windows.Forms.Label();
            this.AdminUsername = new System.Windows.Forms.TextBox();
            this.AdminloginBTN = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // AdminBackBtn
            // 
            this.AdminBackBtn.BackColor = System.Drawing.Color.Red;
            this.AdminBackBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AdminBackBtn.FlatAppearance.BorderSize = 0;
            this.AdminBackBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AdminBackBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminBackBtn.ForeColor = System.Drawing.Color.White;
            this.AdminBackBtn.Location = new System.Drawing.Point(403, 278);
            this.AdminBackBtn.Name = "AdminBackBtn";
            this.AdminBackBtn.Size = new System.Drawing.Size(78, 29);
            this.AdminBackBtn.TabIndex = 18;
            this.AdminBackBtn.Text = "Back";
            this.AdminBackBtn.UseVisualStyleBackColor = false;
            this.AdminBackBtn.Click += new System.EventHandler(this.AdminBackBtn_Click);
            // 
            // AdminshowPassword
            // 
            this.AdminshowPassword.AutoSize = true;
            this.AdminshowPassword.BackColor = System.Drawing.Color.Transparent;
            this.AdminshowPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AdminshowPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminshowPassword.Location = new System.Drawing.Point(321, 244);
            this.AdminshowPassword.Name = "AdminshowPassword";
            this.AdminshowPassword.Size = new System.Drawing.Size(102, 17);
            this.AdminshowPassword.TabIndex = 17;
            this.AdminshowPassword.Text = "Show Password";
            this.AdminshowPassword.UseVisualStyleBackColor = false;
            this.AdminshowPassword.CheckedChanged += new System.EventHandler(this.AdminshowPassword_CheckedChanged);
            // 
            // AdminLoginInfo
            // 
            this.AdminLoginInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.AdminLoginInfo.AutoSize = true;
            this.AdminLoginInfo.BackColor = System.Drawing.Color.Transparent;
            this.AdminLoginInfo.Font = new System.Drawing.Font("Modern No. 20", 25.25F);
            this.AdminLoginInfo.Location = new System.Drawing.Point(365, 83);
            this.AdminLoginInfo.Name = "AdminLoginInfo";
            this.AdminLoginInfo.Size = new System.Drawing.Size(200, 35);
            this.AdminLoginInfo.TabIndex = 16;
            this.AdminLoginInfo.Text = "Admin Login";
            // 
            // AdminPasswd
            // 
            this.AdminPasswd.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.AdminPasswd.Location = new System.Drawing.Point(320, 217);
            this.AdminPasswd.Name = "AdminPasswd";
            this.AdminPasswd.PasswordChar = '*';
            this.AdminPasswd.Size = new System.Drawing.Size(257, 20);
            this.AdminPasswd.TabIndex = 15;
            // 
            // AdminPassword
            // 
            this.AdminPassword.AutoSize = true;
            this.AdminPassword.BackColor = System.Drawing.Color.Transparent;
            this.AdminPassword.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminPassword.Location = new System.Drawing.Point(318, 194);
            this.AdminPassword.Name = "AdminPassword";
            this.AdminPassword.Size = new System.Drawing.Size(67, 16);
            this.AdminPassword.TabIndex = 14;
            this.AdminPassword.Text = "Password:";
            // 
            // AdminID
            // 
            this.AdminID.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.AdminID.AutoSize = true;
            this.AdminID.BackColor = System.Drawing.Color.Transparent;
            this.AdminID.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminID.Location = new System.Drawing.Point(318, 140);
            this.AdminID.Name = "AdminID";
            this.AdminID.Size = new System.Drawing.Size(70, 16);
            this.AdminID.TabIndex = 13;
            this.AdminID.Text = "Username:";
            // 
            // AdminUsername
            // 
            this.AdminUsername.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.AdminUsername.Location = new System.Drawing.Point(320, 163);
            this.AdminUsername.Name = "AdminUsername";
            this.AdminUsername.Size = new System.Drawing.Size(258, 20);
            this.AdminUsername.TabIndex = 12;
            // 
            // AdminloginBTN
            // 
            this.AdminloginBTN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.AdminloginBTN.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AdminloginBTN.FlatAppearance.BorderSize = 0;
            this.AdminloginBTN.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Navy;
            this.AdminloginBTN.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Navy;
            this.AdminloginBTN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AdminloginBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminloginBTN.ForeColor = System.Drawing.Color.White;
            this.AdminloginBTN.Location = new System.Drawing.Point(319, 278);
            this.AdminloginBTN.Name = "AdminloginBTN";
            this.AdminloginBTN.Size = new System.Drawing.Size(75, 29);
            this.AdminloginBTN.TabIndex = 11;
            this.AdminloginBTN.Text = "Sign In";
            this.AdminloginBTN.UseVisualStyleBackColor = false;
            this.AdminloginBTN.Click += new System.EventHandler(this.AdminloginBTN_Click);
            // 
            // AdminLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(625, 364);
            this.Controls.Add(this.AdminBackBtn);
            this.Controls.Add(this.AdminshowPassword);
            this.Controls.Add(this.AdminLoginInfo);
            this.Controls.Add(this.AdminPasswd);
            this.Controls.Add(this.AdminPassword);
            this.Controls.Add(this.AdminID);
            this.Controls.Add(this.AdminUsername);
            this.Controls.Add(this.AdminloginBTN);
            this.Name = "AdminLogin";
            this.Text = "AdminLogin";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button AdminBackBtn;
        private System.Windows.Forms.CheckBox AdminshowPassword;
        private System.Windows.Forms.Label AdminLoginInfo;
        private System.Windows.Forms.TextBox AdminPasswd;
        private System.Windows.Forms.Label AdminPassword;
        private System.Windows.Forms.Label AdminID;
        private System.Windows.Forms.TextBox AdminUsername;
        private System.Windows.Forms.Button AdminloginBTN;
    }
}