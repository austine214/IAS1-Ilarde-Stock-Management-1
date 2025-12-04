using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IAS1_Ilarde_Stock_Management_1
{
    public partial class WindowForm : Form
    {
        internal static string connectionString = "server=localhost; database=authorize_db; uid=root; pwd=root;";

        public WindowForm()
        {
            InitializeComponent();

            StartTimer();

            SetTimerLabel(lblHimatay);
            SetWindowPanel(Window);

            //AdminForm adminForm = new AdminForm();
            //Insert(adminForm, Window);
            LoadLoginForm();
        }

        private static void StartTimer()
        {
            inactivityTimer.Interval = 1000;
            inactivityTimer.Tick += InactivityTimer_Tick;
            inactivityTimer.Start();
        }

        private static readonly System.Windows.Forms.Timer inactivityTimer = new System.Windows.Forms.Timer();
        private const int InactivityThresholdMs = 15000; // 15 seconds

        private static Panel mainWindowPanel;
        private static Label logoutTimer;

        internal static void Logout()
        {
            LoadLoginForm();
            AuditTrail.Log("Logged out");
        }

        internal static void LoadLoginForm()
        {
            inactivityTimer.Stop();
            LoginForm loginForm = new LoginForm();
            Insert(loginForm, mainWindowPanel);
        }

        internal static void Login(string username, string password)
        {
            string query = "SELECT * FROM authorize_tbl WHERE username=@username AND password=@password;";
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open(); MySqlCommand cmd = new MySqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", UserMonitor.GetSHA256Hash(password));

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            reader.Read();
                            switch (reader.GetString("status"))
                            {
                                default:
                                    throw new Exception("Invalid status.");
                                case "Pending":
                                    UserMonitor.SetLoggedInUsername(reader.GetString("username"));
                                    MessageBox.Show("Your account is still pending approval.", "Account Pending.");
                                    break;
                                case "Denied":
                                    MessageBox.Show("Your account has been denied.", "Access Denied.");
                                    break;
                                case "Approved":
                                    UserMonitor.SetLoggedInUsername(reader.GetString("username"));

                                    AuditTrail.Log(reader.GetInt32("id"), username, reader.GetString("role"), "Logged in", "");
                                    MessageBox.Show("You have been logged in.", "Login Successful.");
                                    StartTimer();

                                    AdminForm admin = new AdminForm();
                                    switch (reader.GetString("role"))
                                    {
                                        case "User":
                                            admin = new AdminForm();
                                            Insert(admin, mainWindowPanel);
                                            break;
                                        case "Admin":
                                            admin = new AdminForm();
                                            Insert(admin, mainWindowPanel);
                                            break;
                                    }
                                    break;
                            }
                        }
                        else
                        {
                            LoginForm.FailLoginAttempt();
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                AuditTrail.Log("Login failed", "username=\"" + username + "\"");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void InactivityTimer_Tick(object sender, EventArgs e)
        {
            uint idleTime = GetIdleTime();

            if (idleTime < InactivityThresholdMs)
            {
                int remainingSeconds = (int)((InactivityThresholdMs - idleTime) / 1000);
                logoutTimer.Text = $"System Lock in: {remainingSeconds}s";
            }
            if (idleTime >= InactivityThresholdMs)
            {
                inactivityTimer.Stop();
                Logout(); ;
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        [DllImport("user32.dll")]
        private static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        private static uint GetTickCount()
        {
            return (uint)Environment.TickCount;
        }
        private static uint GetIdleTime()
        {
            LASTINPUTINFO lastInputInfo = new LASTINPUTINFO();
            lastInputInfo.cbSize = (uint)Marshal.SizeOf(lastInputInfo);

            // Get the time of the last user input
            if (GetLastInputInfo(ref lastInputInfo))
            {
                uint idleTime = GetTickCount() - lastInputInfo.dwTime;
                return idleTime;
            }
            return 0;
        }

        internal static void Insert(Form form, Panel panel)
        {
            form.Dock = DockStyle.Fill;
            form.FormBorderStyle = FormBorderStyle.None;
            form.TopLevel = false;
            panel.Controls.Clear();
            panel.Controls.Add(form);
            form.Show();
        }

        internal static void SetTimerLabel(Label label)
        {
            logoutTimer = label;
        }

        internal static void SetWindowPanel(Panel panel)
        {
            mainWindowPanel = panel;
        }
    }
}