namespace Programming_Assignment_Part_2
{
    partial class frmNewCustomer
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
            this.txtStreet = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtPincode = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtPhoneNumber = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnNewExit = new System.Windows.Forms.Button();
            this.btnNewClear = new System.Windows.Forms.Button();
            this.btnSaveToFiles = new System.Windows.Forms.Button();
            this.ofdNewCustomer = new System.Windows.Forms.OpenFileDialog();
            this.frmNewCustomerMenuStrip = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.processToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToFilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clearToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblmyname4 = new System.Windows.Forms.Label();
            this.frmNewCustomerMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtStreet
            // 
            this.txtStreet.Location = new System.Drawing.Point(434, 202);
            this.txtStreet.Name = "txtStreet";
            this.txtStreet.Size = new System.Drawing.Size(234, 31);
            this.txtStreet.TabIndex = 14;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(434, 130);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(234, 31);
            this.txtName.TabIndex = 13;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(159, 202);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 25);
            this.label5.TabIndex = 12;
            this.label5.Text = "Street:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(159, 130);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(172, 25);
            this.label3.TabIndex = 11;
            this.label3.Text = "Customer Name:";
            // 
            // txtPincode
            // 
            this.txtPincode.Location = new System.Drawing.Point(434, 337);
            this.txtPincode.Name = "txtPincode";
            this.txtPincode.Size = new System.Drawing.Size(234, 31);
            this.txtPincode.TabIndex = 20;
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(434, 271);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(234, 31);
            this.txtAddress.TabIndex = 19;
            // 
            // txtPhoneNumber
            // 
            this.txtPhoneNumber.Location = new System.Drawing.Point(434, 394);
            this.txtPhoneNumber.Name = "txtPhoneNumber";
            this.txtPhoneNumber.Size = new System.Drawing.Size(234, 31);
            this.txtPhoneNumber.TabIndex = 18;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(159, 337);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(96, 25);
            this.label8.TabIndex = 17;
            this.label8.Text = "Pincode:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(159, 271);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(97, 25);
            this.label6.TabIndex = 16;
            this.label6.Text = "Address:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(159, 394);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(161, 25);
            this.label4.TabIndex = 15;
            this.label4.Text = "Phone Number:";
            // 
            // btnNewExit
            // 
            this.btnNewExit.Location = new System.Drawing.Point(752, 518);
            this.btnNewExit.Name = "btnNewExit";
            this.btnNewExit.Size = new System.Drawing.Size(182, 87);
            this.btnNewExit.TabIndex = 23;
            this.btnNewExit.Text = "Exit";
            this.btnNewExit.UseVisualStyleBackColor = true;
            this.btnNewExit.Click += new System.EventHandler(this.btnNewExit_Click);
            // 
            // btnNewClear
            // 
            this.btnNewClear.Location = new System.Drawing.Point(752, 394);
            this.btnNewClear.Name = "btnNewClear";
            this.btnNewClear.Size = new System.Drawing.Size(182, 91);
            this.btnNewClear.TabIndex = 22;
            this.btnNewClear.Text = "Clear";
            this.btnNewClear.UseVisualStyleBackColor = true;
            this.btnNewClear.Click += new System.EventHandler(this.btnNewClear_Click);
            // 
            // btnSaveToFiles
            // 
            this.btnSaveToFiles.Location = new System.Drawing.Point(129, 469);
            this.btnSaveToFiles.Name = "btnSaveToFiles";
            this.btnSaveToFiles.Size = new System.Drawing.Size(566, 109);
            this.btnSaveToFiles.TabIndex = 21;
            this.btnSaveToFiles.Text = "Save To Files";
            this.btnSaveToFiles.UseVisualStyleBackColor = true;
            this.btnSaveToFiles.Click += new System.EventHandler(this.btnSaveToFiles_Click_1);
            // 
            // ofdNewCustomer
            // 
            this.ofdNewCustomer.FileName = "New Customer ofd";
            // 
            // frmNewCustomerMenuStrip
            // 
            this.frmNewCustomerMenuStrip.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.frmNewCustomerMenuStrip.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.frmNewCustomerMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.processToolStripMenuItem});
            this.frmNewCustomerMenuStrip.Location = new System.Drawing.Point(0, 0);
            this.frmNewCustomerMenuStrip.Name = "frmNewCustomerMenuStrip";
            this.frmNewCustomerMenuStrip.Size = new System.Drawing.Size(1015, 40);
            this.frmNewCustomerMenuStrip.TabIndex = 24;
            this.frmNewCustomerMenuStrip.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(71, 36);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(184, 44);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // processToolStripMenuItem
            // 
            this.processToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.saveToFilesToolStripMenuItem,
            this.clearToolStripMenuItem});
            this.processToolStripMenuItem.Name = "processToolStripMenuItem";
            this.processToolStripMenuItem.Size = new System.Drawing.Size(113, 36);
            this.processToolStripMenuItem.Text = "Process";
            // 
            // saveToFilesToolStripMenuItem
            // 
            this.saveToFilesToolStripMenuItem.Name = "saveToFilesToolStripMenuItem";
            this.saveToFilesToolStripMenuItem.Size = new System.Drawing.Size(269, 44);
            this.saveToFilesToolStripMenuItem.Text = "SaveToFiles";
            // 
            // clearToolStripMenuItem
            // 
            this.clearToolStripMenuItem.Name = "clearToolStripMenuItem";
            this.clearToolStripMenuItem.Size = new System.Drawing.Size(269, 44);
            this.clearToolStripMenuItem.Text = "Clear";
            // 
            // lblmyname4
            // 
            this.lblmyname4.AutoSize = true;
            this.lblmyname4.Location = new System.Drawing.Point(808, 656);
            this.lblmyname4.Name = "lblmyname4";
            this.lblmyname4.Size = new System.Drawing.Size(195, 25);
            this.lblmyname4.TabIndex = 25;
            this.lblmyname4.Text = "Vamsi Krishna Illuri";
            // 
            // frmNewCustomer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1015, 690);
            this.Controls.Add(this.lblmyname4);
            this.Controls.Add(this.btnNewExit);
            this.Controls.Add(this.btnNewClear);
            this.Controls.Add(this.btnSaveToFiles);
            this.Controls.Add(this.txtPincode);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.txtPhoneNumber);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtStreet);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.frmNewCustomerMenuStrip);
            this.MainMenuStrip = this.frmNewCustomerMenuStrip;
            this.Name = "frmNewCustomer";
            this.Text = "frmNewCustomer";
            this.frmNewCustomerMenuStrip.ResumeLayout(false);
            this.frmNewCustomerMenuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.TextBox txtStreet;
        public System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.TextBox txtPincode;
        public System.Windows.Forms.TextBox txtAddress;
        public System.Windows.Forms.TextBox txtPhoneNumber;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        public System.Windows.Forms.Button btnNewExit;
        public System.Windows.Forms.Button btnNewClear;
        public System.Windows.Forms.Button btnSaveToFiles;
        private System.Windows.Forms.OpenFileDialog ofdNewCustomer;
        private System.Windows.Forms.MenuStrip frmNewCustomerMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem processToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToFilesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clearToolStripMenuItem;
        private System.Windows.Forms.Label lblmyname4;
    }
}