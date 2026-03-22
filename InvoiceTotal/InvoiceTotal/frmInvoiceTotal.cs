using System.Diagnostics.Eventing.Reader;
using System.Linq.Expressions;

namespace InvoiceTotal
{
    public partial class frmInvoiceTotal : Form
    {
        decimal[] invoiceTotals = new decimal[5];
        int index = 0;
        List<decimal> invoiceList = new List<decimal>();

        public frmInvoiceTotal()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtSubtotal.Text == "")
                {
                    MessageBox.Show("Subtotal is a required field.", "Entry Error");
                    txtSubtotal.Focus();
                    return;
                }
                decimal invoiceSubtotal = Convert.ToDecimal(txtSubtotal.Text);
                if (invoiceSubtotal <= 0) || invoiceSubtotal >= 10000) 
                {
                    MessageBox.Show("Subtotal must be greater than 0 and less than 10,000.", "Entry Error");
                    txtSubtotal.Focus();
                    return;
                }
            }
            string customerType = txtCustomerType.Text.Trim().ToUpper();
            decimal discountPercent = 0m;

            if (customerType == "R")
            {
                if (invoiceSubtotal >= 500)
                    discountPercent = .30m;
                else if (invoiceSubtotal >= 250)
                    discountPercent = .25m;
                else
                    discountPercent = 0m;
            }
            else if (customerType == "C")
            {
                discountPercent = .20m;
            }
            else if (customerType == "T")
            {
                if (invoiceSubtotal >= 500)
                    discountPercent = .50m;
                else
                    discountPercent = .40m;
            }
            else
            {
                discountPercent = .10m;
            }

            decimal discountAmount = invoiceSubtotal * discountPercent;
            decimal total = invoiceSubtotal - discountAmount;

            txtDiscountPercent.Text = discountPercent.ToString("p1");
            txtDiscountAmount.Text = discountAmount.ToString("c");
            txtTotal.Text = total.ToString("c");

            invoiceTotals[index] = total;
            index++;
            invoiceList.Add(total);
            Array.Sort(invoiceTotals);

            txtSubtotal.Focus();
        }
        Catch (IndexOutOfRangeException)
        {
            MessageBox.Show("You can only enter up to 5 invoices.")
            txtSubtotal.Focus();
        }
        Catch (Exception ex)
        {
            MessageBox.Show(ex.Message, ex.GetType().Name);
            txtSubtotal.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            string messageArray = "";
            foreach (decimal total in invoiceTotals)
            {
                if (total != 0)
                {
                    messageArray += total.ToString("c") + "\n";
                }
            MessageBox.Show(messageArray, "Order Totals - Array");
                string messageList = "";
                foreach (decimal total in invoiceList)
                {
                    messageList += total.ToString("c") + "\n";
                }
                MessageBox.Show(messageList, "Order Totals - List");
            }
            this.Close();
        }
    }
}
