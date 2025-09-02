namespace StudentInformationSystem
{
    partial class StudentForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblStudentNumber = new Label();
            txtStudentNumber = new TextBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblMiddleName = new Label();
            txtMiddleName = new TextBox();
            lblGender = new Label();
            cmbGender = new ComboBox();
            lblBirthday = new Label();
            dtpBirthday = new DateTimePicker();
            lblBirthPlace = new Label();
            txtBirthPlace = new TextBox();
            lblCourse = new Label();
            cmbCourse = new ComboBox();
            lblDepartment = new Label();
            cmbDepartment = new ComboBox();
            btnSubmit = new Button();
            dgvStudents = new DataGridView();
            btnEdit = new Button();
            btnDelete = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // lblStudentNumber
            // 
            lblStudentNumber.AutoSize = true;
            lblStudentNumber.Location = new Point(36, 258);
            lblStudentNumber.Margin = new Padding(4, 0, 4, 0);
            lblStudentNumber.Name = "lblStudentNumber";
            lblStudentNumber.Size = new Size(103, 15);
            lblStudentNumber.TabIndex = 0;
            lblStudentNumber.Text = "SControl Number:";
            // 
            // txtStudentNumber
            // 
            txtStudentNumber.Location = new Point(153, 258);
            txtStudentNumber.Margin = new Padding(4, 3, 4, 3);
            txtStudentNumber.Name = "txtStudentNumber";
            txtStudentNumber.Size = new Size(233, 23);
            txtStudentNumber.TabIndex = 1;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(36, 293);
            lblLastName.Margin = new Padding(4, 0, 4, 0);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(66, 15);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "Last Name:";
            lblLastName.Click += lblLastName_Click;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(153, 293);
            txtLastName.Margin = new Padding(4, 3, 4, 3);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(233, 23);
            txtLastName.TabIndex = 3;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(36, 331);
            lblFirstName.Margin = new Padding(4, 0, 4, 0);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(67, 15);
            lblFirstName.TabIndex = 4;
            lblFirstName.Text = "First Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(153, 328);
            txtFirstName.Margin = new Padding(4, 3, 4, 3);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(233, 23);
            txtFirstName.TabIndex = 5;
            // 
            // lblMiddleName
            // 
            lblMiddleName.AutoSize = true;
            lblMiddleName.Location = new Point(36, 368);
            lblMiddleName.Margin = new Padding(4, 0, 4, 0);
            lblMiddleName.Name = "lblMiddleName";
            lblMiddleName.Size = new Size(82, 15);
            lblMiddleName.TabIndex = 6;
            lblMiddleName.Text = "Middle Name:";
            // 
            // txtMiddleName
            // 
            txtMiddleName.Location = new Point(153, 360);
            txtMiddleName.Margin = new Padding(4, 3, 4, 3);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(233, 23);
            txtMiddleName.TabIndex = 7;
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point(36, 400);
            lblGender.Margin = new Padding(4, 0, 4, 0);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(48, 15);
            lblGender.TabIndex = 8;
            lblGender.Text = "Gender:";
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            cmbGender.Location = new Point(153, 397);
            cmbGender.Margin = new Padding(4, 3, 4, 3);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(233, 23);
            cmbGender.TabIndex = 9;
            // 
            // lblBirthday
            // 
            lblBirthday.AutoSize = true;
            lblBirthday.Location = new Point(36, 435);
            lblBirthday.Margin = new Padding(4, 0, 4, 0);
            lblBirthday.Name = "lblBirthday";
            lblBirthday.Size = new Size(54, 15);
            lblBirthday.TabIndex = 10;
            lblBirthday.Text = "Birthday:";
            // 
            // dtpBirthday
            // 
            dtpBirthday.Location = new Point(153, 431);
            dtpBirthday.Margin = new Padding(4, 3, 4, 3);
            dtpBirthday.Name = "dtpBirthday";
            dtpBirthday.Size = new Size(233, 23);
            dtpBirthday.TabIndex = 11;
            // 
            // lblBirthPlace
            // 
            lblBirthPlace.AutoSize = true;
            lblBirthPlace.Location = new Point(36, 469);
            lblBirthPlace.Margin = new Padding(4, 0, 4, 0);
            lblBirthPlace.Name = "lblBirthPlace";
            lblBirthPlace.Size = new Size(66, 15);
            lblBirthPlace.TabIndex = 12;
            lblBirthPlace.Text = "Birth Place:";
            // 
            // txtBirthPlace
            // 
            txtBirthPlace.Location = new Point(153, 466);
            txtBirthPlace.Margin = new Padding(4, 3, 4, 3);
            txtBirthPlace.Name = "txtBirthPlace";
            txtBirthPlace.Size = new Size(233, 23);
            txtBirthPlace.TabIndex = 13;
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Location = new Point(36, 504);
            lblCourse.Margin = new Padding(4, 0, 4, 0);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(47, 15);
            lblCourse.TabIndex = 14;
            lblCourse.Text = "Course:";
            // 
            // cmbCourse
            // 
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(153, 500);
            cmbCourse.Margin = new Padding(4, 3, 4, 3);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(233, 23);
            cmbCourse.TabIndex = 15;
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Location = new Point(36, 539);
            lblDepartment.Margin = new Padding(4, 0, 4, 0);
            lblDepartment.Name = "lblDepartment";
            lblDepartment.Size = new Size(73, 15);
            lblDepartment.TabIndex = 16;
            lblDepartment.Text = "Department:";
            // 
            // cmbDepartment
            // 
            cmbDepartment.FormattingEnabled = true;
            cmbDepartment.Location = new Point(153, 535);
            cmbDepartment.Margin = new Padding(4, 3, 4, 3);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(233, 23);
            cmbDepartment.TabIndex = 17;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.FromArgb(0, 192, 0);
            btnSubmit.ForeColor = SystemColors.Control;
            btnSubmit.Location = new Point(39, 585);
            btnSubmit.Margin = new Padding(4, 3, 4, 3);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(117, 35);
            btnSubmit.TabIndex = 18;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += BtnSubmit_Click;
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.BackgroundColor = Color.White;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(36, 77);
            dgvStudents.Margin = new Padding(4, 3, 4, 3);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(362, 141);
            dgvStudents.TabIndex = 19;
            dgvStudents.CellClick += DgvStudents_CellClick;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = SystemColors.Highlight;
            btnEdit.ForeColor = SystemColors.ControlLightLight;
            btnEdit.Location = new Point(153, 585);
            btnEdit.Margin = new Padding(4, 3, 4, 3);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(117, 35);
            btnEdit.TabIndex = 20;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += BtnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.ForeColor = SystemColors.ControlLightLight;
            btnDelete.Location = new Point(269, 585);
            btnDelete.Margin = new Padding(4, 3, 4, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(117, 35);
            btnDelete.TabIndex = 21;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += BtnDelete_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(39, 42);
            lblSearch.Margin = new Padding(4, 0, 4, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(45, 15);
            lblSearch.TabIndex = 22;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(89, 35);
            txtSearch.Margin = new Padding(4, 3, 4, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(201, 23);
            txtSearch.TabIndex = 23;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(301, 34);
            btnSearch.Margin = new Padding(4, 3, 4, 3);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(85, 23);
            btnSearch.TabIndex = 24;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += BtnSearch_Click;
            // 
            // StudentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(428, 631);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(dgvStudents);
            Controls.Add(btnSubmit);
            Controls.Add(cmbDepartment);
            Controls.Add(lblDepartment);
            Controls.Add(cmbCourse);
            Controls.Add(lblCourse);
            Controls.Add(txtBirthPlace);
            Controls.Add(lblBirthPlace);
            Controls.Add(dtpBirthday);
            Controls.Add(lblBirthday);
            Controls.Add(cmbGender);
            Controls.Add(lblGender);
            Controls.Add(txtMiddleName);
            Controls.Add(lblMiddleName);
            Controls.Add(txtFirstName);
            Controls.Add(lblFirstName);
            Controls.Add(txtLastName);
            Controls.Add(lblLastName);
            Controls.Add(txtStudentNumber);
            Controls.Add(lblStudentNumber);
            Margin = new Padding(4, 3, 4, 3);
            Name = "StudentForm";
            Text = "Student Information System";
            Load += StudentForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblStudentNumber;
        private System.Windows.Forms.TextBox txtStudentNumber;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblMiddleName;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.Label lblBirthday;
        private System.Windows.Forms.DateTimePicker dtpBirthday;
        private System.Windows.Forms.Label lblBirthPlace;
        private System.Windows.Forms.TextBox txtBirthPlace;
        private System.Windows.Forms.Label lblCourse;
        private System.Windows.Forms.ComboBox cmbCourse;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.ComboBox cmbDepartment;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
    }
}