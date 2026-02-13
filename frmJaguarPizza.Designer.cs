namespace Programming_Assignment_Part_2
{
    partial class frmJaguarPizza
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
            this.btnorderDetails = new System.Windows.Forms.Button();
            this.btnAddCustomer = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.frmJaguarPizzaMenu = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ExitStripMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.processToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ProcessOrderStripMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.AddCustomerStripMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.lblmyname = new System.Windows.Forms.Label();
            this.frmJaguarPizzaMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnorderDetails
            // 
            this.btnorderDetails.Location = new System.Drawing.Point(105, 127);
            this.btnorderDetails.Name = "btnorderDetails";
            this.btnorderDetails.Size = new System.Drawing.Size(376, 114);
            this.btnorderDetails.TabIndex = 0;
            this.btnorderDetails.Text = "Process Order";
            this.btnorderDetails.UseVisualStyleBackColor = true;
            this.btnorderDetails.Click += new System.EventHandler(this.btnorderDetails_Click);
            // 
            // btnAddCustomer
            // 
            this.btnAddCustomer.Location = new System.Drawing.Point(105, 326);
            this.btnAddCustomer.Name = "btnAddCustomer";
            this.btnAddCustomer.Size = new System.Drawing.Size(376, 112);
            this.btnAddCustomer.TabIndex = 1;
            this.btnAddCustomer.Text = "Add Customer";
            this.btnAddCustomer.UseVisualStyleBackColor = true;
            this.btnAddCustomer.Click += new System.EventHandler(this.btnAddCustomer_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(105, 518);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(376, 121);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // frmJaguarPizzaMenu
            // 
            this.frmJaguarPizzaMenu.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.frmJaguarPizzaMenu.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.frmJaguarPizzaMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.processToolStripMenuItem});
            this.frmJaguarPizzaMenu.Location = new System.Drawing.Point(0, 0);
            this.frmJaguarPizzaMenu.Name = "frmJaguarPizzaMenu";
            this.frmJaguarPizzaMenu.Size = new System.Drawing.Size(811, 40);
            this.frmJaguarPizzaMenu.TabIndex = 3;
            this.frmJaguarPizzaMenu.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ExitStripMenu});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(71, 36);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // ExitStripMenu
            // 
            this.ExitStripMenu.Name = "ExitStripMenu";
            this.ExitStripMenu.Size = new System.Drawing.Size(184, 44);
            this.ExitStripMenu.Text = "Exit";
            this.ExitStripMenu.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // processToolStripMenuItem
            // 
            this.processToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ProcessOrderStripMenu,
            this.AddCustomerStripMenu});
            this.processToolStripMenuItem.Name = "processToolStripMenuItem";
            this.processToolStripMenuItem.Size = new System.Drawing.Size(113, 36);
            this.processToolStripMenuItem.Text = "Process";
            // 
            // ProcessOrderStripMenu
            // 
            this.ProcessOrderStripMenu.Name = "ProcessOrderStripMenu";
            this.ProcessOrderStripMenu.Size = new System.Drawing.Size(300, 44);
            this.ProcessOrderStripMenu.Text = "ProcessOrder";
            this.ProcessOrderStripMenu.Click += new System.EventHandler(this.processOrderToolStripMenuItem_Click);
            // 
            // AddCustomerStripMenu
            // 
            this.AddCustomerStripMenu.Name = "AddCustomerStripMenu";
            this.AddCustomerStripMenu.Size = new System.Drawing.Size(300, 44);
            this.AddCustomerStripMenu.Text = "Add Customer";
            this.AddCustomerStripMenu.Click += new System.EventHandler(this.clearToolStripMenuItem_Click);
            // 
            // lblmyname
            // 
            this.lblmyname.AutoSize = true;
            this.lblmyname.Location = new System.Drawing.Point(583, 689);
            this.lblmyname.Name = "lblmyname";
            this.lblmyname.Size = new System.Drawing.Size(195, 25);
            this.lblmyname.TabIndex = 4;
            this.lblmyname.Text = "Vamsi Krishna Illuri";
            // 
            // frmJaguarPizza
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(811, 732);
            this.Controls.Add(this.lblmyname);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnAddCustomer);
            this.Controls.Add(this.btnorderDetails);
            this.Controls.Add(this.frmJaguarPizzaMenu);
            this.MainMenuStrip = this.frmJaguarPizzaMenu;
            this.Name = "frmJaguarPizza";
            this.Text = "frmJaguarPizza";
            this.frmJaguarPizzaMenu.ResumeLayout(false);
            this.frmJaguarPizzaMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnorderDetails;
        private System.Windows.Forms.Button btnAddCustomer;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.MenuStrip frmJaguarPizzaMenu;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ExitStripMenu;
        private System.Windows.Forms.ToolStripMenuItem processToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ProcessOrderStripMenu;
        private System.Windows.Forms.ToolStripMenuItem AddCustomerStripMenu;
        private System.Windows.Forms.Label lblmyname;
    }
}