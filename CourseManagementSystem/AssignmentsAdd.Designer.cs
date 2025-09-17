namespace CourseManagementSystem
{
    partial class AssignmentsAdd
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AssignmentsAdd));
            this.assignmentsgrid = new System.Windows.Forms.DataGridView();
            this.clearcABTN = new System.Windows.Forms.Button();
            this.updateABTN = new System.Windows.Forms.Button();
            this.addAssignments = new System.Windows.Forms.Panel();
            this.AssignmentDueDate = new System.Windows.Forms.DateTimePicker();
            this.AssignmentHandOutDate = new System.Windows.Forms.DateTimePicker();
            this.assignments = new System.Windows.Forms.Label();
            this.removeABTN = new System.Windows.Forms.Button();
            this.addABTN = new System.Windows.Forms.Button();
            this.AddAssignemntDescription = new System.Windows.Forms.TextBox();
            this.AddAssignemntTitle = new System.Windows.Forms.TextBox();
            this.Assignemnt_ID = new System.Windows.Forms.TextBox();
            this.DDate = new System.Windows.Forms.Label();
            this.ATitle = new System.Windows.Forms.Label();
            this.Adescription = new System.Windows.Forms.Label();
            this.HODate = new System.Windows.Forms.Label();
            this.Aid1 = new System.Windows.Forms.Label();
            this.Enrollmentbtn3 = new System.Windows.Forms.Button();
            this.AssignmentbtnA = new System.Windows.Forms.Button();
            this.StudentbtnA = new System.Windows.Forms.Button();
            this.CoursebtnA = new System.Windows.Forms.Button();
            this.c2Assignments = new System.Windows.Forms.Label();
            this.cAssignments = new System.Windows.Forms.Label();
            this.sidePanelAssignments = new System.Windows.Forms.Panel();
            this.signoutTeachersAssignments = new System.Windows.Forms.Label();
            this.DashsbtnA = new System.Windows.Forms.Button();
            this.topPanel3Assignments = new System.Windows.Forms.Panel();
            this.newLogoAssignments = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.assignmentsgrid)).BeginInit();
            this.addAssignments.SuspendLayout();
            this.sidePanelAssignments.SuspendLayout();
            this.topPanel3Assignments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.newLogoAssignments)).BeginInit();
            this.SuspendLayout();
            // 
            // assignmentsgrid
            // 
            this.assignmentsgrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.assignmentsgrid.Location = new System.Drawing.Point(234, 85);
            this.assignmentsgrid.Name = "assignmentsgrid";
            this.assignmentsgrid.Size = new System.Drawing.Size(538, 188);
            this.assignmentsgrid.TabIndex = 16;
            this.assignmentsgrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.assignmentsgrid_CellContentClick);
            // 
            // clearcABTN
            // 
            this.clearcABTN.BackColor = System.Drawing.Color.Red;
            this.clearcABTN.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.clearcABTN.FlatAppearance.BorderSize = 2;
            this.clearcABTN.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.clearcABTN.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.clearcABTN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearcABTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clearcABTN.ForeColor = System.Drawing.Color.White;
            this.clearcABTN.Location = new System.Drawing.Point(395, 131);
            this.clearcABTN.Name = "clearcABTN";
            this.clearcABTN.Size = new System.Drawing.Size(92, 34);
            this.clearcABTN.TabIndex = 18;
            this.clearcABTN.Text = "Clear";
            this.clearcABTN.UseVisualStyleBackColor = false;
            this.clearcABTN.Click += new System.EventHandler(this.clearcABTN_Click);
            // 
            // updateABTN
            // 
            this.updateABTN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.updateABTN.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.updateABTN.FlatAppearance.BorderSize = 2;
            this.updateABTN.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Navy;
            this.updateABTN.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Navy;
            this.updateABTN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.updateABTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.updateABTN.ForeColor = System.Drawing.Color.White;
            this.updateABTN.Location = new System.Drawing.Point(155, 132);
            this.updateABTN.Name = "updateABTN";
            this.updateABTN.Size = new System.Drawing.Size(92, 34);
            this.updateABTN.TabIndex = 17;
            this.updateABTN.Text = "Update";
            this.updateABTN.UseVisualStyleBackColor = false;
            this.updateABTN.Click += new System.EventHandler(this.updateABTN_Click);
            // 
            // addAssignments
            // 
            this.addAssignments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.addAssignments.Controls.Add(this.AssignmentDueDate);
            this.addAssignments.Controls.Add(this.AssignmentHandOutDate);
            this.addAssignments.Controls.Add(this.clearcABTN);
            this.addAssignments.Controls.Add(this.updateABTN);
            this.addAssignments.Controls.Add(this.assignments);
            this.addAssignments.Controls.Add(this.removeABTN);
            this.addAssignments.Controls.Add(this.addABTN);
            this.addAssignments.Controls.Add(this.AddAssignemntDescription);
            this.addAssignments.Controls.Add(this.AddAssignemntTitle);
            this.addAssignments.Controls.Add(this.Assignemnt_ID);
            this.addAssignments.Controls.Add(this.DDate);
            this.addAssignments.Controls.Add(this.ATitle);
            this.addAssignments.Controls.Add(this.Adescription);
            this.addAssignments.Controls.Add(this.HODate);
            this.addAssignments.Controls.Add(this.Aid1);
            this.addAssignments.Location = new System.Drawing.Point(234, 291);
            this.addAssignments.Name = "addAssignments";
            this.addAssignments.Size = new System.Drawing.Size(538, 178);
            this.addAssignments.TabIndex = 19;
            // 
            // AssignmentDueDate
            // 
            this.AssignmentDueDate.Location = new System.Drawing.Point(368, 95);
            this.AssignmentDueDate.Name = "AssignmentDueDate";
            this.AssignmentDueDate.Size = new System.Drawing.Size(149, 20);
            this.AssignmentDueDate.TabIndex = 32;
            // 
            // AssignmentHandOutDate
            // 
            this.AssignmentHandOutDate.Location = new System.Drawing.Point(368, 60);
            this.AssignmentHandOutDate.Name = "AssignmentHandOutDate";
            this.AssignmentHandOutDate.Size = new System.Drawing.Size(149, 20);
            this.AssignmentHandOutDate.TabIndex = 31;
            // 
            // assignments
            // 
            this.assignments.AutoSize = true;
            this.assignments.Font = new System.Drawing.Font("Modern No. 20", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.assignments.Location = new System.Drawing.Point(332, 17);
            this.assignments.Name = "assignments";
            this.assignments.Size = new System.Drawing.Size(132, 25);
            this.assignments.TabIndex = 16;
            this.assignments.Text = "Assignments";
            // 
            // removeABTN
            // 
            this.removeABTN.BackColor = System.Drawing.Color.Red;
            this.removeABTN.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.removeABTN.FlatAppearance.BorderSize = 2;
            this.removeABTN.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.removeABTN.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.removeABTN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.removeABTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.removeABTN.ForeColor = System.Drawing.Color.White;
            this.removeABTN.Location = new System.Drawing.Point(276, 132);
            this.removeABTN.Name = "removeABTN";
            this.removeABTN.Size = new System.Drawing.Size(92, 34);
            this.removeABTN.TabIndex = 11;
            this.removeABTN.Text = "Remove";
            this.removeABTN.UseVisualStyleBackColor = false;
            this.removeABTN.Click += new System.EventHandler(this.removeABTN_Click);
            // 
            // addABTN
            // 
            this.addABTN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.addABTN.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.addABTN.FlatAppearance.BorderSize = 2;
            this.addABTN.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Navy;
            this.addABTN.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Navy;
            this.addABTN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addABTN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addABTN.ForeColor = System.Drawing.Color.White;
            this.addABTN.Location = new System.Drawing.Point(32, 131);
            this.addABTN.Name = "addABTN";
            this.addABTN.Size = new System.Drawing.Size(92, 34);
            this.addABTN.TabIndex = 10;
            this.addABTN.Text = "Add";
            this.addABTN.UseVisualStyleBackColor = false;
            this.addABTN.Click += new System.EventHandler(this.addABTN_Click);
            // 
            // AddAssignemntDescription
            // 
            this.AddAssignemntDescription.Location = new System.Drawing.Point(113, 91);
            this.AddAssignemntDescription.Name = "AddAssignemntDescription";
            this.AddAssignemntDescription.Size = new System.Drawing.Size(149, 20);
            this.AddAssignemntDescription.TabIndex = 8;
            // 
            // AddAssignemntTitle
            // 
            this.AddAssignemntTitle.Location = new System.Drawing.Point(114, 61);
            this.AddAssignemntTitle.Name = "AddAssignemntTitle";
            this.AddAssignemntTitle.Size = new System.Drawing.Size(149, 20);
            this.AddAssignemntTitle.TabIndex = 6;
            // 
            // Assignemnt_ID
            // 
            this.Assignemnt_ID.Location = new System.Drawing.Point(114, 27);
            this.Assignemnt_ID.Name = "Assignemnt_ID";
            this.Assignemnt_ID.Size = new System.Drawing.Size(149, 20);
            this.Assignemnt_ID.TabIndex = 5;
            // 
            // DDate
            // 
            this.DDate.AutoSize = true;
            this.DDate.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DDate.Location = new System.Drawing.Point(276, 97);
            this.DDate.Name = "DDate";
            this.DDate.Size = new System.Drawing.Size(60, 14);
            this.DDate.TabIndex = 4;
            this.DDate.Text = "Due Date";
            // 
            // ATitle
            // 
            this.ATitle.AutoSize = true;
            this.ATitle.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ATitle.Location = new System.Drawing.Point(14, 64);
            this.ATitle.Name = "ATitle";
            this.ATitle.Size = new System.Drawing.Size(32, 14);
            this.ATitle.TabIndex = 3;
            this.ATitle.Text = "Title";
            // 
            // Adescription
            // 
            this.Adescription.AutoSize = true;
            this.Adescription.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Adescription.Location = new System.Drawing.Point(14, 97);
            this.Adescription.Name = "Adescription";
            this.Adescription.Size = new System.Drawing.Size(74, 14);
            this.Adescription.TabIndex = 2;
            this.Adescription.Text = "Description";
            // 
            // HODate
            // 
            this.HODate.AutoSize = true;
            this.HODate.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HODate.Location = new System.Drawing.Point(273, 63);
            this.HODate.Name = "HODate";
            this.HODate.Size = new System.Drawing.Size(89, 14);
            this.HODate.TabIndex = 1;
            this.HODate.Text = "HandOut Date";
            // 
            // Aid1
            // 
            this.Aid1.AutoSize = true;
            this.Aid1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Aid1.Location = new System.Drawing.Point(14, 32);
            this.Aid1.Name = "Aid1";
            this.Aid1.Size = new System.Drawing.Size(93, 14);
            this.Aid1.TabIndex = 0;
            this.Aid1.Text = "Assignemnt ID";
            // 
            // Enrollmentbtn3
            // 
            this.Enrollmentbtn3.BackColor = System.Drawing.Color.Linen;
            this.Enrollmentbtn3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Enrollmentbtn3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.Enrollmentbtn3.FlatAppearance.BorderSize = 2;
            this.Enrollmentbtn3.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightBlue;
            this.Enrollmentbtn3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightBlue;
            this.Enrollmentbtn3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Enrollmentbtn3.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Enrollmentbtn3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.Enrollmentbtn3.Location = new System.Drawing.Point(12, 276);
            this.Enrollmentbtn3.Name = "Enrollmentbtn3";
            this.Enrollmentbtn3.Size = new System.Drawing.Size(189, 39);
            this.Enrollmentbtn3.TabIndex = 5;
            this.Enrollmentbtn3.Text = "ENROLMENTS";
            this.Enrollmentbtn3.UseVisualStyleBackColor = false;
            this.Enrollmentbtn3.Click += new System.EventHandler(this.Enrollmentbtn3_Click);
            // 
            // AssignmentbtnA
            // 
            this.AssignmentbtnA.BackColor = System.Drawing.Color.LightSkyBlue;
            this.AssignmentbtnA.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AssignmentbtnA.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.AssignmentbtnA.FlatAppearance.BorderSize = 2;
            this.AssignmentbtnA.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightBlue;
            this.AssignmentbtnA.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightBlue;
            this.AssignmentbtnA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AssignmentbtnA.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AssignmentbtnA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.AssignmentbtnA.Location = new System.Drawing.Point(12, 217);
            this.AssignmentbtnA.Name = "AssignmentbtnA";
            this.AssignmentbtnA.Size = new System.Drawing.Size(189, 39);
            this.AssignmentbtnA.TabIndex = 4;
            this.AssignmentbtnA.Text = "ASSIGNMENTS";
            this.AssignmentbtnA.UseVisualStyleBackColor = false;
            this.AssignmentbtnA.Click += new System.EventHandler(this.AssignmentbtnA_Click);
            // 
            // StudentbtnA
            // 
            this.StudentbtnA.BackColor = System.Drawing.Color.Linen;
            this.StudentbtnA.Cursor = System.Windows.Forms.Cursors.Hand;
            this.StudentbtnA.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.StudentbtnA.FlatAppearance.BorderSize = 2;
            this.StudentbtnA.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightBlue;
            this.StudentbtnA.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightBlue;
            this.StudentbtnA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.StudentbtnA.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudentbtnA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.StudentbtnA.Location = new System.Drawing.Point(13, 91);
            this.StudentbtnA.Name = "StudentbtnA";
            this.StudentbtnA.Size = new System.Drawing.Size(189, 39);
            this.StudentbtnA.TabIndex = 2;
            this.StudentbtnA.Text = "STUDENTS";
            this.StudentbtnA.UseVisualStyleBackColor = false;
            this.StudentbtnA.Click += new System.EventHandler(this.StudentbtnA_Click);
            // 
            // CoursebtnA
            // 
            this.CoursebtnA.BackColor = System.Drawing.Color.Linen;
            this.CoursebtnA.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CoursebtnA.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.CoursebtnA.FlatAppearance.BorderSize = 2;
            this.CoursebtnA.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightBlue;
            this.CoursebtnA.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightBlue;
            this.CoursebtnA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CoursebtnA.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CoursebtnA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.CoursebtnA.Location = new System.Drawing.Point(12, 155);
            this.CoursebtnA.Name = "CoursebtnA";
            this.CoursebtnA.Size = new System.Drawing.Size(189, 39);
            this.CoursebtnA.TabIndex = 3;
            this.CoursebtnA.Text = "COURSES";
            this.CoursebtnA.UseVisualStyleBackColor = false;
            this.CoursebtnA.Click += new System.EventHandler(this.CoursebtnA_Click);
            // 
            // c2Assignments
            // 
            this.c2Assignments.AutoSize = true;
            this.c2Assignments.BackColor = System.Drawing.Color.Transparent;
            this.c2Assignments.Font = new System.Drawing.Font("Modern No. 20", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.c2Assignments.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.c2Assignments.Location = new System.Drawing.Point(374, 32);
            this.c2Assignments.Name = "c2Assignments";
            this.c2Assignments.Size = new System.Drawing.Size(213, 20);
            this.c2Assignments.TabIndex = 8;
            this.c2Assignments.Text = "Your Course, Our System!";
            // 
            // cAssignments
            // 
            this.cAssignments.AutoSize = true;
            this.cAssignments.BackColor = System.Drawing.Color.Transparent;
            this.cAssignments.Font = new System.Drawing.Font("Modern No. 20", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cAssignments.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.cAssignments.Location = new System.Drawing.Point(311, 13);
            this.cAssignments.Name = "cAssignments";
            this.cAssignments.Size = new System.Drawing.Size(353, 20);
            this.cAssignments.TabIndex = 7;
            this.cAssignments.Text = "Empower Learning, Simplify Management: ";
            // 
            // sidePanelAssignments
            // 
            this.sidePanelAssignments.BackColor = System.Drawing.Color.White;
            this.sidePanelAssignments.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("sidePanelAssignments.BackgroundImage")));
            this.sidePanelAssignments.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.sidePanelAssignments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.sidePanelAssignments.Controls.Add(this.signoutTeachersAssignments);
            this.sidePanelAssignments.Controls.Add(this.DashsbtnA);
            this.sidePanelAssignments.Controls.Add(this.StudentbtnA);
            this.sidePanelAssignments.Controls.Add(this.Enrollmentbtn3);
            this.sidePanelAssignments.Controls.Add(this.CoursebtnA);
            this.sidePanelAssignments.Controls.Add(this.AssignmentbtnA);
            this.sidePanelAssignments.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidePanelAssignments.Location = new System.Drawing.Point(0, 68);
            this.sidePanelAssignments.Name = "sidePanelAssignments";
            this.sidePanelAssignments.Size = new System.Drawing.Size(217, 413);
            this.sidePanelAssignments.TabIndex = 18;
            // 
            // signoutTeachersAssignments
            // 
            this.signoutTeachersAssignments.AutoSize = true;
            this.signoutTeachersAssignments.BackColor = System.Drawing.Color.Red;
            this.signoutTeachersAssignments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.signoutTeachersAssignments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.signoutTeachersAssignments.Font = new System.Drawing.Font("Tahoma", 11F);
            this.signoutTeachersAssignments.ForeColor = System.Drawing.Color.Linen;
            this.signoutTeachersAssignments.Image = ((System.Drawing.Image)(resources.GetObject("signoutTeachersAssignments.Image")));
            this.signoutTeachersAssignments.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.signoutTeachersAssignments.Location = new System.Drawing.Point(15, 372);
            this.signoutTeachersAssignments.Name = "signoutTeachersAssignments";
            this.signoutTeachersAssignments.Size = new System.Drawing.Size(108, 18);
            this.signoutTeachersAssignments.TabIndex = 9;
            this.signoutTeachersAssignments.Text = "    Sign Out     ";
            this.signoutTeachersAssignments.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.signoutTeachersAssignments.Click += new System.EventHandler(this.signoutTeachersAssignments_Click);
            // 
            // DashsbtnA
            // 
            this.DashsbtnA.BackColor = System.Drawing.Color.Linen;
            this.DashsbtnA.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DashsbtnA.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.DashsbtnA.FlatAppearance.BorderSize = 2;
            this.DashsbtnA.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightBlue;
            this.DashsbtnA.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightBlue;
            this.DashsbtnA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DashsbtnA.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DashsbtnA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.DashsbtnA.Location = new System.Drawing.Point(12, 26);
            this.DashsbtnA.Name = "DashsbtnA";
            this.DashsbtnA.Size = new System.Drawing.Size(189, 39);
            this.DashsbtnA.TabIndex = 1;
            this.DashsbtnA.Text = "DASHBOARD";
            this.DashsbtnA.UseVisualStyleBackColor = false;
            this.DashsbtnA.Click += new System.EventHandler(this.DashsbtnA_Click);
            // 
            // topPanel3Assignments
            // 
            this.topPanel3Assignments.BackColor = System.Drawing.Color.White;
            this.topPanel3Assignments.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("topPanel3Assignments.BackgroundImage")));
            this.topPanel3Assignments.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.topPanel3Assignments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.topPanel3Assignments.Controls.Add(this.c2Assignments);
            this.topPanel3Assignments.Controls.Add(this.cAssignments);
            this.topPanel3Assignments.Controls.Add(this.newLogoAssignments);
            this.topPanel3Assignments.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel3Assignments.Location = new System.Drawing.Point(0, 0);
            this.topPanel3Assignments.Name = "topPanel3Assignments";
            this.topPanel3Assignments.Size = new System.Drawing.Size(790, 68);
            this.topPanel3Assignments.TabIndex = 17;
            // 
            // newLogoAssignments
            // 
            this.newLogoAssignments.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.newLogoAssignments.BackColor = System.Drawing.Color.Transparent;
            this.newLogoAssignments.Image = ((System.Drawing.Image)(resources.GetObject("newLogoAssignments.Image")));
            this.newLogoAssignments.Location = new System.Drawing.Point(21, 14);
            this.newLogoAssignments.Name = "newLogoAssignments";
            this.newLogoAssignments.Size = new System.Drawing.Size(225, 39);
            this.newLogoAssignments.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.newLogoAssignments.TabIndex = 0;
            this.newLogoAssignments.TabStop = false;
            // 
            // AssignmentsAdd
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(790, 481);
            this.Controls.Add(this.assignmentsgrid);
            this.Controls.Add(this.addAssignments);
            this.Controls.Add(this.sidePanelAssignments);
            this.Controls.Add(this.topPanel3Assignments);
            this.Name = "AssignmentsAdd";
            this.Text = "AssignmentsAdd";
            ((System.ComponentModel.ISupportInitialize)(this.assignmentsgrid)).EndInit();
            this.addAssignments.ResumeLayout(false);
            this.addAssignments.PerformLayout();
            this.sidePanelAssignments.ResumeLayout(false);
            this.sidePanelAssignments.PerformLayout();
            this.topPanel3Assignments.ResumeLayout(false);
            this.topPanel3Assignments.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.newLogoAssignments)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label signoutTeachersAssignments;
        private System.Windows.Forms.DataGridView assignmentsgrid;
        private System.Windows.Forms.Button clearcABTN;
        private System.Windows.Forms.Button updateABTN;
        private System.Windows.Forms.Panel addAssignments;
        private System.Windows.Forms.Label assignments;
        private System.Windows.Forms.Button removeABTN;
        private System.Windows.Forms.Button addABTN;
        private System.Windows.Forms.TextBox AddAssignemntDescription;
        private System.Windows.Forms.TextBox AddAssignemntTitle;
        private System.Windows.Forms.TextBox Assignemnt_ID;
        private System.Windows.Forms.Label DDate;
        private System.Windows.Forms.Label ATitle;
        private System.Windows.Forms.Label Adescription;
        private System.Windows.Forms.Label HODate;
        private System.Windows.Forms.Label Aid1;
        private System.Windows.Forms.Button Enrollmentbtn3;
        private System.Windows.Forms.Button AssignmentbtnA;
        private System.Windows.Forms.Button StudentbtnA;
        private System.Windows.Forms.Button CoursebtnA;
        private System.Windows.Forms.Label c2Assignments;
        private System.Windows.Forms.Label cAssignments;
        private System.Windows.Forms.PictureBox newLogoAssignments;
        private System.Windows.Forms.Panel sidePanelAssignments;
        private System.Windows.Forms.Button DashsbtnA;
        private System.Windows.Forms.Panel topPanel3Assignments;
        private System.Windows.Forms.DateTimePicker AssignmentHandOutDate;
        private System.Windows.Forms.DateTimePicker AssignmentDueDate;
    }
}