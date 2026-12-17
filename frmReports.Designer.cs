namespace ASM
{
    partial class frmReports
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
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnDaily = new System.Windows.Forms.Button();
            this.btnMonthly = new System.Windows.Forms.Button();
            this.btnTop = new System.Windows.Forms.Button();
            this.btnInventory = new System.Windows.Forms.Button();
            this.btnProfit = new System.Windows.Forms.Button();
            this.btnProfitByEmployee = new System.Windows.Forms.Button();
            this.btnYearlyRevenue = new System.Windows.Forms.Button();
            this.btnImportByProduct = new System.Windows.Forms.Button();
            this.lblSummary = new System.Windows.Forms.Label();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.panelDiscount = new System.Windows.Forms.Panel();
            this.lblDiscountTitle = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtDiscountCode = new System.Windows.Forms.TextBox();
            this.lblDesc = new System.Windows.Forms.Label();
            this.txtDiscountDesc = new System.Windows.Forms.TextBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cboDiscountType = new System.Windows.Forms.ComboBox();
            this.lblValue = new System.Windows.Forms.Label();
            this.numDiscountValue = new System.Windows.Forms.NumericUpDown();
            this.lblMinOrder = new System.Windows.Forms.Label();
            this.numMinOrder = new System.Windows.Forms.NumericUpDown();
            this.lblMaxUsage = new System.Windows.Forms.Label();
            this.numMaxUsage = new System.Windows.Forms.NumericUpDown();
            this.lblValidFrom = new System.Windows.Forms.Label();
            this.dtpValidFrom = new System.Windows.Forms.DateTimePicker();
            this.lblValidTo = new System.Windows.Forms.Label();
            this.dtpValidTo = new System.Windows.Forms.DateTimePicker();
            this.btnCreateDiscount = new System.Windows.Forms.Button();
            this.btnDeleteDiscount = new System.Windows.Forms.Button();
            this.btnRefreshDiscount = new System.Windows.Forms.Button();
            this.dgvDiscounts = new System.Windows.Forms.DataGridView();
            this.panelReportButtons = new System.Windows.Forms.Panel();
            this.panelTop.SuspendLayout();
            this.panelReportButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.panelDiscount.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscountValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinOrder)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxUsage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiscounts)).BeginInit();
            this.SuspendLayout();

            // ===== panelTop =====
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.lblFrom);
            this.panelTop.Controls.Add(this.dtpFrom);
            this.panelTop.Controls.Add(this.lblTo);
            this.panelTop.Controls.Add(this.dtpTo);
            this.panelTop.Controls.Add(this.panelReportButtons);
            this.panelTop.Controls.Add(this.lblSummary);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.panelTop.Size = new System.Drawing.Size(1140, 168);

            // Title
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(194, 124, 91);
            this.lblTitle.Location = new System.Drawing.Point(18, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "📊  Reports & Analytics";

            // Date range
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFrom.Location = new System.Drawing.Point(320, 18);
            this.lblFrom.Text = "📅 From:";
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpFrom.Location = new System.Drawing.Point(390, 14);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(130, 25);

            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTo.Location = new System.Drawing.Point(540, 18);
            this.lblTo.Text = "→  To:";
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpTo.Location = new System.Drawing.Point(590, 14);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(130, 25);

            // ===== Report buttons panel =====
            this.panelReportButtons.BackColor = System.Drawing.Color.FromArgb(255, 250, 245);
            this.panelReportButtons.Location = new System.Drawing.Point(18, 50);
            this.panelReportButtons.Name = "panelReportButtons";
            this.panelReportButtons.Size = new System.Drawing.Size(1100, 80);
            this.panelReportButtons.Controls.Add(this.btnDaily);
            this.panelReportButtons.Controls.Add(this.btnMonthly);
            this.panelReportButtons.Controls.Add(this.btnTop);
            this.panelReportButtons.Controls.Add(this.btnInventory);
            this.panelReportButtons.Controls.Add(this.btnProfit);
            this.panelReportButtons.Controls.Add(this.btnProfitByEmployee);
            this.panelReportButtons.Controls.Add(this.btnYearlyRevenue);
            this.panelReportButtons.Controls.Add(this.btnImportByProduct);

            // Row 1 buttons
            this.btnDaily.Location = new System.Drawing.Point(8, 8);
            this.btnDaily.Name = "btnDaily";
            this.btnDaily.Size = new System.Drawing.Size(155, 30);
            this.btnDaily.Text = "📈  Daily Revenue";
            this.btnDaily.Click += new System.EventHandler(this.btnDaily_Click);

            this.btnMonthly.Location = new System.Drawing.Point(170, 8);
            this.btnMonthly.Name = "btnMonthly";
            this.btnMonthly.Size = new System.Drawing.Size(170, 30);
            this.btnMonthly.Text = "📅  Monthly Revenue";
            this.btnMonthly.Click += new System.EventHandler(this.btnMonthly_Click);

            this.btnTop.Location = new System.Drawing.Point(348, 8);
            this.btnTop.Name = "btnTop";
            this.btnTop.Size = new System.Drawing.Size(150, 30);
            this.btnTop.Text = "🏆  Top Products";
            this.btnTop.Click += new System.EventHandler(this.btnTop_Click);

            this.btnInventory.Location = new System.Drawing.Point(506, 8);
            this.btnInventory.Name = "btnInventory";
            this.btnInventory.Size = new System.Drawing.Size(140, 30);
            this.btnInventory.Text = "📦  Inventory";
            this.btnInventory.Click += new System.EventHandler(this.btnInventory_Click);

            this.btnProfit.Location = new System.Drawing.Point(654, 8);
            this.btnProfit.Name = "btnProfit";
            this.btnProfit.Size = new System.Drawing.Size(130, 30);
            this.btnProfit.Text = "💰  Profit";
            this.btnProfit.Click += new System.EventHandler(this.btnProfit_Click);

            // Row 2 buttons
            this.btnProfitByEmployee.Location = new System.Drawing.Point(8, 44);
            this.btnProfitByEmployee.Name = "btnProfitByEmployee";
            this.btnProfitByEmployee.Size = new System.Drawing.Size(180, 30);
            this.btnProfitByEmployee.Text = "👤  Profit by Employee";
            this.btnProfitByEmployee.Click += new System.EventHandler(this.btnProfitByEmployee_Click);

            this.btnYearlyRevenue.Location = new System.Drawing.Point(196, 44);
            this.btnYearlyRevenue.Name = "btnYearlyRevenue";
            this.btnYearlyRevenue.Size = new System.Drawing.Size(160, 30);
            this.btnYearlyRevenue.Text = "📆  Yearly Revenue";
            this.btnYearlyRevenue.Click += new System.EventHandler(this.btnYearlyRevenue_Click);

            this.btnImportByProduct.Location = new System.Drawing.Point(364, 44);
            this.btnImportByProduct.Name = "btnImportByProduct";
            this.btnImportByProduct.Size = new System.Drawing.Size(175, 30);
            this.btnImportByProduct.Text = "📥  Import by Product";
            this.btnImportByProduct.Click += new System.EventHandler(this.btnImportByProduct_Click);

            // Summary label
            this.lblSummary.AutoSize = true;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(120, 110, 100);
            this.lblSummary.Location = new System.Drawing.Point(18, 138);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(600, 17);
            this.lblSummary.Text = "ℹ️  Select a date range and click a report button above";

            // ===== dgvReport =====
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvReport.Location = new System.Drawing.Point(18, 178);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.Size = new System.Drawing.Size(1100, 230);
            this.dgvReport.TabIndex = 1;

            // ===== panelDiscount =====
            this.panelDiscount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.panelDiscount.BackColor = System.Drawing.Color.White;
            this.panelDiscount.Location = new System.Drawing.Point(18, 420);
            this.panelDiscount.Name = "panelDiscount";
            this.panelDiscount.Size = new System.Drawing.Size(1100, 280);
            this.panelDiscount.Controls.Add(this.lblDiscountTitle);
            this.panelDiscount.Controls.Add(this.lblCode);
            this.panelDiscount.Controls.Add(this.txtDiscountCode);
            this.panelDiscount.Controls.Add(this.lblDesc);
            this.panelDiscount.Controls.Add(this.txtDiscountDesc);
            this.panelDiscount.Controls.Add(this.lblType);
            this.panelDiscount.Controls.Add(this.cboDiscountType);
            this.panelDiscount.Controls.Add(this.lblValue);
            this.panelDiscount.Controls.Add(this.numDiscountValue);
            this.panelDiscount.Controls.Add(this.lblMinOrder);
            this.panelDiscount.Controls.Add(this.numMinOrder);
            this.panelDiscount.Controls.Add(this.lblMaxUsage);
            this.panelDiscount.Controls.Add(this.numMaxUsage);
            this.panelDiscount.Controls.Add(this.lblValidFrom);
            this.panelDiscount.Controls.Add(this.dtpValidFrom);
            this.panelDiscount.Controls.Add(this.lblValidTo);
            this.panelDiscount.Controls.Add(this.dtpValidTo);
            this.panelDiscount.Controls.Add(this.btnCreateDiscount);
            this.panelDiscount.Controls.Add(this.btnDeleteDiscount);
            this.panelDiscount.Controls.Add(this.btnRefreshDiscount);
            this.panelDiscount.Controls.Add(this.dgvDiscounts);

            this.lblDiscountTitle.AutoSize = true;
            this.lblDiscountTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblDiscountTitle.ForeColor = System.Drawing.Color.FromArgb(194, 124, 91);
            this.lblDiscountTitle.Location = new System.Drawing.Point(14, 10);
            this.lblDiscountTitle.Name = "lblDiscountTitle";
            this.lblDiscountTitle.Text = "🏷️  Discount Codes";

            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(16, 48);
            this.lblCode.Text = "Code:";
            this.txtDiscountCode.Location = new System.Drawing.Point(70, 45);
            this.txtDiscountCode.Name = "txtDiscountCode";
            this.txtDiscountCode.Size = new System.Drawing.Size(120, 25);

            this.lblDesc.AutoSize = true;
            this.lblDesc.Location = new System.Drawing.Point(205, 48);
            this.lblDesc.Text = "Description:";
            this.txtDiscountDesc.Location = new System.Drawing.Point(290, 45);
            this.txtDiscountDesc.Name = "txtDiscountDesc";
            this.txtDiscountDesc.Size = new System.Drawing.Size(200, 25);

            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(510, 48);
            this.lblType.Text = "Type:";
            this.cboDiscountType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDiscountType.Items.AddRange(new object[] { "Percent", "Amount" });
            this.cboDiscountType.Location = new System.Drawing.Point(555, 45);
            this.cboDiscountType.Name = "cboDiscountType";
            this.cboDiscountType.Size = new System.Drawing.Size(100, 25);
            this.cboDiscountType.SelectedIndex = 0;

            this.lblValue.AutoSize = true;
            this.lblValue.Location = new System.Drawing.Point(670, 48);
            this.lblValue.Text = "Value:";
            this.numDiscountValue.Location = new System.Drawing.Point(720, 45);
            this.numDiscountValue.Maximum = 10000000;
            this.numDiscountValue.Name = "numDiscountValue";
            this.numDiscountValue.Size = new System.Drawing.Size(90, 25);
            this.numDiscountValue.Value = 10;
            this.numDiscountValue.DecimalPlaces = 0;

            this.lblMinOrder.AutoSize = true;
            this.lblMinOrder.Location = new System.Drawing.Point(16, 82);
            this.lblMinOrder.Text = "Min Order:";
            this.numMinOrder.Location = new System.Drawing.Point(95, 79);
            this.numMinOrder.Maximum = 100000000;
            this.numMinOrder.Name = "numMinOrder";
            this.numMinOrder.Size = new System.Drawing.Size(100, 25);

            this.lblMaxUsage.AutoSize = true;
            this.lblMaxUsage.Location = new System.Drawing.Point(215, 82);
            this.lblMaxUsage.Text = "Max Usage (0=∞):";
            this.numMaxUsage.Location = new System.Drawing.Point(340, 79);
            this.numMaxUsage.Maximum = 1000000;
            this.numMaxUsage.Name = "numMaxUsage";
            this.numMaxUsage.Size = new System.Drawing.Size(80, 25);

            this.lblValidFrom.AutoSize = true;
            this.lblValidFrom.Location = new System.Drawing.Point(440, 82);
            this.lblValidFrom.Text = "Valid From:";
            this.dtpValidFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpValidFrom.Location = new System.Drawing.Point(520, 79);
            this.dtpValidFrom.Name = "dtpValidFrom";
            this.dtpValidFrom.Size = new System.Drawing.Size(120, 25);

            this.lblValidTo.AutoSize = true;
            this.lblValidTo.Location = new System.Drawing.Point(660, 82);
            this.lblValidTo.Text = "Valid To:";
            this.dtpValidTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpValidTo.Location = new System.Drawing.Point(725, 79);
            this.dtpValidTo.Name = "dtpValidTo";
            this.dtpValidTo.Size = new System.Drawing.Size(120, 25);

            // Action buttons
            this.btnCreateDiscount.Location = new System.Drawing.Point(870, 42);
            this.btnCreateDiscount.Name = "btnCreateDiscount";
            this.btnCreateDiscount.Size = new System.Drawing.Size(110, 32);
            this.btnCreateDiscount.Text = "✅  Create";
            this.btnCreateDiscount.Click += new System.EventHandler(this.btnCreateDiscount_Click);

            this.btnDeleteDiscount.Location = new System.Drawing.Point(870, 78);
            this.btnDeleteDiscount.Name = "btnDeleteDiscount";
            this.btnDeleteDiscount.Size = new System.Drawing.Size(110, 32);
            this.btnDeleteDiscount.Text = "🗑️  Delete";
            this.btnDeleteDiscount.Click += new System.EventHandler(this.btnDeleteDiscount_Click);

            this.btnRefreshDiscount.Location = new System.Drawing.Point(990, 42);
            this.btnRefreshDiscount.Name = "btnRefreshDiscount";
            this.btnRefreshDiscount.Size = new System.Drawing.Size(95, 32);
            this.btnRefreshDiscount.Text = "🔄  Refresh";
            this.btnRefreshDiscount.Click += new System.EventHandler(this.btnRefreshDiscount_Click);

            // Discounts grid
            this.dgvDiscounts.AllowUserToAddRows = false;
            this.dgvDiscounts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDiscounts.Location = new System.Drawing.Point(14, 120);
            this.dgvDiscounts.Name = "dgvDiscounts";
            this.dgvDiscounts.ReadOnly = true;
            this.dgvDiscounts.Size = new System.Drawing.Size(1070, 148);

            // ===== Form =====
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 248, 240);
            this.ClientSize = new System.Drawing.Size(1140, 720);
            this.Controls.Add(this.panelDiscount);
            this.Controls.Add(this.dgvReport);
            this.Controls.Add(this.panelTop);
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "frmReports";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reports & Discount Codes";

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelReportButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.panelDiscount.ResumeLayout(false);
            this.panelDiscount.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscountValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinOrder)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxUsage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiscounts)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelReportButtons;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnDaily;
        private System.Windows.Forms.Button btnMonthly;
        private System.Windows.Forms.Button btnTop;
        private System.Windows.Forms.Button btnInventory;
        private System.Windows.Forms.Button btnProfit;
        private System.Windows.Forms.Button btnProfitByEmployee;
        private System.Windows.Forms.Button btnYearlyRevenue;
        private System.Windows.Forms.Button btnImportByProduct;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Panel panelDiscount;
        private System.Windows.Forms.Label lblDiscountTitle;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtDiscountCode;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.TextBox txtDiscountDesc;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cboDiscountType;
        private System.Windows.Forms.Label lblValue;
        private System.Windows.Forms.NumericUpDown numDiscountValue;
        private System.Windows.Forms.Label lblMinOrder;
        private System.Windows.Forms.NumericUpDown numMinOrder;
        private System.Windows.Forms.Label lblMaxUsage;
        private System.Windows.Forms.NumericUpDown numMaxUsage;
        private System.Windows.Forms.Label lblValidFrom;
        private System.Windows.Forms.DateTimePicker dtpValidFrom;
        private System.Windows.Forms.Label lblValidTo;
        private System.Windows.Forms.DateTimePicker dtpValidTo;
        private System.Windows.Forms.Button btnCreateDiscount;
        private System.Windows.Forms.Button btnDeleteDiscount;
        private System.Windows.Forms.Button btnRefreshDiscount;
        private System.Windows.Forms.DataGridView dgvDiscounts;
    }
}
