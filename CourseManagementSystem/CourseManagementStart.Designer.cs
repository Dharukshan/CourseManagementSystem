namespace CourseManagementSystem
{
    partial class CourseManagementStart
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CourseManagementStart));
            this.StartUpPicture = new System.Windows.Forms.PictureBox();
            this.Welcome = new System.Windows.Forms.Label();
            this.StudentDirects = new System.Windows.Forms.Button();
            this.InstructorDirects = new System.Windows.Forms.Button();
            this.AdminBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.StartUpPicture)).BeginInit();
            this.SuspendLayout();
            // 
            // StartUpPicture
            // 
            this.StartUpPicture.Image = ((System.Drawing.Image)(resources.GetObject("StartUpPicture.Image")));
            this.StartUpPicture.Location = new System.Drawing.Point(-84, -1);
            this.StartUpPicture.Name = "StartUpPicture";
            this.StartUpPicture.Size = new System.Drawing.Size(405, 371);
            this.StartUpPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.StartUpPicture.TabIndex = 0;
            this.StartUpPicture.TabStop = false;
            // 
            // Welcome
            // 
            this.Welcome.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Welcome.AutoSize = true;
            this.Welcome.BackColor = System.Drawing.Color.Transparent;
            this.Welcome.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Welcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.Welcome.Location = new System.Drawing.Point(332, 65);
            this.Welcome.Name = "Welcome";
            this.Welcome.Size = new System.Drawing.Size(281, 69);
            this.Welcome.TabIndex = 17;
            this.Welcome.Text = "Welcome To\r\nCourse Management System\r\n\r\n";
            this.Welcome.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // StudentDirects
            // 
            this.StudentDirects.BackColor = System.Drawing.Color.Transparent;
            this.StudentDirects.Cursor = System.Windows.Forms.Cursors.Hand;
            this.StudentDirects.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.StudentDirects.FlatAppearance.CheckedBackColor = System.Drawing.Color.SkyBlue;
            this.StudentDirects.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.StudentDirects.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudentDirects.ForeColor = System.Drawing.Color.Black;
            this.StudentDirects.Location = new System.Drawing.Point(420, 260);
            this.StudentDirects.Name = "StudentDirects";
            this.StudentDirects.Size = new System.Drawing.Size(96, 42);
            this.StudentDirects.TabIndex = 18;
            this.StudentDirects.Text = "Student";
            this.StudentDirects.UseVisualStyleBackColor = false;
            this.StudentDirects.Click += new System.EventHandler(this.StudentDirects_Click);
            // 
            // InstructorDirects
            // 
            this.InstructorDirects.BackColor = System.Drawing.Color.Transparent;
            this.InstructorDirects.Cursor = System.Windows.Forms.Cursors.Hand;
            this.InstructorDirects.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.InstructorDirects.FlatAppearance.BorderSize = 2;
            this.InstructorDirects.FlatAppearance.CheckedBackColor = System.Drawing.Color.SkyBlue;
            this.InstructorDirects.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.InstructorDirects.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.InstructorDirects.ForeColor = System.Drawing.Color.Black;
            this.InstructorDirects.Location = new System.Drawing.Point(420, 198);
            this.InstructorDirects.Name = "InstructorDirects";
            this.InstructorDirects.Size = new System.Drawing.Size(96, 42);
            this.InstructorDirects.TabIndex = 19;
            this.InstructorDirects.Text = "Instructor";
            this.InstructorDirects.UseVisualStyleBackColor = false;
            this.InstructorDirects.Click += new System.EventHandler(this.InstructorDirects_Click);
            // 
            // AdminBtn
            // 
            this.AdminBtn.BackColor = System.Drawing.Color.Transparent;
            this.AdminBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AdminBtn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.AdminBtn.FlatAppearance.BorderSize = 2;
            this.AdminBtn.FlatAppearance.CheckedBackColor = System.Drawing.Color.SkyBlue;
            this.AdminBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AdminBtn.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminBtn.ForeColor = System.Drawing.Color.Black;
            this.AdminBtn.Location = new System.Drawing.Point(420, 137);
            this.AdminBtn.Name = "AdminBtn";
            this.AdminBtn.Size = new System.Drawing.Size(96, 42);
            this.AdminBtn.TabIndex = 20;
            this.AdminBtn.Text = "Admin";
            this.AdminBtn.UseVisualStyleBackColor = false;
            this.AdminBtn.Click += new System.EventHandler(this.AdminBtn_Click);
            // 
            // CourseManagementStart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(625, 364);
            this.Controls.Add(this.AdminBtn);
            this.Controls.Add(this.InstructorDirects);
            this.Controls.Add(this.StudentDirects);
            this.Controls.Add(this.Welcome);
            this.Controls.Add(this.StartUpPicture);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Name = "CourseManagementStart";
            this.Text = "CourseManagementStart";
            this.Load += new System.EventHandler(this.CourseManagementStart_Load);
            ((System.ComponentModel.ISupportInitialize)(this.StartUpPicture)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox StartUpPicture;
        private System.Windows.Forms.Label Welcome;
        private System.Windows.Forms.Button StudentDirects;
        private System.Windows.Forms.Button InstructorDirects;
        private System.Windows.Forms.Button AdminBtn;
    }
}