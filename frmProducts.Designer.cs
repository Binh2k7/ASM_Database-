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
            this.txtProductID = new System.Windows.Forms.TextBox();
            this.lblProductID = new System.Windows.Forms.Label();
            this.lblMinPrice = new System.Windows.Forms.Label();
            this.numMinPrice = new System.Windows.Forms.NumericUpDown();
            this.lblMaxPrice = new System.Windows.Forms.Label();
            this.numMaxPrice = new System.Windows.Forms.NumericUpDown();
            this.btnRemoveImage = new System.Windows.Forms.Button();
            this.panelForm = new System.Windows.Forms.Panel();
            this.lblImagePreview = new System.Windows.Forms.Label();
            this.panelTop.SuspendLayout();
            this.panelForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUnitPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCostPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.SuspendLayout();

            // ===== panelTop (search bar) =====
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.lblProductID);
            this.panelTop.Controls.Add(this.txtProductID);
            this.panelTop.Controls.Add(this.txtSearch);
            this.panelTop.Controls.Add(this.lblMinPrice);
            this.panelTop.Controls.Add(this.numMinPrice);
            this.panelTop.Controls.Add(this.lblMaxPrice);
            this.panelTop.Controls.Add(this.numMaxPrice);
            this.panelTop.Controls.Add(this.btnSearch);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1040, 70);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(194, 124, 91);
            this.lblTitle.Location = new System.Drawing.Point(18, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "🧋  Product Management";

            this.lblProductID.AutoSize = true;
            this.lblProductID.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblProductID.Location = new System.Drawing.Point(310, 24);
            this.lblProductID.Text = "ID:";
            this.txtProductID.Location = new System.Drawing.Point(335, 20);
            this.txtProductID.Name = "txtProductID";
            this.txtProductID.Size = new System.Drawing.Size(55, 25);

            this.txtSearch.Location = new System.Drawing.Point(400, 20);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(180, 25);

            this.lblMinPrice.AutoSize = true;
            this.lblMinPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMinPrice.Location = new System.Drawing.Point(595, 24);
            this.lblMinPrice.Text = "Min ₫:";
            this.numMinPrice.Location = new System.Drawing.Point(645, 20);
            this.numMinPrice.Maximum = 10000000;
            this.numMinPrice.Name = "numMinPrice";
            this.numMinPrice.Size = new System.Drawing.Size(90, 25);
            this.numMinPrice.ThousandsSeparator = true;

            this.lblMaxPrice.AutoSize = true;
            this.lblMaxPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMaxPrice.Location = new System.Drawing.Point(745, 24);
            this.lblMaxPrice.Text = "Max ₫:";
            this.numMaxPrice.Location = new System.Drawing.Point(800, 20);
            this.numMaxPrice.Maximum = 10000000;
            this.numMaxPrice.Name = "numMaxPrice";
            this.numMaxPrice.Size = new System.Drawing.Size(90, 25);
            this.numMaxPrice.ThousandsSeparator = true;

            this.btnSearch.Location = new System.Drawing.Point(905, 16);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 34);
            this.btnSearch.Text = "🔍  Search";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // ===== panelForm (input area) =====
            this.panelForm.BackColor = System.Drawing.Color.White;
            this.panelForm.Location = new System.Drawing.Point(18, 80);
            this.panelForm.Name = "panelForm";
            this.panelForm.Size = new System.Drawing.Size(1000, 210);
            this.panelForm.Controls.Add(this.lblCategory);
            this.panelForm.Controls.Add(this.cboCategory);
            this.panelForm.Controls.Add(this.lblProductName);
            this.panelForm.Controls.Add(this.txtProductName);
            this.panelForm.Controls.Add(this.lblUnitPrice);
            this.panelForm.Controls.Add(this.numUnitPrice);
            this.panelForm.Controls.Add(this.lblCostPrice);
            this.panelForm.Controls.Add(this.numCostPrice);
            this.panelForm.Controls.Add(this.lblStock);
            this.panelForm.Controls.Add(this.numStock);
            this.panelForm.Controls.Add(this.lblImage);
            this.panelForm.Controls.Add(this.txtImagePath);
            this.panelForm.Controls.Add(this.btnBrowseImage);
            this.panelForm.Controls.Add(this.btnRemoveImage);
            this.panelForm.Controls.Add(this.picProduct);
            this.panelForm.Controls.Add(this.lblImagePreview);
            this.panelForm.Controls.Add(this.btnAdd);
            this.panelForm.Controls.Add(this.btnUpdate);
            this.panelForm.Controls.Add(this.btnDelete);
            this.panelForm.Controls.Add(this.btnImportExcel);
            this.panelForm.Controls.Add(this.btnClear);

            // Category
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCategory.Location = new System.Drawing.Point(16, 18);
            this.lblCategory.Text = "📂 Category:";
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboCategory.Location = new System.Drawing.Point(120, 14);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(220, 25);

            // Name
            this.lblProductName.AutoSize = true;
            this.lblProductName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblProductName.Location = new System.Drawing.Point(16, 56);
            this.lblProductName.Text = "✏️ Name:";
            this.txtProductName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtProductName.Location = new System.Drawing.Point(120, 52);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(280, 25);

            // Unit Price
            this.lblUnitPrice.AutoSize = true;
            this.lblUnitPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblUnitPrice.Location = new System.Drawing.Point(16, 94);
            this.lblUnitPrice.Text = "💵 Unit Price:";
            this.numUnitPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numUnitPrice.Location = new System.Drawing.Point(120, 90);
            this.numUnitPrice.Maximum = 10000000;
            this.numUnitPrice.Name = "numUnitPrice";
            this.numUnitPrice.Size = new System.Drawing.Size(120, 25);
            this.numUnitPrice.ThousandsSeparator = true;
            this.numUnitPrice.DecimalPlaces = 0;

            // Cost Price
            this.lblCostPrice.AutoSize = true;
            this.lblCostPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCostPrice.Location = new System.Drawing.Point(260, 94);
            this.lblCostPrice.Text = "📉 Cost:";
            this.numCostPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numCostPrice.Location = new System.Drawing.Point(320, 90);
            this.numCostPrice.Maximum = 10000000;
            this.numCostPrice.Name = "numCostPrice";
            this.numCostPrice.Size = new System.Drawing.Size(120, 25);
            this.numCostPrice.ThousandsSeparator = true;
            this.numCostPrice.DecimalPlaces = 0;

            // Stock
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStock.Location = new System.Drawing.Point(16, 132);
            this.lblStock.Text = "📦 Stock:";
            this.numStock.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numStock.Location = new System.Drawing.Point(120, 128);
            this.numStock.Maximum = 1000000;
            this.numStock.Name = "numStock";
            this.numStock.Size = new System.Drawing.Size(100, 25);

            // Image path
            this.lblImage.AutoSize = true;
            this.lblImage.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblImage.Location = new System.Drawing.Point(16, 170);
            this.lblImage.Text = "🖼️ Image:";
            this.txtImagePath.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtImagePath.Location = new System.Drawing.Point(120, 166);
            this.txtImagePath.Name = "txtImagePath";
            this.txtImagePath.Size = new System.Drawing.Size(220, 23);
            this.txtImagePath.ReadOnly = true;

            this.btnBrowseImage.Location = new System.Drawing.Point(350, 163);
            this.btnBrowseImage.Name = "btnBrowseImage";
            this.btnBrowseImage.Size = new System.Drawing.Size(100, 30);
            this.btnBrowseImage.Text = "📁 Browse";
            this.btnBrowseImage.Click += new System.EventHandler(this.btnBrowseImage_Click);

            this.btnRemoveImage.Location = new System.Drawing.Point(458, 163);
            this.btnRemoveImage.Name = "btnRemoveImage";
            this.btnRemoveImage.Size = new System.Drawing.Size(100, 30);
            this.btnRemoveImage.Text = "❌ Remove";
            this.btnRemoveImage.Click += new System.EventHandler(this.btnRemoveImage_Click);

            // Image preview
            this.lblImagePreview.AutoSize = true;
            this.lblImagePreview.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblImagePreview.ForeColor = System.Drawing.Color.FromArgb(120, 110, 100);
            this.lblImagePreview.Location = new System.Drawing.Point(590, 10);
            this.lblImagePreview.Text = "Preview";

            this.picProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picProduct.Location = new System.Drawing.Point(590, 28);
            this.picProduct.Name = "picProduct";
            this.picProduct.Size = new System.Drawing.Size(150, 130);
            this.picProduct.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProduct.BackColor = System.Drawing.Color.FromArgb(255, 250, 245);

            // Action buttons
            this.btnAdd.Location = new System.Drawing.Point(760, 28);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(110, 36);
            this.btnAdd.Text = "➕  Add";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnUpdate.Location = new System.Drawing.Point(880, 28);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(110, 36);
            this.btnUpdate.Text = "💾  Edit/Save";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Location = new System.Drawing.Point(760, 72);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(110, 36);
            this.btnDelete.Text = "🗑️  Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnImportExcel.Location = new System.Drawing.Point(880, 72);
            this.btnImportExcel.Name = "btnImportExcel";
            this.btnImportExcel.Size = new System.Drawing.Size(110, 36);
            this.btnImportExcel.Text = "📥  Import";
            this.btnImportExcel.Click += new System.EventHandler(this.btnImportExcel_Click);

            this.btnClear.Location = new System.Drawing.Point(760, 116);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(230, 36);
            this.btnClear.Text = "🧹  Clear Form";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // ===== dgvProducts =====
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvProducts.Location = new System.Drawing.Point(18, 300);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(1000, 340);
            this.dgvProducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellClick);

            // ===== Form =====
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 248, 240);
            this.ClientSize = new System.Drawing.Size(1040, 660);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.panelForm);
            this.Controls.Add(this.panelTop);
            this.MinimumSize = new System.Drawing.Size(980, 600);
            this.Name = "frmProducts";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Product Management";

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelForm.ResumeLayout(false);
            this.panelForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUnitPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCostPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelForm;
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
        private System.Windows.Forms.Label lblImagePreview;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.TextBox txtProductID;
        private System.Windows.Forms.Label lblProductID;
        private System.Windows.Forms.Label lblMinPrice;
        private System.Windows.Forms.NumericUpDown numMinPrice;
        private System.Windows.Forms.Label lblMaxPrice;
        private System.Windows.Forms.NumericUpDown numMaxPrice;
        private System.Windows.Forms.Button btnRemoveImage;
    }
}
