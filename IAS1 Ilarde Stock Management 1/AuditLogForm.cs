using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using static IAS1_Ilarde_Stock_Management_1.WindowForm;

namespace IAS1_Ilarde_Stock_Management_1
{
    public partial class AuditLogForm : Form
    {
        public AuditLogForm()
        {
            InitializeComponent();
            LoadAuditLogs();
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadAuditLogs();
        }

        private void LoadAuditLogs()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM audit_tbl", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvAudits.DataSource = dt;
            }
        }
    }
}
