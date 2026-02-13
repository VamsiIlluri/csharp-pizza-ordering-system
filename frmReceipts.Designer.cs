namespace Programming_Assignment_Part_2
{
    partial class frmReceipts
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
            this.btnReceiptExit = new System.Windows.Forms.Button();
            this.btnReceiptClear = new System.Windows.Forms.Button();
            this.lvwReceipt = new System.Windows.Forms.ListView();
            this.clmDetails = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.clmPricing = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.frmReceiptsMenuStrip = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.processToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clearToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblmyname3 = new System.Windows.Forms.Label();
            this.frmReceiptsMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnReceiptExit
            // 
            this.btnReceiptExit.Location = new System.Drawing.Point(816, 666);
            this.btnReceiptExit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnReceiptExit.Name = "btnReceiptExit";
            this.btnReceiptExit.Size = new System.Drawing.Size(141, 67);
            this.btnReceiptExit.TabIndex = 5;
            this.btnReceiptExit.Text = "Exit";
            this.btnReceiptExit.UseVisualStyleBackColor = true;
            this.btnReceiptExit.Click += new System.EventHandler(this.btnReceiptExit_Click);
            // 
            // btnReceiptClear
            // 
            this.btnReceiptClear.Location = new System.Drawing.Point(398, 666);
            this.btnReceiptClear.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnReceiptClear.Name = "btnReceiptClear";
            this.btnReceiptClear.Size = new System.Drawing.Size(160, 67);
            this.btnReceiptClear.TabIndex = 4;
            this.btnReceiptClear.Text = "Clear";
            this.btnReceiptClear.UseVisualStyleBackColor = true;
            this.btnReceiptClear.Click += new System.EventHandler(this.btnReceiptClear_Click);
            // 
            // lvwReceipt
            // 
            this.lvwReceipt.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.clmDetails,
            this.clmPricing});
            this.lvwReceipt.FullRowSelect = true;
            this.lvwReceipt.HideSelection = false;
            this.lvwReceipt.Location = new System.Drawing.Point(196, 76);
            this.lvwReceipt.MultiSelect = false;
            this.lvwReceipt.Name = "lvwReceipt";
            this.lvwReceipt.Size = new System.Drawing.Size(1080, 559);
            this.lvwReceipt.TabIndex = 3;
            this.lvwReceipt.UseCompatibleStateImageBehavior = false;
            this.lvwReceipt.View = System.Windows.Forms.View.Details;
            // 
            // clmDetails
            // 
            this.clmDetails.Text = "Details";
            this.clmDetails.Width = 300;
            // 
            // clmPricing
            // 
            this.clmPricing.Text = "Price";
            this.clmPricing.Width = 400;
            // 
            // frmReceiptsMenuStrip
            // 
            this.frmReceiptsMenuStrip.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.frmReceiptsMenuStrip.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.frmReceiptsMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.processToolStripMenuItem});
            this.frmReceiptsMenuStrip.Location = new System.Drawing.Point(0, 0);
            this.frmReceiptsMenuStrip.Name = "frmReceiptsMenuStrip";
            this.frmReceiptsMenuStrip.Size = new System.Drawing.Size(1497, 40);
            this.frmReceiptsMenuStrip.TabIndex = 6;
            this.frmReceiptsMenuStrip.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(71, 36);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // processToolStripMenuItem
            // 
            this.processToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.clearToolStripMenuItem});
            this.processToolStripMenuItem.Name = "processToolStripMenuItem";
            this.processToolStripMenuItem.Size = new System.Drawing.Size(113, 36);
            this.processToolStripMenuItem.Text = "Process";
            // 
            // clearToolStripMenuItem
            // 
            this.clearToolStripMenuItem.Name = "clearToolStripMenuItem";
            this.clearToolStripMenuItem.Size = new System.Drawing.Size(359, 44);
            this.clearToolStripMenuItem.Text = "Clear";
            this.clearToolStripMenuItem.Click += new System.EventHandler(this.clearToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(359, 44);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // lblmyname3
            // 
            this.lblmyname3.AutoSize = true;
            this.lblmyname3.Location = new System.Drawing.Point(1178, 740);
            this.lblmyname3.Name = "lblmyname3";
            this.lblmyname3.Size = new System.Drawing.Size(195, 25);
            this.lblmyname3.TabIndex = 7;
            this.lblmyname3.Text = "Vamsi Krishna Illuri";
            // 
            // frmReceipts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1497, 789);
            this.Controls.Add(this.lblmyname3);
            this.Controls.Add(this.btnReceiptExit);
            this.Controls.Add(this.btnReceiptClear);
            this.Controls.Add(this.lvwReceipt);
            this.Controls.Add(this.frmReceiptsMenuStrip);
            this.MainMenuStrip = this.frmReceiptsMenuStrip;
            this.Name = "frmReceipts";
            this.Text = "frmReceipts";
            this.frmReceiptsMenuStrip.ResumeLayout(false);
            this.frmReceiptsMenuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnReceiptExit;
        private System.Windows.Forms.Button btnReceiptClear;
        public System.Windows.Forms.ListView lvwReceipt;
        private System.Windows.Forms.ColumnHeader clmDetails;
        private System.Windows.Forms.ColumnHeader clmPricing;
        private System.Windows.Forms.MenuStrip frmReceiptsMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem processToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clearToolStripMenuItem;
        private System.Windows.Forms.Label lblmyname3;
    }
}