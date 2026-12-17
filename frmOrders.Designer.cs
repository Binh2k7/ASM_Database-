namespace ASM
{
    partial class frmOrders
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.cboCustomer = new System.Windows.Forms.ComboBox();
            this.btnCreateOrder = new System.Windows.Forms.Button();
            this.lblOrderId = new System.Windows.Forms.Label();
            this.lblProduct = new System.Windows.Forms.Label();
            this.cboProduct = new System.Windows.Forms.ComboBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.dgvDetails = new System.Windows.Forms.DataGridView();
            this.lblPay = new System.Windows.Forms.Label();
            this.cboPayMethod = new System.Windows.Forms.ComboBox();
            this.btnPay = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
            this.SuspendLayout();
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Size = new System.Drawing.Size(900, 60);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(194, 124, 91);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "🛒  Sales - Create Invoice";
            this.lblCustomer.AutoSize = true; this.lblCustomer.Location = new System.Drawing.Point(25, 80); this.lblCustomer.Text = "👤  Customer:";
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Location = new System.Drawing.Point(120, 77); this.cboCustomer.Name = "cboCustomer"; this.cboCustomer.Size = new System.Drawing.Size(260, 23);
            this.btnCreateOrder.Location = new System.Drawing.Point(400, 72); this.btnCreateOrder.Name = "btnCreateOrder"; this.btnCreateOrder.Size = new System.Drawing.Size(130, 34);
            this.btnCreateOrder.Text = "📝  Create Order"; this.btnCreateOrder.Click += new System.EventHandler(this.btnCreateOrder_Click);
            this.lblOrderId.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblOrderId.ForeColor = System.Drawing.Color.FromArgb(194, 124, 91);
            this.lblOrderId.Location = new System.Drawing.Point(550, 78); this.lblOrderId.Name = "lblOrderId"; this.lblOrderId.Size = new System.Drawing.Size(200, 23); this.lblOrderId.Text = "Order ID: ---";
            this.lblProduct.AutoSize = true; this.lblProduct.Location = new System.Drawing.Point(25, 125); this.lblProduct.Text = "🧋  Product:";
            this.cboProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProduct.Location = new System.Drawing.Point(120, 122); this.cboProduct.Name = "cboProduct"; this.cboProduct.Size = new System.Drawing.Size(260, 23);
            this.lblQuantity.AutoSize = true; this.lblQuantity.Location = new System.Drawing.Point(400, 125); this.lblQuantity.Text = "🔢  Quantity:";
            this.numQuantity.Location = new System.Drawing.Point(470, 123); this.numQuantity.Minimum = 1; this.numQuantity.Name = "numQuantity"; this.numQuantity.Size = new System.Drawing.Size(80, 23); this.numQuantity.Value = 1;
            this.btnAddItem.Location = new System.Drawing.Point(570, 118); this.btnAddItem.Name = "btnAddItem"; this.btnAddItem.Size = new System.Drawing.Size(110, 34);
            this.btnAddItem.Text = "➕  Add Item"; this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            this.dgvDetails.AllowUserToAddRows = false;
            this.dgvDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDetails.Location = new System.Drawing.Point(20, 170); this.dgvDetails.Name = "dgvDetails"; this.dgvDetails.ReadOnly = true; this.dgvDetails.Size = new System.Drawing.Size(860, 300);
            this.lblPay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblPay.AutoSize = true; this.lblPay.Location = new System.Drawing.Point(25, 490); this.lblPay.Text = "💳  Payment:";
            this.cboPayMethod.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cboPayMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPayMethod.Items.AddRange(new object[] { "Cash", "Card", "BankTransfer" });
            this.cboPayMethod.Location = new System.Drawing.Point(120, 487); this.cboPayMethod.Name = "cboPayMethod"; this.cboPayMethod.Size = new System.Drawing.Size(150, 23); this.cboPayMethod.SelectedIndex = 0;
            this.btnPay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPay.Location = new System.Drawing.Point(290, 480); this.btnPay.Name = "btnPay"; this.btnPay.Size = new System.Drawing.Size(130, 36);
            this.btnPay.Text = "💵  Pay"; this.btnPay.Click += new System.EventHandler(this.btnPay_Click);
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(194, 124, 91);
            this.lblTotal.Location = new System.Drawing.Point(550, 485); this.lblTotal.Name = "lblTotal"; this.lblTotal.Size = new System.Drawing.Size(330, 28);
            this.lblTotal.Text = "Total: 0 VND"; this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ClientSize = new System.Drawing.Size(900, 540);
            this.Controls.Add(this.lblTotal); this.Controls.Add(this.btnPay); this.Controls.Add(this.cboPayMethod); this.Controls.Add(this.lblPay);
            this.Controls.Add(this.dgvDetails); this.Controls.Add(this.btnAddItem); this.Controls.Add(this.numQuantity); this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.cboProduct); this.Controls.Add(this.lblProduct); this.Controls.Add(this.lblOrderId); this.Controls.Add(this.btnCreateOrder);
            this.Controls.Add(this.cboCustomer); this.Controls.Add(this.lblCustomer); this.Controls.Add(this.panelTop);
            this.MinimumSize = new System.Drawing.Size(880, 520);
            this.Name = "frmOrders"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "Sales - Create Invoice";
            this.panelTop.ResumeLayout(false); this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.ResumeLayout(false); this.PerformLayout();
        }
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cboCustomer;
        private System.Windows.Forms.Button btnCreateOrder;
        private System.Windows.Forms.Label lblOrderId;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cboProduct;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.DataGridView dgvDetails;
        private System.Windows.Forms.Label lblPay;
        private System.Windows.Forms.ComboBox cboPayMethod;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.Label lblTotal;
    }
}
