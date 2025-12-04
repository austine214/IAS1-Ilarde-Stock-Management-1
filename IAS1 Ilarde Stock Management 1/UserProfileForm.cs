using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IAS1_Ilarde_Stock_Management_1
{
    public partial class UserProfileForm : Form
    {
        private int id;
        private Mode mode;
        private Action RefreshUserProfiles;

        public enum Mode
        {
            New,
            Update,
            Delete
        }

        public UserProfileForm(Mode mode, int id, Action refreshUserProfiles)
        {
            InitializeComponent();
            this.id = id;
            this.RefreshUserProfiles = refreshUserProfiles;
            FillComboBoxes();
            SetMode(mode);
        }

        private void SetMode(Mode mode)
        {
            this.mode = mode;
            switch (mode)
            {
                case Mode.New:
                    SetTextBoxEnabled(true);
                    lblTitle.Text = "New User";
                    btnExecute.Text = "New";

                    cmbRole.Text = "User";
                    cmbStatus.Text = "Pending";
                    break;
                case Mode.Update:
                    SetTextBoxEnabled(true);
                    FillTextBox();
                    lblTitle.Text = "Update User";
                    btnExecute.Text = "Update";
                    break;
                case Mode.Delete:
                    SetTextBoxEnabled(false);
                    FillTextBox();
                    lblTitle.Text = "Delete User";
                    btnExecute.Text = "Delete";
                    break;
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExecute_Click(object sender, EventArgs e)
        {
            switch (mode)
            {
                case Mode.New:
                    NewUser();
                    break;
                case Mode.Update:
                    UpdateUser();
                    break;
                case Mode.Delete:
                    DeleteUser();
                    break;
            }
        }

        private void SetTextBoxEnabled(bool enabled)
        {
            txtID.Enabled = enabled;
            txtUsername.Enabled = enabled;
            txtPassword.Enabled = enabled;
            cmbRole.Enabled = enabled;
            cmbStatus.Enabled = enabled;
        }

        // ======================
        // Mabusog ka sana

        // Pupunan ang mga "kahong teksto" ng laman

        private void FillTextBox()
        {
            string query = "SELECT * FROM authorize_tbl WHERE id=@id";
            try
            {
                using (MySqlConnection connection = new MySqlConnection(WindowForm.connectionString))
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@id", id);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            reader.Read();

                            txtID.Text = id.ToString();
                            txtUsername.Text = reader.GetString("username");
                            cmbStatus.Text = reader.GetString("status");
                            cmbRole.Text = reader.GetString("role");
                        }
                        else
                        {
                            throw new Exception("No user found!");
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ======================
        // Isinilang ka na bugok ulo
        // Biro lang! Create user

        private void NewUser()
        {
            if (txtUsername.Text.Trim() == "")
            {
                MessageBox.Show("Username must not be empty.", "Empty Field", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Password must not be empty.", "Empty Field", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (UserMonitor.IsPasswordWeak(txtPassword.Text))
            {
                return;
            }

            string query = "INSERT INTO authorize_tbl(username, password, status, role) VALUES (@username, @password, @status, @role)";

            if (txtID.Text != "")
            {
                query = "INSERT INTO authorize_tbl(id, username, password, status, role) VALUES (@id, @username, @password, @status, @role)";
            }

            try
            {
                using (MySqlConnection connection = new MySqlConnection(WindowForm.connectionString))
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand(query, connection);

                    if (txtID.Text != "")
                    {
                        cmd.Parameters.AddWithValue("@id", txtID.Text.Trim());
                    }
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", UserMonitor.GetSHA256Hash(txtPassword.Text));
                    cmd.Parameters.AddWithValue("@status", cmbStatus.Text);
                    cmd.Parameters.AddWithValue("@role", cmbRole.Text);
                    cmd.ExecuteNonQuery();

                    AuditTrail.Log
                    (
                        "User created",
                        "username=\"" + txtUsername.Text.Trim() + "\", " +
                        "status=\"" + cmbStatus.Text + "\", " +
                        "role=\"" + cmbRole.Text + "\", "
                    );
                    MessageBox.Show("New user created successfully!", "User Creation Succesful");
                    RefreshUserProfiles();
                    this.Close();
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    AuditTrail.Log("Failed adding duplicate username");
                    MessageBox.Show("Username already exists.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    AuditTrail.Log
                    (
                        "Error adding new user", "unentered values: " +
                        "username=\"" + txtUsername.Text.Trim() + "\", " +
                        "status=\"" + cmbStatus.Text + "\", " +
                        "role=\"" + cmbRole.Text + "\", "
                    );
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                AuditTrail.Log
                (
                    "Error adding new user", "unentered values: " +
                    "username=\"" + txtUsername.Text.Trim() + "\", " +
                    "status=\"" + cmbStatus.Text + "\", " +
                    "role=\"" + cmbRole.Text + "\", "
                );
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ======================
        // Magparetoke ka na daw ng kaluluwa
        // Puno daw kasi ng korakot

        // Hindi, Update user

        private void UpdateUser()
        {
            string query;

            if (txtPassword.Text.Trim() != "")
            {
                if (UserMonitor.IsPasswordWeak(txtPassword.Text))
                {
                    return;
                }
                query = "UPDATE authorize_tbl SET id=@id, username=@username, password=@password, status=@status, role=@role WHERE id=" + id;
            }
            else
            {
                query = "UPDATE authorize_tbl SET id=@id, username=@username, status=@status, role=@role WHERE id=" + id;
            }
            try
            {

                using (MySqlConnection connection = new MySqlConnection(WindowForm.connectionString))
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand(query, connection);

                    if (txtPassword.Text.Trim() != "")
                    {
                        cmd.Parameters.AddWithValue("@password", UserMonitor.GetSHA256Hash(txtPassword.Text));
                    }

                    cmd.Parameters.AddWithValue("@id", txtID.Text.Trim());
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@status", cmbStatus.Text);
                    cmd.Parameters.AddWithValue("@role", cmbRole.Text);
                    cmd.ExecuteNonQuery();

                    AuditTrail.Log
                    (
                        "Updated user successfully",
                        "username=\"" + txtUsername.Text.Trim() + "\", " +
                        "status=\"" + cmbStatus.Text + "\", " +
                        "role=\"" + cmbRole.Text + "\", "
                    );
                    MessageBox.Show("User updated successfully!", "User Update Succesful");
                    RefreshUserProfiles();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                AuditTrail.Log
                (
                    "Error updating user", "unentered values: " +
                    "username=\"" + txtUsername.Text.Trim() + "\", " +
                    "status=\"" + cmbStatus.Text + "\", " +
                    "role=\"" + cmbRole.Text + "\", "
                );
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ======================
        // Maligo ka na daw
        // Makakabawas ka ng 1000 kilo

        // Gawin natin, Delete user

        private void DeleteUser()
        {
            string query = "DELETE FROM authorize_tbl WHERE id=@id";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(WindowForm.connectionString))
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand(query, connection);

                    cmd.Parameters.AddWithValue("@id", txtID.Text.Trim());
                    cmd.ExecuteNonQuery();

                    AuditTrail.Log
                    (
                        "User deleted successfully", 
                        "username=\"" + txtUsername.Text.Trim() + "\", " +
                        "status=\"" + cmbStatus.Text + "\", " +
                        "role=\"" + cmbRole.Text + "\", "
                    );
                    MessageBox.Show("User deleted successfully!", "User Deletion Succesful");
                    RefreshUserProfiles();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                AuditTrail.Log
                (
                    "Error deleting new user",
                    "username=\"" + txtUsername.Text.Trim() + "\", " +
                    "status=\"" + cmbStatus.Text + "\", " +
                    "role=\"" + cmbRole.Text + "\", "
                );
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ======================

        private void FillComboBoxes()
        {
            cmbRole.Items.Add("User");
            cmbRole.Items.Add("Admin");

            cmbStatus.Items.Add("Pending");
            cmbStatus.Items.Add("Approved");
            cmbStatus.Items.Add("Denied");
        }
    }
}
