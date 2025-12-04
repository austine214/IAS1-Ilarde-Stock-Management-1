using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

using static IAS1_Ilarde_Stock_Management_1.WindowForm;

namespace IAS1_Ilarde_Stock_Management_1
{
    public partial class DataEntryForm : Form
    {
        int selectedID = 0; // store selected id for update/delete

        public DataEntryForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM stock_inventory", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvStock.DataSource = dt;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "INSERT INTO stock_inventory (brand, product_name, quantity) VALUES (@brand, @product, @qty)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@brand", txtBrand.Text);
                    cmd.Parameters.AddWithValue("@product", txtProductName.Text);
                    cmd.Parameters.AddWithValue("@qty", txtQuantity.Text);

                    cmd.ExecuteNonQuery();

                    AuditTrail.Log
                    (
                        "Added stock item.",
                        "brand=\"" + txtBrand.Text + "\", " +
                        "product=\"" + txtProductName.Text + "\", " +
                        "qty=\"" + txtQuantity.Text + "\", "
                    );
                    MessageBox.Show("Item Added!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                AuditTrail.Log
                (
                    "Error adding stock.",
                    "brand=\"" + txtBrand.Text + "\", " +
                    "product=\"" + txtProductName.Text + "\", " +
                    "qty=\"" + txtQuantity.Text + "\", "
                );
                MessageBox.Show("Item Added!");
                MessageBox.Show(ex.Message, "Stock Entry Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedID == 0)
            {
                MessageBox.Show("Select a row first!");
                return;
            }

            string previousBrand = "";
            string previousProductName = "";
            int previousQuantity = 0;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT * FROM stock_inventory";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        reader.Read();
                        previousBrand = reader.GetString("brand");
                        previousProductName = reader.GetString("product_name");
                        previousQuantity = reader.GetInt32("quantity");
                    }
                    reader.Close();
                }

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "UPDATE stock_inventory SET brand=@brand, product_name=@product, quantity=@qty WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@id", selectedID);
                    cmd.Parameters.AddWithValue("@brand", txtBrand.Text);
                    cmd.Parameters.AddWithValue("@product", txtProductName.Text);
                    cmd.Parameters.AddWithValue("@qty", txtQuantity.Text);
                    cmd.ExecuteNonQuery();

                    AuditTrail.Log
                    (
                        "Updating stock item.", "Updated values [" +
                        "brand=\"" + txtBrand.Text + "\", " +
                        "product=\"" + txtProductName.Text + "\", " +
                        "qty=\"" + txtQuantity.Text + "\"], " +

                        "Previous values [" +
                        "brand=\"" + previousBrand + "\", " +
                        "product=\"" + previousProductName + "\", " +
                        "qty=\"" + previousQuantity + "\"]"
                    );
                    MessageBox.Show("Item Updated!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                AuditTrail.Log
                (
                    "Error updating stock.",
                    "brand=\"" + txtBrand.Text + "\", " +
                    "product=\"" + txtProductName.Text + "\", " +
                    "qty=\"" + txtQuantity.Text + "\", "
                );
                MessageBox.Show("Item Added!");
                MessageBox.Show(ex.Message, "Stock Entry Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= DELETE ==================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedID == 0)
            {
                MessageBox.Show("Select a row first!");
                return;
            }
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "DELETE FROM stock_inventory WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@id", selectedID);
                    cmd.ExecuteNonQuery();

                    AuditTrail.Log
                    (
                        "Deleted stock item.",
                        "brand=\"" + txtBrand.Text + "\", " +
                        "product=\"" + txtProductName.Text + "\", " +
                        "qty=\"" + txtQuantity.Text + "\", "
                    );
                    MessageBox.Show("Item Deleted!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                AuditTrail.Log
                (
                    "Error deleting stock.",
                    "brand=\"" + txtBrand.Text + "\", " +
                    "product=\"" + txtProductName.Text + "\", " +
                    "qty=\"" + txtQuantity.Text + "\", "
                );
                MessageBox.Show("Item Added!");
                MessageBox.Show(ex.Message, "Stock Entry Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvStock_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStock.Rows[e.RowIndex];

                selectedID = Convert.ToInt32(row.Cells["id"].Value);
                txtBrand.Text = row.Cells["brand"].Value.ToString();
                txtProductName.Text = row.Cells["product_name"].Value.ToString();
                txtQuantity.Text = row.Cells["quantity"].Value.ToString();
            }
        }
        private void txtBrand_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }

        private void txtProductName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        //private void txtProductName_KeyPress_1(object sender, KeyPressEventArgs e)
        //{

        //    if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
        //    {
        //        e.Handled = true;
        //    }
        //}

        //private void txtBrand_KeyPress_1(object sender, KeyPressEventArgs e)
        //{
        //    if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
        //    {
        //        e.Handled = true; // block invalid characters
        //    }
        //}

        //private void txtQuantity_KeyPress_1(object sender, KeyPressEventArgs e)
        //{
        //    if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
        //    {
        //        e.Handled = true;
        //    }
        //}

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}