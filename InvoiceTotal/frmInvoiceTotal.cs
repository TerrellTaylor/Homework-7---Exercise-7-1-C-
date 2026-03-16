namespace InvoiceTotal
{
    public partial class frmInvoiceTotal : Form
    {
        public frmInvoiceTotal()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                decimal subtotal = Decimal.Parse(txtSubtotal.Text);
                decimal discountPct = .25m;
                decimal discountAmt = Math.Round(subtotal * discountPct, 2);
                decimal invoiceTotal = Math.Round(subtotal - discountAmt, 2);

                txtDiscountPct.Text = discountPct.ToString("p1");
                txtDiscountAmt.Text = discountAmt.ToString("c");
                txtTotal.Text = invoiceTotal.ToString("c");

                if (subtotal <= 0)
                {
                    MessageBox.Show("Invalid entry. Please enter a value greater than 0.", "Value Error");
                }
                else if (subtotal >= 10000)
                {
                    MessageBox.Show("Invalid entry. Please enter a value less than 10,000.", "Value Error");
                }
            }
            catch
            {
                MessageBox.Show("Invalid entry. Please try again.", "Format Error");
            }
            if (txtSubtotal.Text == "")
            {
                MessageBox.Show("Empty entry. Please input a value into the Subtotal field.", "Null Error");
            }

            txtSubtotal.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}