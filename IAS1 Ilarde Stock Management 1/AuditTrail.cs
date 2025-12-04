using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using static IAS1_Ilarde_Stock_Management_1.WindowForm;

namespace IAS1_Ilarde_Stock_Management_1
{
    internal static class AuditTrail
    {
        internal static void Log(string auditActivity)
        {
            Log(auditActivity, "");
        }

        internal static void Log(string auditActivity, string details)
        {
            Log(-1, "", "", auditActivity, details);
        }

        internal static void Log(int userid, string username, string role, string auditActivity, string details)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (MySqlCommand command = new MySqlCommand("INSERT INTO audit_tbl (userid, username, role, logDate, auditActivity, details) VALUES (@userid, @username, @role, NOW(), @auditActivity, @details);", connection))
                    {
                        command.Parameters.AddWithValue("@userid", userid);
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@role", role);
                        command.Parameters.AddWithValue("@auditActivity", auditActivity);
                        command.Parameters.AddWithValue("@details", details);
                        command.ExecuteNonQuery();
                    }
                }
                catch (MySqlException e)
                {
                    MessageBox.Show(e.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}