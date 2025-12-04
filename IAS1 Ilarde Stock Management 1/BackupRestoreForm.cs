using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

using MySql.Data.MySqlClient;
using static System.Net.Mime.MediaTypeNames;
using System.Net.NetworkInformation;


namespace IAS1_Ilarde_Stock_Management_1
{
    public partial class BackupRestoreForm : Form
    {
        public BackupRestoreForm()
        {
            InitializeComponent();
        }
        private void rbBackup_CheckedChanged(object sender, EventArgs e)
        {
            btnDatabaseAction.Text = "Backup";
        }

        private void rbRestore_CheckedChanged(object sender, EventArgs e)
        {
            btnDatabaseAction.Text = "Restore";
        }

        private void btnDatabaseAction_Click(object sender, EventArgs e)
        {
            if (rbBackup.Checked == true)
                BackupRestore.BackupDatabase();
            else if (rbRestore.Checked == true)
                        BackupRestore.RestoreDatabase();
        }
    }
}