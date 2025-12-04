using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IAS1_Ilarde_Stock_Management_1
{
    public partial class LoginForm : Form
    {
        private static int loginAttempts = 0;

        public LoginForm()
        {
            InitializeComponent();
            EnableCapsLockIndicator();
            loginAttempts = 0;
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            WindowForm.Login(txtUsername.Text, txtPassword.Text);
        }

        internal static void FailLoginAttempt()
        {
            loginAttempts += 1;
            if (loginAttempts >= 3)
            {
                MessageBox.Show("Too many failed attempts.", "Unauthorized User.", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                //btnLogin.Enabled = false;
            }
            else
            {
                MessageBox.Show("Invalid username or password. Attempts left: " + (3 - loginAttempts), "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void EnableCapsLockIndicator()
        {
            LblCapslock.Text = "";
            if (Control.IsKeyLocked(Keys.CapsLock))
                LblCapslock.Text = "Caps Lock is ON.";

            this.KeyDown += (sender, e) =>
            {
                if (Control.IsKeyLocked(Keys.CapsLock))
                    LblCapslock.Text = "Caps Lock is ON.";
                else
                    LblCapslock.Text = "";
            };
            this.KeyPreview = true;
        }

        private void chckPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chckPassword.Checked)
                txtPassword.PasswordChar = '\0';
            else
                txtPassword.PasswordChar = '•';
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        //private void lblSignup_Click(object sender, EventArgs e)
        //{
        //    SignupForm signupForm = new SignupForm();
        //    signupForm.Show();

        //    this.Hide();
        //}
    }
}

