using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IAS1_Ilarde_Stock_Management_1
{
    internal class UserMonitor
    {

        private static string loggedInUsername;

        internal static void SetLoggedInUsername(string username)
        {
            loggedInUsername = username;
        }

        // ======================
        // Password daw dito sabi mo:

        internal static bool IsPasswordWeak(string password)
        {
            if (password.Length < 8)
            {
                MessageBox.Show("Password must have a minimum of 8 characters.", "Insecure Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }

            if (!Regex.IsMatch(password, "[a-z]"))
            {
                MessageBox.Show("Password must have at least 1 lowercase letter.", "Insecure Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }
            if (!Regex.IsMatch(password, "[A-Z]"))
            {
                MessageBox.Show("Password must have at least 1 uppercase letter.", "Insecure Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }
            if (!Regex.IsMatch(password, "[0-9]"))
            {
                MessageBox.Show("Password must have at least 1 number.", "Insecure Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }
            if (!Regex.IsMatch(password, "[^a-zA-Z0-9]"))
            {
                MessageBox.Show("Password must have at least 1 special character.", "Insecure Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }

            // Kongrats-chew lechon daw
            return false;
        }

        internal static string GetSHA256Hash(string input)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
