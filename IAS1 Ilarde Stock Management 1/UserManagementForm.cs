using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IAS1_Ilarde_Stock_Management_1
{
    public partial class UserManagementForm : Form
    {

        private UserProfileForm userProfileForm;

        private const string selectQuery = "SELECT id, username, role, status, password FROM authorize_tbl";
        private List<string> whereKeys;
        private List<string> whereValues;

        public UserManagementForm()
        {
            InitializeComponent();
            RefreshUserProfiles();
            this.rbNew.Checked = true;
            FillComboBoxes();
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            RefreshUserProfiles();
        }

        private int GetSelectedUserID()
        {
            int id = dgvUserProfile.CurrentRow.Index;
            id = int.Parse(dgvUserProfile.Rows[id].Cells[0].Value.ToString());
            return id;
        }

        private void btnSelectUser_Click(object sender, EventArgs e)
        {
            if (userProfileForm != null)
            {
                userProfileForm.Close();
            }
            userProfileForm = new UserProfileForm(GetMode(), GetSelectedUserID(), () => RefreshUserProfiles());
            userProfileForm.Show();
        }

        private void FillComboBoxes()
        {
            cmbRole.Items.Add("Any");
            cmbRole.Text = "Any";

            cmbStatus.Items.Add("Any");
            cmbStatus.Text = "Any";

            cmbRole.Items.Add("User");
            cmbRole.Items.Add("Admin");

            cmbStatus.Items.Add("Pending");
            cmbStatus.Items.Add("Approved");
            cmbStatus.Items.Add("Denied");
        }

        private UserProfileForm.Mode GetMode()
        {
            if (rbNew.Checked == true)
                return UserProfileForm.Mode.New;
            else if (rbUpdate.Checked == true)
                return UserProfileForm.Mode.Update;
            else if (rbDelete.Checked == true)
                return UserProfileForm.Mode.Delete;

            throw new Exception("Invalid selection mode.");
        }

        // ======================
        // Pinapangarap kong maging golddigger
        // Para makahanap ng kayamanang sugar baddy

        // Search
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string query = GetSearchQuery();
            if (whereKeys.Count == 0)
            {
                RefreshUserProfiles();
                return;
            }

            using (MySqlConnection connection = new MySqlConnection(WindowForm.connectionString))
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);
                for (int i = 0; i < whereKeys.Count; i++)
                {
                    cmd.Parameters.AddWithValue("@" + whereKeys[i], whereValues[i]);
                }
                RefreshUserProfileDGV(cmd);
            }

        }
        private string GetSearchQuery()
        {
            whereKeys = new List<string>();
            whereValues = new List<string>();

            if (txtID.Text != "")
            {
                whereKeys.Add("id");
                whereValues.Add(txtID.Text);
            }

            if (txtUsername.Text != "")
            {
                whereKeys.Add("username");
                whereValues.Add(txtUsername.Text);
            }

            if (txtPassword.Text != "")
            {
                whereKeys.Add("password");
                whereValues.Add(txtPassword.Text);
            }

            if (cmbStatus.Text != "Any")
            {
                whereKeys.Add("status");
                whereValues.Add(cmbStatus.Text);
            }

            if (cmbRole.Text != "Any")
            {
                whereKeys.Add("role");
                whereValues.Add(cmbRole.Text);
            }

            string query = selectQuery;

            if (whereKeys.Count > 0)
            {
                query += " WHERE " + whereKeys[0] + "=@" + whereKeys[0];
            }

            if (whereValues.Count == 1)
            {
                return query;
            }
            else if (whereValues.Count > 1)
            {
                for (int i = 1; i < whereKeys.Count; i++)
                {
                    query += " AND " + whereKeys[i] + "=@" + whereKeys[i];
                }
            }
            return query;
        }

        private void RefreshUserProfiles()
        {
            using (MySqlConnection connection = new MySqlConnection(WindowForm.connectionString))
            {
                MySqlCommand cmd = new MySqlCommand(selectQuery, connection);
                RefreshUserProfileDGV(cmd);
            }
        }

        private void RefreshUserProfileDGV(MySqlCommand cmd)
        {
            using (MySqlConnection connection = new MySqlConnection(WindowForm.connectionString))
            {
                connection.Open();
                try
                {
                    MySqlDataAdapter dataAdapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    dataAdapter.Fill(dt);

                    dgvUserProfile.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
