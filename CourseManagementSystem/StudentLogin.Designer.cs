namespace CourseManagementSystem
{
    partial class StudentLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentLogin));
            this.StudentLoginCancelBtn = new System.Windows.Forms.Button();
            this.StudentshowPassword = new System.Windows.Forms.CheckBox();
            this.StudentLabel = new System.Windows.Forms.Label();
            this.StudentLoginPasswd = new System.Windows.Forms.TextBox();
            this.StudentPasswordID = new System.Windows.Forms.Label();
            this.StudentLoginID = new System.Windows.Forms.Label();
            this.StudentLoginUsername = new System.Windows.Forms.TextBox();
            this.StudentLoginBTN = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // StudentLoginCancelBtn
            // 
            this.StudentLoginCancelBtn.BackColor = System.Drawing.Color.Red;
            this.StudentLoginCancelBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.StudentLoginCancelBtn.FlatAppearance.BorderSize = 0;
            this.StudentLoginCancelBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.StudentLoginCancelBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudentLoginCancelBtn.ForeColor = System.Drawing.Color.White;
            this.StudentLoginCancelBtn.Location = new System.Drawing.Point(415, 267);
            this.StudentLoginCancelBtn.Name = "StudentLoginCancelBtn";
            this.StudentLoginCancelBtn.Size = new System.Drawing.Size(78, 29);
            this.StudentLoginCancelBtn.TabIndex = 18;
            this.StudentLoginCancelBtn.Text = "Back";
            this.StudentLoginCancelBtn.UseVisualStyleBackColor = false;
            this.StudentLoginCancelBtn.Click += new System.EventHandler(this.StudentLoginCancelBtn_Click);
            // 
            // StudentshowPassword
            // 
            this.StudentshowPassword.AutoSize = true;
            this.StudentshowPassword.BackColor = System.Drawing.Color.Transparent;
            this.StudentshowPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.StudentshowPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudentshowPassword.Location = new System.Drawing.Point(333, 233);
            this.StudentshowPassword.Name = "StudentshowPassword";
            this.StudentshowPassword.Size = new System.Drawing.Size(102, 17);
            this.StudentshowPassword.TabIndex = 17;
            this.StudentshowPassword.Text = "Show Password";
            this.StudentshowPassword.UseVisualStyleBackColor = false;
            this.StudentshowPassword.CheckedChanged += new System.EventHandler(this.StudentshowPassword_CheckedChanged);
            // 
            // StudentLabel
            // 
            this.StudentLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.StudentLabel.AutoSize = true;
            this.StudentLabel.BackColor = System.Drawing.Color.Transparent;
            this.StudentLabel.Font = new System.Drawing.Font("Modern No. 20", 25.25F);
            this.StudentLabel.Location = new System.Drawing.Point(364, 71);
            this.StudentLabel.Name = "StudentLabel";
            this.StudentLabel.Size = new System.Drawing.Size(212, 35);
            this.StudentLabel.TabIndex = 16;
            this.StudentLabel.Text = "Student Login";
            // 
            // StudentLoginPasswd
            // 
            this.StudentLoginPasswd.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.StudentLoginPasswd.Location = new System.Drawing.Point(332, 206);
            this.StudentLoginPasswd.Name = "StudentLoginPasswd";
            this.StudentLoginPasswd.PasswordChar = '*';
            this.StudentLoginPasswd.Size = new System.Drawing.Size(257, 20);
            this.StudentLoginPasswd.TabIndex = 15;
            // 
            // StudentPasswordID
            // 
            this.StudentPasswordID.AutoSize = true;
            this.StudentPasswordID.BackColor = System.Drawing.Color.Transparent;
            this.StudentPasswordID.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudentPasswordID.Location = new System.Drawing.Point(330, 183);
            this.StudentPasswordID.Name = "StudentPasswordID";
            this.StudentPasswordID.Size = new System.Drawing.Size(67, 16);
            this.StudentPasswordID.TabIndex = 14;
            this.StudentPasswordID.Text = "Password:";
            // 
            // StudentLoginID
            // 
            this.StudentLoginID.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.StudentLoginID.AutoSize = true;
            this.StudentLoginID.BackColor = System.Drawing.Color.Transparent;
            this.StudentLoginID.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudentLoginID.Location = new System.Drawing.Point(330, 129);
            this.StudentLoginID.Name = "StudentLoginID";
            this.StudentLoginID.Size = new System.Drawing.Size(70, 16);
            this.StudentLoginID.TabIndex = 13;
            this.StudentLoginID.Text = "Username:";
            // 
            // StudentLoginUsername
            // 
            this.StudentLoginUsername.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.StudentLoginUsername.Location = new System.Drawing.Point(332, 152);
            this.StudentLoginUsername.Name = "StudentLoginUsername";
            this.StudentLoginUsername.Size = new System.Drawing.Size(258, 20);
            this.StudentLoginUsername.TabIndex = 12;
            // 
            // StudentLoginBTN
            // 
            this.StudentLoginBTN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.StudentLoginBTN.Cursor = System.Windows.Forms.Cursors.Hand;
            this.StudentLoginBTN.FlatAppearance.BorderSize = 0;
            this.StudentLoginBTN.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Navy;
            this.StudentLoginBTN.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Navy;
            this.StudentLoginBTN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.StudentLoginBTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudentLoginBTN.ForeColor = System.Drawing.Color.White;
            this.StudentLoginBTN.Location = new System.Drawing.Point(331, 267);
            this.StudentLoginBTN.Name = "StudentLoginBTN";
            this.StudentLoginBTN.Size = new System.Drawing.Size(75, 29);
            this.StudentLoginBTN.TabIndex = 11;
            this.StudentLoginBTN.Text = "Sign In";
            this.StudentLoginBTN.UseVisualStyleBackColor = false;
            this.StudentLoginBTN.Click += new System.EventHandler(this.StudentLoginBTN_Click);
            // 
            // StudentLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(625, 364);
            this.Controls.Add(this.StudentLoginCancelBtn);
            this.Controls.Add(this.StudentshowPassword);
            this.Controls.Add(this.StudentLabel);
            this.Controls.Add(this.StudentLoginPasswd);
            this.Controls.Add(this.StudentPasswordID);
            this.Controls.Add(this.StudentLoginID);
            this.Controls.Add(this.StudentLoginUsername);
            this.Controls.Add(this.StudentLoginBTN);
            this.Name = "StudentLogin";
            this.Text = "StudentLogin";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button StudentLoginCancelBtn;
        private System.Windows.Forms.CheckBox StudentshowPassword;
        private System.Windows.Forms.Label StudentLabel;
        private System.Windows.Forms.TextBox StudentLoginPasswd;
        private System.Windows.Forms.Label StudentPasswordID;
        private System.Windows.Forms.Label StudentLoginID;
        private System.Windows.Forms.TextBox StudentLoginUsername;
        private System.Windows.Forms.Button StudentLoginBTN;
    }
}