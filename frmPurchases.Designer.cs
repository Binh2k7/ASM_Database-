namespace ASM
{
    partial class frmPurchases
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.panelCard = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.cboSupplier = new System.Windows.Forms.ComboBox();
            this.lblProduct = new System.Windows.Forms.Label();
            this.cboProduct = new System.Windows.Forms.ComboBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblCost = new System.Windows.Forms.Label();
            this.numCost = new System.Windows.Forms.NumericUpDown();
            this.btnSave = new System.Windows.Forms.Button();
            this.panelCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCost)).BeginInit();
            this.SuspendLayout();
            this.panelCard.BackColor = System.Drawing.Color.White;
            this.panelCard.Controls.Add(this.lblTitle); this.panelCard.Controls.Add(this.lblSupplier); this.panelCard.Controls.Add(this.cboSupplier);
            this.panelCard.Controls.Add(this.lblProduct); this.panelCard.Controls.Add(this.cboProduct); this.panelCard.Controls.Add(this.lblQuantity);
            this.panelCard.Controls.Add(this.numQuantity); this.panelCard.Controls.Add(this.lblCost); this.panelCard.Controls.Add(this.numCost);
            this.panelCard.Controls.Add(this.btnSave);
            this.panelCard.Location = new System.Drawing.Point(40, 30); this.panelCard.Name = "panelCard"; this.panelCard.Size = new System.Drawing.Size(440, 360);
            this.lblTitle.AutoSize = true; this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(194, 124, 91); this.lblTitle.Location = new System.Drawing.Point(30, 25);
            this.lblTitle.Name = "lblTitle"; this.lblTitle.Text = "📥  Purchases";
            this.lblSupplier.AutoSize = true; this.lblSupplier.Location = new System.Drawing.Point(30, 80); this.lblSupplier.Text = "🏭  Supplier:";
            this.cboSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSupplier.Location = new System.Drawing.Point(30, 100); this.cboSupplier.Name = "cboSupplier"; this.cboSupplier.Size = new System.Drawing.Size(380, 23);
            this.lblProduct.AutoSize = true; this.lblProduct.Location = new System.Drawing.Point(30, 140); this.lblProduct.Text = "🧋  Product:";
            this.cboProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProduct.Location = new System.Drawing.Point(30, 160); this.cboProduct.Name = "cboProduct"; this.cboProduct.Size = new System.Drawing.Size(380, 23);
            this.lblQuantity.AutoSize = true; this.lblQuantity.Location = new System.Drawing.Point(30, 200); this.lblQuantity.Text = "🔢  Quantity:";
            this.numQuantity.Location = new System.Drawing.Point(30, 220); this.numQuantity.Minimum = 1; this.numQuantity.Name = "numQuantity"; this.numQuantity.Size = new System.Drawing.Size(150, 23); this.numQuantity.Value = 1;
            this.lblCost.AutoSize = true; this.lblCost.Location = new System.Drawing.Point(220, 200); this.lblCost.Text = "💵  Unit Cost:";
            this.numCost.Location = new System.Drawing.Point(220, 220); this.numCost.Maximum = 10000000; this.numCost.Name = "numCost"; this.numCost.Size = new System.Drawing.Size(190, 23);
            this.btnSave.Location = new System.Drawing.Point(30, 280); this.btnSave.Name = "btnSave"; this.btnSave.Size = new System.Drawing.Size(180, 42);
            this.btnSave.Text = "💾  Save Purchase"; this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 248, 240);
            this.ClientSize = new System.Drawing.Size(520, 430);
            this.Controls.Add(this.panelCard);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.Name = "frmPurchases";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "📥 Purchases";
            this.panelCard.ResumeLayout(false); this.panelCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCost)).EndInit();
            this.ResumeLayout(false);
        }
        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.ComboBox cboSupplier;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cboProduct;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.NumericUpDown numCost;
        private System.Windows.Forms.Button btnSave;
    }
}
