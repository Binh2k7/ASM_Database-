namespace ASM
{
    partial class frmProducts
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.lblProductName = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.lblUnitPrice = new System.Windows.Forms.Label();
            this.numUnitPrice = new System.Windows.Forms.NumericUpDown();
            this.lblCostPrice = new System.Windows.Forms.Label();
            this.numCostPrice = new System.Windows.Forms.NumericUpDown();
            this.lblStock = new System.Windows.Forms.Label();
            this.numStock = new System.Windows.Forms.NumericUpDown();
            this.lblImage = new System.Windows.Forms.Label();
            this.txtImagePath = new System.Windows.Forms.TextBox();
            this.btnBrowseImage = new System.Windows.Forms.Button();
            this.btnImportExcel = new System.Windows.Forms.Button();
            this.picProduct = new System.Windows.Forms.PictureBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUnitPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCostPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.SuspendLayout();
            // panelTop
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.txtSearch);
            this.panelTop.Controls.Add(this.btnSearch);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1000, 70);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(194, 124, 91);
            this.lblTitle.Location = new System.Drawing.Point(20, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Product Management";
            this.txtSearch.Location = new System.Drawing.Point(600, 22);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(260, 23);
            this.btnSearch.Location = new System.Drawing.Point(870, 18);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 32);
            this.btnSearch.Text = "Search";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // left form fields
            this.lblCategory.AutoSize = true; this.lblCategory.Location = new System.Drawing.Point(25, 90); this.lblCategory.Text = "Category:";
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.Location = new System.Drawing.Point(120, 87); this.cboCategory.Name = "cboCategory"; this.cboCategory.Size = new System.Drawing.Size(220, 23);
            this.lblProductName.AutoSize = true; this.lblProductName.Location = new System.Drawing.Point(25, 130); this.lblProductName.Text = "Name:";
            this.txtProductName.Location = new System.Drawing.Point(120, 127); this.txtProductName.Name = "txtProductName"; this.txtProductName.Size = new System.Drawing.Size(280, 23);
            this.lblUnitPrice.AutoSize = true; this.lblUnitPrice.Location = new System.Drawing.Point(25, 170); this.lblUnitPrice.Text = "Unit Price:";
            this.numUnitPrice.Location = new System.Drawing.Point(120, 168); this.numUnitPrice.Maximum = 10000000; this.numUnitPrice.Name = "numUnitPrice"; this.numUnitPrice.Size = new System.Drawing.Size(130, 23);
            this.lblCostPrice.AutoSize = true; this.lblCostPrice.Location = new System.Drawing.Point(270, 170); this.lblCostPrice.Text = "Cost Price:";
            this.numCostPrice.Location = new System.Drawing.Point(350, 168); this.numCostPrice.Maximum = 10000000; this.numCostPrice.Name = "numCostPrice"; this.numCostPrice.Size = new System.Drawing.Size(130, 23);
            this.lblStock.AutoSize = true; this.lblStock.Location = new System.Drawing.Point(25, 210); this.lblStock.Text = "Stock:";
            this.numStock.Location = new System.Drawing.Point(120, 208); this.numStock.Maximum = 100000; this.numStock.Name = "numStock"; this.numStock.Size = new System.Drawing.Size(130, 23);
            this.lblImage.AutoSize = true; this.lblImage.Location = new System.Drawing.Point(25, 250); this.lblImage.Text = "Image:";
            this.txtImagePath.Location = new System.Drawing.Point(120, 247); this.txtImagePath.Name = "txtImagePath"; this.txtImagePath.Size = new System.Drawing.Size(250, 23); this.txtImagePath.ReadOnly = true;
            this.btnBrowseImage.Location = new System.Drawing.Point(380, 243); this.btnBrowseImage.Name = "btnBrowseImage"; this.btnBrowseImage.Size = new System.Drawing.Size(100, 32);
            this.btnBrowseImage.Text = "Browse..."; this.btnBrowseImage.Click += new System.EventHandler(this.btnBrowseImage_Click);
            this.btnImportExcel.Location = new System.Drawing.Point(490, 295); this.btnImportExcel.Name = "btnImportExcel"; this.btnImportExcel.Size = new System.Drawing.Size(120, 36);
            this.btnImportExcel.Text = "Import Excel"; this.btnImportExcel.Click += new System.EventHandler(this.btnImportExcel_Click);
            // picture
            this.picProduct.Location = new System.Drawing.Point(520, 90);
            this.picProduct.Name = "picProduct";
            this.picProduct.Size = new System.Drawing.Size(200, 200);
            this.picProduct.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picProduct.BackColor = System.Drawing.Color.White;
            // buttons
            this.btnAdd.Location = new System.Drawing.Point(120, 295); this.btnAdd.Name = "btnAdd"; this.btnAdd.Size = new System.Drawing.Size(110, 40); this.btnAdd.Text = "Add"; this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnUpdate.Location = new System.Drawing.Point(240, 295); this.btnUpdate.Name = "btnUpdate"; this.btnUpdate.Size = new System.Drawing.Size(120, 40); this.btnUpdate.Text = "Edit / Save"; this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btnDelete.Location = new System.Drawing.Point(370, 295); this.btnDelete.Name = "btnDelete"; this.btnDelete.Size = new System.Drawing.Size(110, 40); this.btnDelete.Text = "Delete"; this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnClear.Location = new System.Drawing.Point(620, 295); this.btnClear.Name = "btnClear"; this.btnClear.Size = new System.Drawing.Size(100, 40);
            this.btnClear.Text = "Clear"; this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // grid
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvProducts.Location = new System.Drawing.Point(20, 350);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(960, 300);
            this.dgvProducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellClick);
            this.dgvProducts.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellDoubleClick);
            // form
            this.ClientSize = new System.Drawing.Size(1000, 670);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.picProduct);
            this.Controls.Add(this.btnImportExcel);
            this.Controls.Add(this.btnBrowseImage);
            this.Controls.Add(this.txtImagePath);
            this.Controls.Add(this.lblImage);
            this.Controls.Add(this.numStock);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.numCostPrice);
            this.Controls.Add(this.lblCostPrice);
            this.Controls.Add(this.numUnitPrice);
            this.Controls.Add(this.lblUnitPrice);
            this.Controls.Add(this.txtProductName);
            this.Controls.Add(this.lblProductName);
            this.Controls.Add(this.cboCategory);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.panelTop);
            this.MinimumSize = new System.Drawing.Size(980, 620);
            this.Name = "frmProducts";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Product Management";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUnitPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCostPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Label lblUnitPrice;
        private System.Windows.Forms.NumericUpDown numUnitPrice;
        private System.Windows.Forms.Label lblCostPrice;
        private System.Windows.Forms.NumericUpDown numCostPrice;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.NumericUpDown numStock;
        private System.Windows.Forms.Label lblImage;
        private System.Windows.Forms.TextBox txtImagePath;
        private System.Windows.Forms.Button btnBrowseImage;
        private System.Windows.Forms.Button btnImportExcel;
        private System.Windows.Forms.PictureBox picProduct;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvProducts;
    }
}
