namespace IAS1_Ilarde_Stock_Management_1
{
    partial class WindowForm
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
            this.lblHimatay = new System.Windows.Forms.Label();
            this.Window = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // lblHimatay
            // 
            this.lblHimatay.AutoSize = true;
            this.lblHimatay.Location = new System.Drawing.Point(593, 804);
            this.lblHimatay.Name = "lblHimatay";
            this.lblHimatay.Size = new System.Drawing.Size(44, 16);
            this.lblHimatay.TabIndex = 0;
            this.lblHimatay.Text = "label1";
            // 
            // Window
            // 
            this.Window.Location = new System.Drawing.Point(12, 12);
            this.Window.Name = "Window";
            this.Window.Size = new System.Drawing.Size(1290, 780);
            this.Window.TabIndex = 1;
            // 
            // WindowForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1327, 870);
            this.Controls.Add(this.Window);
            this.Controls.Add(this.lblHimatay);
            this.Name = "WindowForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WindowForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHimatay;
        private System.Windows.Forms.Panel Window;
    }
}