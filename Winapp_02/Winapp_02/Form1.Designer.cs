using System.Windows.Forms;
using System.Drawing;

namespace Winapp_02
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblName;
        private TextBox txtName;
        private Label lblPrice;
        private TextBox txtPrice;
        private Label lblQuantity;
        private NumericUpDown numQuantity;
        private Button btn_Add;
        private Button btn_Clear;
        private DataGridView dgvProducts;
        private Label lblGrandTotal;

        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colTotal;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            lblName = new Label();
            txtName = new TextBox();
            lblPrice = new Label();
            txtPrice = new TextBox();
            lblQuantity = new Label();
            numQuantity = new NumericUpDown();
            btn_Add = new Button();
            btn_Clear = new Button();
            dgvProducts = new DataGridView();
            lblGrandTotal = new Label();

            colName = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();

            // lblName
            lblName.Text = "ชื่อสินค้า";
            lblName.Location = new Point(20, 20);

            // txtName
            txtName.Location = new Point(120, 20);
            txtName.Width = 250;

            // lblPrice
            lblPrice.Text = "ราคาต่อหน่วย";
            lblPrice.Location = new Point(20, 60);

            // txtPrice
            txtPrice.Location = new Point(120, 60);
            txtPrice.Width = 250;

            // lblQuantity
            lblQuantity.Text = "จำนวน";
            lblQuantity.Location = new Point(20, 100);

            // numQuantity
            numQuantity.Location = new Point(120, 100);
            numQuantity.Width = 250;
            numQuantity.Minimum = 1;

            // btn_Add
            btn_Add.Text = "เพิ่มข้อมูล";
            btn_Add.Location = new Point(400, 20);
            btn_Add.Click += btn_Add_Click;

            // btn_Clear
            btn_Clear.Text = "ล้างข้อมูล";
            btn_Clear.Location = new Point(400, 60);
            btn_Clear.Click += btn_Clear_Click;

            // DataGridView Columns
            colName.HeaderText = "ชื่อสินค้า";
            colPrice.HeaderText = "ราคา";
            colQuantity.HeaderText = "จำนวน";
            colTotal.HeaderText = "ราคารวม";

            dgvProducts.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    colName, colPrice, colQuantity, colTotal
                });

            dgvProducts.Location = new Point(20, 150);
            dgvProducts.Size = new Size(600, 250);

            // lblGrandTotal
            lblGrandTotal.Location = new Point(400, 420);
            lblGrandTotal.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblGrandTotal.Text = "0.00";

            // Form
            ClientSize = new Size(700, 470);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblPrice);
            Controls.Add(txtPrice);
            Controls.Add(lblQuantity);
            Controls.Add(numQuantity);
            Controls.Add(btn_Add);
            Controls.Add(btn_Clear);
            Controls.Add(dgvProducts);
            Controls.Add(lblGrandTotal);

            Text = "ระบบบันทึกสินค้า";
            Load += Form1_Load;

            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}