using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Programming_Assignment_Part_2 /*********Programmed by:Vamsi Krishna Illuri ************/

{
    public partial class frmNewCustomer : Form
    {
        public frmNewCustomer()
        {
            InitializeComponent();
        }
        StreamWriter CustomerWriter;
        frmOrderDetails orderDetails=new frmOrderDetails();
        private void btnSaveToFiles_Click_1(object sender, EventArgs e)
        {
            AddCustomer();
        }

        private void AddCustomer()
        {
            try
            {
                string name, street, address, zipcode, phoneNumber;
                //store all data in string varaiables.
                // Get customer details from text fields
                name = txtName.Text;
                street = txtStreet.Text;
                address = txtAddress.Text;
                zipcode = txtPincode.Text;
                phoneNumber = txtPhoneNumber.Text;
                orderDetails.CustomerCount++;// Increment customer count
                                             // Open file to append new customer data
                ofdNewCustomer.ShowDialog();
                string customerfilename = ofdNewCustomer.FileName;

                if (customerfilename.Length > 0)
                    CustomerWriter = new StreamWriter("Customer.txt", true);
                else
                {
                    MessageBox.Show("No file selected");
                    btnSaveToFiles.Enabled = false;
                }

                //combine all the data entered in text file and store in Customer.txt
                CustomerWriter.WriteLine(orderDetails.CustomerCount + "," + name + "," + street + "," + address + "," + zipcode + "," + phoneNumber);
                MessageBox.Show("Data Saved");// Display save message
                // Close the file writer
                CustomerWriter.Close();
                orderDetails.cboCustomerName.Items.Add(name);// Add new customer to combo box

            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message); }

        }

        private void btnNewClear_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            txtStreet.Text = "";
            txtAddress.Text = "";
            txtPincode.Text = "";
            txtPhoneNumber.Text = "";
        }

        private void btnNewExit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

      

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
