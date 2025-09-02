using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;

namespace StudentInformationSystem
{
    public partial class StudentForm : Form
    {
        private readonly string connectionString = "server=localhost;database=studentinfo_db;uid=root;pwd=;";
        private bool isEditMode = false;
        private string selectedStudentNumber = string.Empty;

        public StudentForm()
        {
            InitializeComponent();
            LoadDepartments();
            LoadCourses();
            SetupKeyPressEvents();
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void SetupKeyPressEvents()
        {
            txtStudentNumber.KeyPress += TextBox_KeyPress;
            txtLastName.KeyPress += TextBox_KeyPress;
            txtFirstName.KeyPress += TextBox_KeyPress;
            txtMiddleName.KeyPress += TextBox_KeyPress;
            txtBirthPlace.KeyPress += TextBox_KeyPress;
        }

        private void TextBox_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (sender is Control control && e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                SelectNextControl(control, true, true, true, true);
            }
        }

        private void LoadDepartments()
        {
            using MySqlConnection conn = new(connectionString);
            try
            {
                conn.Open();
                string query = "SELECT department_name FROM departments";
                MySqlCommand cmd = new(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                cmbDepartment.Items.Clear();
                while (reader.Read())
                {
                    string? departmentName = reader["department_name"] as string;
                    if (!string.IsNullOrEmpty(departmentName))
                    {
                        cmbDepartment.Items.Add(departmentName);
                    }
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading departments: " + ex.Message);
            }
        }

        private void LoadCourses()
        {
            using MySqlConnection conn = new(connectionString);
            try
            {
                conn.Open();
                string query = "SELECT course_name FROM courses";
                MySqlCommand cmd = new(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                cmbCourse.Items.Clear();
                while (reader.Read())
                {
                    string? courseName = reader["course_name"] as string;
                    if (!string.IsNullOrEmpty(courseName))
                    {
                        cmbCourse.Items.Add(courseName);
                    }
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading courses: " + ex.Message);
            }
        }

        private void LoadStudents()
        {
            using MySqlConnection conn = new(connectionString);
            try
            {
                conn.Open();
                string query = "SELECT student_number, last_name, first_name, middle_name, " +
                               "gender, birthday, birth_place, course, department FROM students";
                MySqlCommand cmd = new(query, conn);
                MySqlDataAdapter adapter = new(cmd);
                DataTable dt = new();
                adapter.Fill(dt);

                dgvStudents.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message);
            }
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                if (isEditMode)
                {
                    UpdateStudentInDatabase();
                }
                else
                {
                    SaveStudentToDatabase();
                }
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtStudentNumber.Text))
            {
                MessageBox.Show("Please enter Student Number");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please enter Last Name");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Please enter First Name");
                return false;
            }

            return true;
        }

        private void SaveStudentToDatabase()
        {
            using MySqlConnection conn = new(connectionString);
            try
            {
                conn.Open();
                string query = @"INSERT INTO students 
                                (student_number, last_name, first_name, middle_name, gender, birthday, birth_place, course, department) 
                                VALUES 
                                (@student_number, @last_name, @first_name, @middle_name, @gender, @birthday, @birth_place, @course, @department)";

                MySqlCommand cmd = new(query, conn);

                cmd.Parameters.AddWithValue("@student_number", txtStudentNumber.Text);
                cmd.Parameters.AddWithValue("@last_name", txtLastName.Text);
                cmd.Parameters.AddWithValue("@first_name", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@middle_name", txtMiddleName.Text);
                cmd.Parameters.AddWithValue("@gender", cmbGender.SelectedItem?.ToString() ?? "");
                cmd.Parameters.AddWithValue("@birthday", dtpBirthday.Value);
                cmd.Parameters.AddWithValue("@birth_place", txtBirthPlace.Text);
                cmd.Parameters.AddWithValue("@course", cmbCourse.SelectedItem?.ToString() ?? "");
                cmd.Parameters.AddWithValue("@department", cmbDepartment.SelectedItem?.ToString() ?? "");

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Student information saved successfully!");
                    ClearForm();
                    LoadStudents();
                }
                else
                {
                    MessageBox.Show("Failed to save student information.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving to database: " + ex.Message);
            }
        }

        private void UpdateStudentInDatabase()
        {
            using MySqlConnection conn = new(connectionString);
            try
            {
                conn.Open();
                string query = @"UPDATE students SET 
                                last_name = @last_name, 
                                first_name = @first_name, 
                                middle_name = @middle_name, 
                                gender = @gender, 
                                birthday = @birthday, 
                                birth_place = @birth_place, 
                                course = @course, 
                                department = @department 
                                WHERE student_number = @student_number";

                MySqlCommand cmd = new(query, conn);

                cmd.Parameters.AddWithValue("@student_number", selectedStudentNumber);
                cmd.Parameters.AddWithValue("@last_name", txtLastName.Text);
                cmd.Parameters.AddWithValue("@first_name", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@middle_name", txtMiddleName.Text);
                cmd.Parameters.AddWithValue("@gender", cmbGender.SelectedItem?.ToString() ?? "");
                cmd.Parameters.AddWithValue("@birthday", dtpBirthday.Value);
                cmd.Parameters.AddWithValue("@birth_place", txtBirthPlace.Text);
                cmd.Parameters.AddWithValue("@course", cmbCourse.SelectedItem?.ToString() ?? "");
                cmd.Parameters.AddWithValue("@department", cmbDepartment.SelectedItem?.ToString() ?? "");

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Student information updated successfully!");
                    ClearForm();
                    LoadStudents();
                    isEditMode = false;
                    btnSubmit.Text = "Submit";
                }
                else
                {
                    MessageBox.Show("Failed to update student information.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating database: " + ex.Message);
            }
        }

        private void ClearForm()
        {
            txtStudentNumber.Clear();
            txtLastName.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            cmbGender.SelectedIndex = -1;
            dtpBirthday.Value = DateTime.Now;
            txtBirthPlace.Clear();
            cmbCourse.SelectedIndex = -1;
            cmbDepartment.SelectedIndex = -1;
            selectedStudentNumber = string.Empty;

            txtStudentNumber.Focus();
        }

        private void DgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
                selectedStudentNumber = row.Cells["student_number"].Value?.ToString() ?? "";

                txtStudentNumber.Text = selectedStudentNumber;
                txtLastName.Text = row.Cells["last_name"].Value?.ToString() ?? "";
                txtFirstName.Text = row.Cells["first_name"].Value?.ToString() ?? "";
                txtMiddleName.Text = row.Cells["middle_name"].Value?.ToString() ?? "";

                string? gender = row.Cells["gender"].Value?.ToString();
                if (!string.IsNullOrEmpty(gender))
                {
                    cmbGender.SelectedItem = gender;
                }

                if (DateTime.TryParse(row.Cells["birthday"].Value?.ToString(), out DateTime birthday))
                {
                    dtpBirthday.Value = birthday;
                }

                txtBirthPlace.Text = row.Cells["birth_place"].Value?.ToString() ?? "";

                string? course = row.Cells["course"].Value?.ToString();
                if (!string.IsNullOrEmpty(course))
                {
                    cmbCourse.SelectedItem = course;
                }

                string? department = row.Cells["department"].Value?.ToString();
                if (!string.IsNullOrEmpty(department))
                {
                    cmbDepartment.SelectedItem = department;
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(selectedStudentNumber))
            {
                isEditMode = true;
                btnSubmit.Text = "Update";
            }
            else
            {
                MessageBox.Show("Please select a student to edit.");
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(selectedStudentNumber))
            {
                var result = MessageBox.Show("Are you sure you want to delete this student record?",
                                            "Confirm Delete",
                                            MessageBoxButtons.YesNo,
                                            MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    DeleteStudentFromDatabase();
                }
            }
            else
            {
                MessageBox.Show("Please select a student to delete.");
            }
        }

        private void DeleteStudentFromDatabase()
        {
            using MySqlConnection conn = new(connectionString);
            try
            {
                conn.Open();
                string query = "DELETE FROM students WHERE student_number = @student_number";
                MySqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@student_number", selectedStudentNumber);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Student record deleted successfully!");
                    ClearForm();
                    LoadStudents();
                }
                else
                {
                    MessageBox.Show("Failed to delete student record.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting from database: " + ex.Message);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadStudents();
                return;
            }

            using MySqlConnection conn = new(connectionString);
            try
            {
                conn.Open();
                string query = "SELECT student_number, last_name, first_name, middle_name, " +
                               "gender, birthday, birth_place, course, department FROM students " +
                               "WHERE student_number LIKE @search OR " +
                               "last_name LIKE @search OR " +
                               "first_name LIKE @search OR " +
                               "course LIKE @search OR " +
                               "department LIKE @search";

                MySqlCommand cmd = new(query, conn);
                cmd.Parameters.AddWithValue("@search", "%" + searchTerm + "%");

                MySqlDataAdapter adapter = new(cmd);
                DataTable dt = new();
                adapter.Fill(dt);

                dgvStudents.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching students: " + ex.Message);
            }
        }

        private void lblLastName_Click(object sender, EventArgs e)
        {

        }
    }
}