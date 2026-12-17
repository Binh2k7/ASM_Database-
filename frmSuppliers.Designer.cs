namespace ASM
{
    partial class frmSuppliers
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvSuppliers = new System.Windows.Forms.DataGridView();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).BeginInit();
            this.SuspendLayout();
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.lblTitle); this.panelTop.Controls.Add(this.txtSearch); this.panelTop.Controls.Add(this.btnSearch);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top; this.panelTop.Size = new System.Drawing.Size(900, 70);
            this.lblTitle.AutoSize = true; this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(194, 124, 91); this.lblTitle.Location = new System.Drawing.Point(20, 18);
            this.lblTitle.Name = "lblTitle"; this.lblTitle.Text = "🏭  Supplier Management";
            this.txtSearch.Location = new System.Drawing.Point(500, 22); this.txtSearch.Name = "txtSearch"; this.txtSearch.Size = new System.Drawing.Size(250, 23);
            this.btnSearch.Location = new System.Drawing.Point(760, 18); this.btnSearch.Name = "btnSearch"; this.btnSearch.Size = new System.Drawing.Size(100, 32);
            this.btnSearch.Text = "🔍  Search"; this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            this.lblName.AutoSize = true; this.lblName.Location = new System.Drawing.Point(25, 90); this.lblName.Text = "🏭  Supplier Name:";
            this.txtName.Location = new System.Drawing.Point(150, 87); this.txtName.Name = "txtName"; this.txtName.Size = new System.Drawing.Size(300, 23);
            this.lblPhone.AutoSize = true; this.lblPhone.Location = new System.Drawing.Point(25, 130); this.lblPhone.Text = "📱  Phone:";
            this.txtPhone.Location = new System.Drawing.Point(150, 127); this.txtPhone.Name = "txtPhone"; this.txtPhone.Size = new System.Drawing.Size(200, 23);
            this.lblAddress.AutoSize = true; this.lblAddress.Location = new System.Drawing.Point(25, 170); this.lblAddress.Text = "📍  Address:";
            this.txtAddress.Location = new System.Drawing.Point(150, 167); this.txtAddress.Name = "txtAddress"; this.txtAddress.Size = new System.Drawing.Size(380, 23);
            this.btnAdd.Location = new System.Drawing.Point(150, 215); this.btnAdd.Name = "btnAdd"; this.btnAdd.Size = new System.Drawing.Size(100, 36); this.btnAdd.Text = "➕  Add"; this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnUpdate.Location = new System.Drawing.Point(260, 215); this.btnUpdate.Name = "btnUpdate"; this.btnUpdate.Size = new System.Drawing.Size(100, 36); this.btnUpdate.Text = "💾  Edit"; this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btnDelete.Location = new System.Drawing.Point(370, 215); this.btnDelete.Name = "btnDelete"; this.btnDelete.Size = new System.Drawing.Size(100, 36); this.btnDelete.Text = "🗑️  Delete"; this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnClear.Location = new System.Drawing.Point(480, 215); this.btnClear.Name = "btnClear"; this.btnClear.Size = new System.Drawing.Size(100, 36); this.btnClear.Text = "🧹  Clear"; this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            this.dgvSuppliers.AllowUserToAddRows = false;
            this.dgvSuppliers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSuppliers.Location = new System.Drawing.Point(20, 270); this.dgvSuppliers.Name = "dgvSuppliers"; this.dgvSuppliers.ReadOnly = true;
            this.dgvSuppliers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.dgvSuppliers.Size = new System.Drawing.Size(860, 320);
            this.dgvSuppliers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSuppliers_CellClick);
            this.ClientSize = new System.Drawing.Size(900, 610);
            this.Controls.Add(this.dgvSuppliers); this.Controls.Add(this.btnClear); this.Controls.Add(this.btnDelete); this.Controls.Add(this.btnUpdate); this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtAddress); this.Controls.Add(this.lblAddress); this.Controls.Add(this.txtPhone); this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtName); this.Controls.Add(this.lblName); this.Controls.Add(this.panelTop);
            this.MinimumSize = new System.Drawing.Size(880, 560);
            this.Name = "frmSuppliers"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; this.Text = "Supplier Management";
            this.panelTop.ResumeLayout(false); this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).EndInit();
            this.ResumeLayout(false); this.PerformLayout();
        }
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvSuppliers;
    }
}
