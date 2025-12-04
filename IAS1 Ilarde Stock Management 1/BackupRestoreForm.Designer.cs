namespace IAS1_Ilarde_Stock_Management_1
{
    partial class BackupRestoreForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.rbBackup = new System.Windows.Forms.RadioButton();
            this.rbRestore = new System.Windows.Forms.RadioButton();
            this.btnDatabaseAction = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // rbBackup
            // 
            this.rbBackup.AutoSize = true;
            this.rbBackup.Checked = true;
            this.rbBackup.Location = new System.Drawing.Point(119, 59);
            this.rbBackup.Name = "rbBackup";
            this.rbBackup.Size = new System.Drawing.Size(74, 20);
            this.rbBackup.TabIndex = 15;
            this.rbBackup.TabStop = true;
            this.rbBackup.Text = "Backup";
            this.rbBackup.UseVisualStyleBackColor = true;
            this.rbBackup.CheckedChanged += new System.EventHandler(this.rbBackup_CheckedChanged);
            // 
            // rbRestore
            // 
            this.rbRestore.AutoSize = true;
            this.rbRestore.Location = new System.Drawing.Point(119, 97);
            this.rbRestore.Name = "rbRestore";
            this.rbRestore.Size = new System.Drawing.Size(76, 20);
            this.rbRestore.TabIndex = 15;
            this.rbRestore.Text = "Restore";
            this.rbRestore.UseVisualStyleBackColor = true;
            this.rbRestore.CheckedChanged += new System.EventHandler(this.rbRestore_CheckedChanged);
            // 
            // btnDatabaseAction
            // 
            this.btnDatabaseAction.Location = new System.Drawing.Point(119, 147);
            this.btnDatabaseAction.Name = "btnDatabaseAction";
            this.btnDatabaseAction.Size = new System.Drawing.Size(106, 23);
            this.btnDatabaseAction.TabIndex = 14;
            this.btnDatabaseAction.Text = "Restore";
            this.btnDatabaseAction.UseVisualStyleBackColor = true;
            this.btnDatabaseAction.Click += new System.EventHandler(this.btnDatabaseAction_Click);
            // 
            // BackupRestoreForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(299, 221);
            this.Controls.Add(this.rbRestore);
            this.Controls.Add(this.rbBackup);
            this.Controls.Add(this.btnDatabaseAction);
            this.Name = "BackupRestoreForm";
            this.Text = "BackupRestoreForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.RadioButton rbBackup;
        private System.Windows.Forms.RadioButton rbRestore;
        private System.Windows.Forms.Button btnDatabaseAction;
    }
}