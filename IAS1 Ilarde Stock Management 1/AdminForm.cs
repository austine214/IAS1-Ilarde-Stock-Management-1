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
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }


        private void AdminForm_Load(object sender, EventArgs e)
        {
            UserManagementForm userMngmt = new UserManagementForm();
            WindowForm.Insert(userMngmt, Window);
        }

        private void stockManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataEntryForm dataEntry = new DataEntryForm();
            WindowForm.Insert(dataEntry, Window);
        }

        private void backupAndRestoreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BackupRestoreForm backupRestore = new BackupRestoreForm();
            WindowForm.Insert(backupRestore, Window);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            WindowForm.Logout();
        }

        private void auditTrailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AuditLogForm audit = new AuditLogForm();
            WindowForm.Insert(audit, Window);
        }

        private void userManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserManagementForm userMngt = new UserManagementForm();
            WindowForm.Insert(userMngt, Window);
        }
    }
}
