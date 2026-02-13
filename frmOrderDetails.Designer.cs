namespace Programming_Assignment_Part_2
{
    partial class frmOrderDetails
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
            this.lblOutput = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cboCustomerName = new System.Windows.Forms.ComboBox();
            this.grpCrustType = new System.Windows.Forms.GroupBox();
            this.rdbThin = new System.Windows.Forms.RadioButton();
            this.rdbTraditional = new System.Windows.Forms.RadioButton();
            this.rdbDeepDish = new System.Windows.Forms.RadioButton();
            this.grpSize = new System.Windows.Forms.GroupBox();
            this.rdbSuper = new System.Windows.Forms.RadioButton();
            this.rdbLarge = new System.Windows.Forms.RadioButton();
            this.rdbMedium = new System.Windows.Forms.RadioButton();
            this.rdbSmall = new System.Windows.Forms.RadioButton();
            this.lblNumberOfPizza = new System.Windows.Forms.Label();
            this.hsbNumberOfPizza = new System.Windows.Forms.HScrollBar();
            this.lblPizzaOrdered = new System.Windows.Forms.Label();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.lblToppings = new System.Windows.Forms.Label();
            this.lstToppings = new System.Windows.Forms.ListBox();
            this.chkStudentDiscount = new System.Windows.Forms.CheckBox();
            this.lblDelivery = new System.Windows.Forms.Label();
            this.chkDelivery = new System.Windows.Forms.CheckBox();
            this.btnReceipt = new System.Windows.Forms.Button();
            this.btnOrderdetailsClear = new System.Windows.Forms.Button();
            this.frmOrderDetailsMenuStrip = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.processToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.receiptToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clearToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnOrderDetailsExit = new System.Windows.Forms.Button();
            this.lblmyname = new System.Windows.Forms.Label();
            this.lblMyName2 = new System.Windows.Forms.Label();
            this.grpCrustType.SuspendLayout();
            this.grpSize.SuspendLayout();
            this.frmOrderDetailsMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblOutput
            // 
            this.lblOutput.Location = new System.Drawing.Point(777, 323);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(273, 183);
            this.lblOutput.TabIndex = 16;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(785, 331);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(273, 183);
            this.label1.TabIndex = 17;
            // 
            // cboCustomerName
            // 
            this.cboCustomerName.FormattingEnabled = true;
            this.cboCustomerName.Location = new System.Drawing.Point(264, 70);
            this.cboCustomerName.Name = "cboCustomerName";
            this.cboCustomerName.Size = new System.Drawing.Size(746, 33);
            this.cboCustomerName.TabIndex = 24;
            // 
            // grpCrustType
            // 
            this.grpCrustType.Controls.Add(this.rdbThin);
            this.grpCrustType.Controls.Add(this.rdbTraditional);
            this.grpCrustType.Controls.Add(this.rdbDeepDish);
            this.grpCrustType.Location = new System.Drawing.Point(252, 348);
            this.grpCrustType.Name = "grpCrustType";
            this.grpCrustType.Size = new System.Drawing.Size(566, 84);
            this.grpCrustType.TabIndex = 23;
            this.grpCrustType.TabStop = false;
            this.grpCrustType.Text = "Crust Type";
            // 
            // rdbThin
            // 
            this.rdbThin.AutoSize = true;
            this.rdbThin.Location = new System.Drawing.Point(352, 31);
            this.rdbThin.Name = "rdbThin";
            this.rdbThin.Size = new System.Drawing.Size(85, 29);
            this.rdbThin.TabIndex = 2;
            this.rdbThin.Text = "Thin";
            this.rdbThin.UseVisualStyleBackColor = true;
            // 
            // rdbTraditional
            // 
            this.rdbTraditional.AutoSize = true;
            this.rdbTraditional.Checked = true;
            this.rdbTraditional.Location = new System.Drawing.Point(187, 31);
            this.rdbTraditional.Name = "rdbTraditional";
            this.rdbTraditional.Size = new System.Drawing.Size(144, 29);
            this.rdbTraditional.TabIndex = 1;
            this.rdbTraditional.TabStop = true;
            this.rdbTraditional.Text = "Traditional";
            this.rdbTraditional.UseVisualStyleBackColor = true;
            // 
            // rdbDeepDish
            // 
            this.rdbDeepDish.AutoSize = true;
            this.rdbDeepDish.Location = new System.Drawing.Point(27, 31);
            this.rdbDeepDish.Name = "rdbDeepDish";
            this.rdbDeepDish.Size = new System.Drawing.Size(143, 29);
            this.rdbDeepDish.TabIndex = 0;
            this.rdbDeepDish.Text = "Deep Dish";
            this.rdbDeepDish.UseVisualStyleBackColor = true;
            // 
            // grpSize
            // 
            this.grpSize.Controls.Add(this.rdbSuper);
            this.grpSize.Controls.Add(this.rdbLarge);
            this.grpSize.Controls.Add(this.rdbMedium);
            this.grpSize.Controls.Add(this.rdbSmall);
            this.grpSize.Location = new System.Drawing.Point(252, 234);
            this.grpSize.Name = "grpSize";
            this.grpSize.Size = new System.Drawing.Size(1058, 94);
            this.grpSize.TabIndex = 22;
            this.grpSize.TabStop = false;
            this.grpSize.Text = "Pizza Size";
            // 
            // rdbSuper
            // 
            this.rdbSuper.AutoSize = true;
            this.rdbSuper.Location = new System.Drawing.Point(752, 45);
            this.rdbSuper.Name = "rdbSuper";
            this.rdbSuper.Size = new System.Drawing.Size(227, 29);
            this.rdbSuper.TabIndex = 3;
            this.rdbSuper.Text = "Super($14.00each)";
            this.rdbSuper.UseVisualStyleBackColor = true;
            // 
            // rdbLarge
            // 
            this.rdbLarge.AutoSize = true;
            this.rdbLarge.Checked = true;
            this.rdbLarge.Location = new System.Drawing.Point(514, 45);
            this.rdbLarge.Name = "rdbLarge";
            this.rdbLarge.Size = new System.Drawing.Size(231, 29);
            this.rdbLarge.TabIndex = 2;
            this.rdbLarge.TabStop = true;
            this.rdbLarge.Text = "Large($12.00 each)";
            this.rdbLarge.UseVisualStyleBackColor = true;
            // 
            // rdbMedium
            // 
            this.rdbMedium.AutoSize = true;
            this.rdbMedium.Location = new System.Drawing.Point(256, 45);
            this.rdbMedium.Name = "rdbMedium";
            this.rdbMedium.Size = new System.Drawing.Size(252, 29);
            this.rdbMedium.TabIndex = 1;
            this.rdbMedium.Text = "Medium($10.00 each)";
            this.rdbMedium.UseVisualStyleBackColor = true;
            // 
            // rdbSmall
            // 
            this.rdbSmall.AutoSize = true;
            this.rdbSmall.Location = new System.Drawing.Point(38, 45);
            this.rdbSmall.Name = "rdbSmall";
            this.rdbSmall.Size = new System.Drawing.Size(213, 29);
            this.rdbSmall.TabIndex = 0;
            this.rdbSmall.Text = "Small($8.00Each)";
            this.rdbSmall.UseVisualStyleBackColor = true;
            // 
            // lblNumberOfPizza
            // 
            this.lblNumberOfPizza.BackColor = System.Drawing.Color.LightGray;
            this.lblNumberOfPizza.Location = new System.Drawing.Point(1050, 143);
            this.lblNumberOfPizza.Name = "lblNumberOfPizza";
            this.lblNumberOfPizza.Size = new System.Drawing.Size(198, 72);
            this.lblNumberOfPizza.TabIndex = 21;
            // 
            // hsbNumberOfPizza
            // 
            this.hsbNumberOfPizza.LargeChange = 1;
            this.hsbNumberOfPizza.Location = new System.Drawing.Point(252, 160);
            this.hsbNumberOfPizza.Maximum = 20;
            this.hsbNumberOfPizza.Minimum = 1;
            this.hsbNumberOfPizza.Name = "hsbNumberOfPizza";
            this.hsbNumberOfPizza.Size = new System.Drawing.Size(711, 43);
            this.hsbNumberOfPizza.TabIndex = 20;
            this.hsbNumberOfPizza.Value = 1;
            this.hsbNumberOfPizza.Scroll += new System.Windows.Forms.ScrollEventHandler(this.hsbNumberOfPizza_Scroll);
            // 
            // lblPizzaOrdered
            // 
            this.lblPizzaOrdered.BackColor = System.Drawing.Color.LightGray;
            this.lblPizzaOrdered.Location = new System.Drawing.Point(14, 160);
            this.lblPizzaOrdered.Name = "lblPizzaOrdered";
            this.lblPizzaOrdered.Size = new System.Drawing.Size(172, 30);
            this.lblPizzaOrdered.TabIndex = 19;
            this.lblPizzaOrdered.Text = "# Of Pizzas";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.BackColor = System.Drawing.Color.LightGray;
            this.lblCustomerName.Location = new System.Drawing.Point(20, 73);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(166, 34);
            this.lblCustomerName.TabIndex = 18;
            this.lblCustomerName.Text = "CustomerName:";
            // 
            // lblToppings
            // 
            this.lblToppings.BackColor = System.Drawing.Color.LightGray;
            this.lblToppings.Location = new System.Drawing.Point(20, 456);
            this.lblToppings.Name = "lblToppings";
            this.lblToppings.Size = new System.Drawing.Size(142, 50);
            this.lblToppings.TabIndex = 27;
            this.lblToppings.Text = "Toppings:";
            // 
            // lstToppings
            // 
            this.lstToppings.FormattingEnabled = true;
            this.lstToppings.ItemHeight = 25;
            this.lstToppings.Items.AddRange(new object[] {
            "Pepperoni ",
            "Bacon ",
            "Italian Sausage ",
            "Ham ",
            "Mushrooms ",
            "Onions ",
            "Pineapple ",
            "Tomatoes ",
            "Bell Peppers  ",
            "Banana Peppers ",
            "Extra Cheese "});
            this.lstToppings.Location = new System.Drawing.Point(252, 456);
            this.lstToppings.Name = "lstToppings";
            this.lstToppings.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.lstToppings.Size = new System.Drawing.Size(770, 254);
            this.lstToppings.TabIndex = 26;
            // 
            // chkStudentDiscount
            // 
            this.chkStudentDiscount.AutoSize = true;
            this.chkStudentDiscount.Location = new System.Drawing.Point(651, 748);
            this.chkStudentDiscount.Name = "chkStudentDiscount";
            this.chkStudentDiscount.Size = new System.Drawing.Size(118, 29);
            this.chkStudentDiscount.TabIndex = 30;
            this.chkStudentDiscount.Text = "Student";
            this.chkStudentDiscount.UseVisualStyleBackColor = true;
            // 
            // lblDelivery
            // 
            this.lblDelivery.AutoSize = true;
            this.lblDelivery.BackColor = System.Drawing.Color.LightGray;
            this.lblDelivery.Location = new System.Drawing.Point(20, 752);
            this.lblDelivery.Name = "lblDelivery";
            this.lblDelivery.Size = new System.Drawing.Size(196, 25);
            this.lblDelivery.TabIndex = 29;
            this.lblDelivery.Text = "Delivery Or Pickup:";
            // 
            // chkDelivery
            // 
            this.chkDelivery.AutoSize = true;
            this.chkDelivery.Location = new System.Drawing.Point(290, 748);
            this.chkDelivery.Name = "chkDelivery";
            this.chkDelivery.Size = new System.Drawing.Size(246, 29);
            this.chkDelivery.TabIndex = 28;
            this.chkDelivery.Text = "Delivery($5.00 Extra)";
            this.chkDelivery.UseVisualStyleBackColor = true;
            // 
            // btnReceipt
            // 
            this.btnReceipt.Location = new System.Drawing.Point(1126, 420);
            this.btnReceipt.Name = "btnReceipt";
            this.btnReceipt.Size = new System.Drawing.Size(235, 118);
            this.btnReceipt.TabIndex = 34;
            this.btnReceipt.Text = "Receipt";
            this.btnReceipt.UseVisualStyleBackColor = true;
            this.btnReceipt.Click += new System.EventHandler(this.btnReceipt_Click);
            // 
            // btnOrderdetailsClear
            // 
            this.btnOrderdetailsClear.Location = new System.Drawing.Point(1126, 555);
            this.btnOrderdetailsClear.Name = "btnOrderdetailsClear";
            this.btnOrderdetailsClear.Size = new System.Drawing.Size(157, 81);
            this.btnOrderdetailsClear.TabIndex = 35;
            this.btnOrderdetailsClear.Text = "Clear";
            this.btnOrderdetailsClear.UseVisualStyleBackColor = true;
            this.btnOrderdetailsClear.Click += new System.EventHandler(this.btnOrderdetailsClear_Click);
            // 
            // frmOrderDetailsMenuStrip
            // 
            this.frmOrderDetailsMenuStrip.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.frmOrderDetailsMenuStrip.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.frmOrderDetailsMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.processToolStripMenuItem});
            this.frmOrderDetailsMenuStrip.Location = new System.Drawing.Point(0, 0);
            this.frmOrderDetailsMenuStrip.Name = "frmOrderDetailsMenuStrip";
            this.frmOrderDetailsMenuStrip.Size = new System.Drawing.Size(1827, 40);
            this.frmOrderDetailsMenuStrip.TabIndex = 36;
            this.frmOrderDetailsMenuStrip.Text = "menuStrip1";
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
            this.receiptToolStripMenuItem,
            this.clearToolStripMenuItem});
            this.processToolStripMenuItem.Name = "processToolStripMenuItem";
            this.processToolStripMenuItem.Size = new System.Drawing.Size(113, 36);
            this.processToolStripMenuItem.Text = "Process";
            // 
            // receiptToolStripMenuItem
            // 
            this.receiptToolStripMenuItem.Name = "receiptToolStripMenuItem";
            this.receiptToolStripMenuItem.Size = new System.Drawing.Size(359, 44);
            this.receiptToolStripMenuItem.Text = "Receipt";
            this.receiptToolStripMenuItem.Click += new System.EventHandler(this.receiptToolStripMenuItem_Click);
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
            // btnOrderDetailsExit
            // 
            this.btnOrderDetailsExit.Location = new System.Drawing.Point(1126, 642);
            this.btnOrderDetailsExit.Name = "btnOrderDetailsExit";
            this.btnOrderDetailsExit.Size = new System.Drawing.Size(157, 68);
            this.btnOrderDetailsExit.TabIndex = 37;
            this.btnOrderDetailsExit.Text = "Exit";
            this.btnOrderDetailsExit.UseVisualStyleBackColor = true;
            this.btnOrderDetailsExit.Click += new System.EventHandler(this.btnOrderDetailsExit_Click);
            // 
            // lblmyname
            // 
            this.lblmyname.AutoSize = true;
            this.lblmyname.Location = new System.Drawing.Point(683, 1045);
            this.lblmyname.Name = "lblmyname";
            this.lblmyname.Size = new System.Drawing.Size(195, 25);
            this.lblmyname.TabIndex = 38;
            this.lblmyname.Text = "Vamsi Krishna Illuri";
            // 
            // lblMyName2
            // 
            this.lblMyName2.AutoSize = true;
            this.lblMyName2.Location = new System.Drawing.Point(623, 827);
            this.lblMyName2.Name = "lblMyName2";
            this.lblMyName2.Size = new System.Drawing.Size(195, 25);
            this.lblMyName2.TabIndex = 39;
            this.lblMyName2.Text = "Vamsi Krishna Illuri";
            // 
            // frmOrderDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1827, 1033);
            this.Controls.Add(this.lblMyName2);
            this.Controls.Add(this.lblmyname);
            this.Controls.Add(this.btnOrderDetailsExit);
            this.Controls.Add(this.btnOrderdetailsClear);
            this.Controls.Add(this.btnReceipt);
            this.Controls.Add(this.chkStudentDiscount);
            this.Controls.Add(this.lblDelivery);
            this.Controls.Add(this.chkDelivery);
            this.Controls.Add(this.lblToppings);
            this.Controls.Add(this.lstToppings);
            this.Controls.Add(this.cboCustomerName);
            this.Controls.Add(this.grpCrustType);
            this.Controls.Add(this.grpSize);
            this.Controls.Add(this.lblNumberOfPizza);
            this.Controls.Add(this.hsbNumberOfPizza);
            this.Controls.Add(this.lblPizzaOrdered);
            this.Controls.Add(this.lblCustomerName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblOutput);
            this.Controls.Add(this.frmOrderDetailsMenuStrip);
            this.MainMenuStrip = this.frmOrderDetailsMenuStrip;
            this.Name = "frmOrderDetails";
            this.Text = "Order Details";
            this.Load += new System.EventHandler(this.frmOrderDetails_Load);
            this.grpCrustType.ResumeLayout(false);
            this.grpCrustType.PerformLayout();
            this.grpSize.ResumeLayout(false);
            this.grpSize.PerformLayout();
            this.frmOrderDetailsMenuStrip.ResumeLayout(false);
            this.frmOrderDetailsMenuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.ComboBox cboCustomerName;
        private System.Windows.Forms.GroupBox grpCrustType;
        private System.Windows.Forms.RadioButton rdbThin;
        private System.Windows.Forms.RadioButton rdbTraditional;
        private System.Windows.Forms.RadioButton rdbDeepDish;
        private System.Windows.Forms.GroupBox grpSize;
        private System.Windows.Forms.RadioButton rdbSuper;
        private System.Windows.Forms.RadioButton rdbLarge;
        private System.Windows.Forms.RadioButton rdbMedium;
        private System.Windows.Forms.RadioButton rdbSmall;
        private System.Windows.Forms.Label lblNumberOfPizza;
        private System.Windows.Forms.HScrollBar hsbNumberOfPizza;
        private System.Windows.Forms.Label lblPizzaOrdered;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.Label lblToppings;
        private System.Windows.Forms.ListBox lstToppings;
        private System.Windows.Forms.CheckBox chkStudentDiscount;
        private System.Windows.Forms.Label lblDelivery;
        private System.Windows.Forms.CheckBox chkDelivery;
        private System.Windows.Forms.Button btnReceipt;
        private System.Windows.Forms.Button btnOrderdetailsClear;
        private System.Windows.Forms.MenuStrip frmOrderDetailsMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem processToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem receiptToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clearToolStripMenuItem;
        private System.Windows.Forms.Button btnOrderDetailsExit;
        private System.Windows.Forms.Label lblmyname;
        private System.Windows.Forms.Label lblMyName2;
    }
}

