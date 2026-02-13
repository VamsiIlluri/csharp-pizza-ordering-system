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
    public partial class frmJaguarPizza : Form
    {
        public frmJaguarPizza()
        {
            InitializeComponent();
        }

        private void btnorderDetails_Click(object sender, EventArgs e)
        {   // Create an instance of frmorderDetails
            frmOrderDetails OrderDetails = new frmOrderDetails();//calling from form frmorderdetails
            OrderDetails.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {   // Create an instance of frmNewCustomer 
            frmNewCustomer NewCustomer = new frmNewCustomer(); //calling from form frmNewCustomer
            NewCustomer.ShowDialog();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void processOrderToolStripMenuItem_Click(object sender, EventArgs e)
        {  
            frmOrderDetails OrderDetails = new frmOrderDetails();
            OrderDetails.ShowDialog();
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewCustomer NewCustomer = new frmNewCustomer();
            NewCustomer.ShowDialog();
        }
 
    }
}


