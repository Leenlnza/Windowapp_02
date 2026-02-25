using System;
using System.Windows.Forms;

namespace Winapp_02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblGrandTotal.Text = "0.00";
            numQuantity.Minimum = 1;
            numQuantity.Value = 1;
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("กรุณากรอกชื่อสินค้า");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("กรุณากรอกราคาให้ถูกต้อง");
                return;
            }

            int quantity = (int)numQuantity.Value;

            decimal total = price * quantity;

            dgvProducts.Rows.Add(
                txtName.Text,
                price.ToString("0.00"),
                quantity,
                total.ToString("0.00")
            );

            CalculateGrandTotal();
            ClearInputs();
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtPrice.Clear();
            numQuantity.Value = 1;
            txtName.Focus();
        }

        private void CalculateGrandTotal()
        {
            decimal grandTotal = 0;

            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.Cells[3].Value != null)
                {
                    grandTotal += Convert.ToDecimal(row.Cells[3].Value);
                }
            }

            lblGrandTotal.Text = grandTotal.ToString("0.00");
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtPrice.Clear();
            numQuantity.Value = 1;
            txtName.Focus();
        }
    }
}