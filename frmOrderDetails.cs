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
using System.Xml.Linq;

namespace Programming_Assignment_Part_2 /*********Programmed by:Vamsi Krishna Illuri ************/

{
    public partial class frmOrderDetails : Form
    {
        public frmOrderDetails()
        {
            InitializeComponent();
        }
        //Create an instance of frmReceipts
        frmReceipts receipt = new frmReceipts();
        
        //declare a Constant for Tax rate and delivery cost 
        const float TaxRate = 0.10f;
        const float deliveryCost = 5.00f;

        //varaible for while loop
        string index;
        public int CustomerCount = 0;

        // List to hold customer data
        public List<string[]> customerlist = new List<string[]>();
    
        //For while loop to increment
        int count = 0;
        private void frmOrderDetails_Load(object sender, EventArgs e)
        {
            try
            {
                // Set default selections for pizza size and crust type
                rdbLarge.Checked = true;
                rdbTraditional.Checked = true;

                string currentLine;
                string[] fields = new string[5];

                // Reading customer data from file and populating customer list
                StreamReader customerReader = new StreamReader("Customer.txt");

                while (customerReader.EndOfStream == false)
                {
                    currentLine = customerReader.ReadLine();
                    fields = currentLine.Split(','); // Split the line into an array of fields
                    customerlist.Add(fields); // Add the fields to the customer list

                    // Add the customer names to the combo box for selection
                    cboCustomerName.Items.Add(fields[1]); // Add customer name to combo box

                    index = (fields[2] + fields[3] + fields[4]);// add street, address, and pincode to index

                    count++;
                    CustomerCount++; // Increment customer count
                }
                customerReader.Close();//To close  The file
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message); 
            }// Display any exceptions that occur

        }
        private void btnReceipt_Click(object sender, EventArgs e)
        {
            CalculatePrice();
            receipt.ShowDialog();

        }
        public void CalculatePrice()
        {
            try
            {
                // Array to hold the receipt data
                string[] outputArray = new string[2];

               /*customer name */
                if (cboCustomerName.SelectedIndex < 0)
                {
                    MessageBox.Show("Please select a customer name."); // Check if a customer has been selected
                    return;
                }

                outputArray[0] = "Customer Name :";    // Add customer name to listview
                outputArray[1] = cboCustomerName.SelectedItem.ToString();
                ListViewItem customerName = new ListViewItem(outputArray);
                receipt.lvwReceipt.Items.Add(customerName);
                customerName.Selected = true;

                /*Number of pizzas*/
                int numberOfPizzas = hsbNumberOfPizza.Value;   //Verify that the user selected number of Pizzas
                if (numberOfPizzas == 0)
                {
                    MessageBox.Show("Please specify number of Pizzas");
                    return;
                }
                outputArray[0] = "Number of Pizzas :";   //add number of pizzas to listview
                outputArray[1] = numberOfPizzas.ToString();
                ListViewItem numberOfPizza = new ListViewItem(outputArray);
                receipt.lvwReceipt.Items.Add(numberOfPizza);

                /*Calculate pizza size and cost*/
                float smallPizzaCost = 8.00f; 
                float mediumPizzaCost = 10.00f;
                float largePizzaCost = 12.00f;
                float superPizzaCost = 14.00f;
                float pizzaCost = 0;
                string pizzaSize = "";
                if (rdbSmall.Checked)
                {
                    pizzaCost = smallPizzaCost;
                    pizzaSize = "Small";
                }
                else if (rdbMedium.Checked == true)
                {
                    pizzaCost = mediumPizzaCost;
                    pizzaSize = "Medium";
                }
                else if (rdbLarge.Checked == true)
                {
                    pizzaCost = largePizzaCost;
                    pizzaSize = "Large";
                }
                else if (rdbSuper.Checked == true)
                {
                    pizzaCost = superPizzaCost;
                    pizzaSize = "Super";
                }
                outputArray[0] = "Pizza Size & Cost :";
                outputArray[1] = pizzaSize + pizzaCost.ToString("F2");
                ListViewItem pizzaSizeItem = new ListViewItem(outputArray);
                receipt.lvwReceipt.Items.Add(pizzaSizeItem);

                /* Add pizza size and cost to receipt*/
                
                float deepDishCrust = 2.00f;  // Prices for different crust types for pizza
                const float traditionalCrust = 0;
                float thinCrust = 0;
                float crustCost = 0.0f;
                string crustType = "";

                if (rdbDeepDish.Checked == true)
                {
                    crustCost = deepDishCrust;
                    crustType = "Deep Dish";

                }
                if (rdbTraditional.Checked == true)
                {
                    crustCost = traditionalCrust;
                    crustType = "Traditional";
                }
                if (rdbThin.Checked == true)
                {
                    crustCost = thinCrust;
                    crustType = "Thin";
                }
                // Add crust type and cost to receipt
                outputArray[0] = "Crust Type :";
                outputArray[1] = crustType + crustCost.ToString("F2");
                ListViewItem crustTypeItem = new ListViewItem(outputArray);
                receipt.lvwReceipt.Items.Add(crustTypeItem);

                /*Calculate the toppings cost*/
                
                float toppingsCost = 0.0f;             
                string selectedToppings = "";
                for (int index = 0; index < lstToppings.SelectedItems.Count; index++)
                {
                    if (index > 0)
                    {
                        toppingsCost = toppingsCost + 1.00f;
                        selectedToppings = ",";

                    }
                    selectedToppings += lstToppings.SelectedItems[index].ToString();
                }
                outputArray[0] = "Toppings :";
                // Add toppings cost to receipt
                if (selectedToppings != "")
                {
                    outputArray[1] = selectedToppings + "$" + toppingsCost.ToString("F2");
                }

                ListViewItem toppingsCostItem = new ListViewItem(outputArray);
                receipt.lvwReceipt.Items.Add(toppingsCostItem);

                /* Calculate subtotal (pizza + crust + toppings)*/
                float subTotal = (pizzaCost * numberOfPizzas) + (crustCost * numberOfPizzas) + (toppingsCost * numberOfPizzas);
                outputArray[0] = "Sub Total :";
                outputArray[1] = subTotal.ToString("C2");
                ListViewItem subTotalItem = new ListViewItem(outputArray);
                receipt.lvwReceipt.Items.Add(subTotalItem);


                /* Calculate student discount if applicable*/
                float studentDiscount = 0.05f; // Student gets  discount (5%)
                float discount;
                String discountStudent = "";
                if (chkStudentDiscount.Checked)
                {
                    discount = studentDiscount;
                    discountStudent = "5% Student Discount";
                }
                else
                {
                    discount = 0.0f;
                    discountStudent = "NO Discount";

                }
                outputArray[0] = "Discount :";
                outputArray[1] = discountStudent.ToString();
                ListViewItem discountTypeItem = new ListViewItem(outputArray);
                receipt.lvwReceipt.Items.Add(discountTypeItem);

                /*Calculate tax */

                float discountSubTotal = subTotal * discount;
                float tax = (subTotal - discountSubTotal) * TaxRate;
                outputArray[0] = "TAX :";
                outputArray[1] = tax.ToString("F2");
                ListViewItem taxItem = new ListViewItem(outputArray);
                receipt.lvwReceipt.Items.Add(taxItem);

                //Verify user selected delivery or pickup
                float deliveryCharge;// Check for delivery charge
                string deliveryType = "";

                if (chkDelivery.Checked)
                {
                    deliveryCharge = deliveryCost;
                    deliveryType = "5$ forDelivery";
                }
                else
                {
                    deliveryCharge = 0.0f;
                    deliveryType = "Pickup";
                }
                // Add delivery type to receipt
                outputArray[0] = "Delivery or Pickup :";
                outputArray[1] = deliveryType.ToString();
                ListViewItem deliveryTypeItem = new ListViewItem(outputArray);
                receipt.lvwReceipt.Items.Add(deliveryTypeItem);

                /*Add delivery address if delivery is selected*/
                if (chkDelivery.Checked)
                {

                    outputArray[0] = "Delivery Address";
                    foreach (var customer in customerlist)
                    {
                        if (customer[1] == cboCustomerName.SelectedItem.ToString())
                        {
                            index = (customer[2] + customer[3] + customer[4]);
                        }
                    }
                    outputArray[1] = index.ToString(); // Display full address in listview
                    ListViewItem indexTypeItem = new ListViewItem(outputArray);
                    receipt.lvwReceipt.Items.Add(indexTypeItem);
                }

                /* Calculate the final total cost*/

                float totalAfterDiscount = subTotal - discountSubTotal;
                float totalCost = totalAfterDiscount + tax + deliveryCharge;
                outputArray[0] = "Total Cost :";
                outputArray[1] = totalCost.ToString("C2");
                ListViewItem totalCostItem = new ListViewItem(outputArray);
                receipt.lvwReceipt.Items.Add(totalCostItem);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

 

        private void hsbNumberOfPizza_Scroll(object sender, ScrollEventArgs e)
        {
            try
            {   // Display the selected number of pizzas by using hsbscrollbar
                lblNumberOfPizza.Text = hsbNumberOfPizza.Value.ToString();
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message); } // Display any exceptions that occur

        }

        private void btnOrderdetailsClear_Click(object sender, EventArgs e)
        {
            clearOrderDetails();
        }
        private void clearOrderDetails()
        { //clear the input values
            hsbNumberOfPizza.Value = 1;
            rdbLarge.Checked = true;
            rdbTraditional.Checked = true;
            lblNumberOfPizza.Text = "";
            cboCustomerName.SelectedIndex=-1;
            lstToppings.SelectedIndex = -1;  
            chkDelivery.Checked = false;
            chkStudentDiscount.Checked = false;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }

        private void receiptToolStripMenuItem_Click(object sender, EventArgs e)
        {

            CalculatePrice();
            receipt.ShowDialog();
        }

        private void btnOrderDetailsExit_Click(object sender, EventArgs e)
        {
            this .Close();
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clearOrderDetails();
        }
    }
}
