using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Programming_Assignment_Part_2  /*********Programmed by:Vamsi Krishna Illuri ************/

{
    public partial class frmReceipts : Form
    {
        public frmReceipts()
        {
            InitializeComponent();
        }

        private void btnReceiptClear_Click(object sender, EventArgs e)
        {
            lvwReceipt.Items.Clear();
        }

        private void btnReceiptExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lvwReceipt.Items.Clear();  
        }
    }
}
