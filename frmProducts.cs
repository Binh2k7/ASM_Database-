using System;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace ASM
{
    public partial class frmProducts : Form
    {
        private string imagesFolder;
        private int? selectedProductId = null;

        public frmProducts()
        {
            InitializeComponent();
            imagesFolder = Path.Combine(Application.StartupPath, "Images");
            if (!Directory.Exists(imagesFolder))
                Directory.CreateDirectory(imagesFolder);
            ApplyTheme();
            // Only Admin may change the catalogue; other roles can view and search
            bool isAdmin = frmLogin.CurrentPosition == "Admin";
            btnAdd.Visible = btnUpdate.Visible = btnDelete.Visible = isAdmin;
            btnImportExcel.Visible = btnBrowseImage.Visible = btnRemoveImage.Visible = isAdmin;
            LoadCategories();
            LoadData();
        }

        private void ApplyTheme()
        {
            UITheme.ApplyForm(this);
            UITheme.StyleDataGridView(dgvProducts);
            UITheme.StyleTextBox(txtSearch);
            UITheme.StyleTextBox(txtProductID);
            UITheme.StyleTextBox(txtProductName);
            UITheme.StyleTextBox(txtImagePath);
            UITheme.StyleComboBox(cboCategory);
            UITheme.StyleNumericUpDown(numUnitPrice);
            UITheme.StyleNumericUpDown(numCostPrice);
            UITheme.StyleNumericUpDown(numStock);
            UITheme.StyleNumericUpDown(numMinPrice);
            UITheme.StyleNumericUpDown(numMaxPrice);
            UITheme.StylePrimaryButton(btnAdd);
            UITheme.StyleSecondaryButton(btnUpdate);
            UITheme.StyleDangerButton(btnDelete);
            UITheme.StyleSecondaryButton(btnSearch);
            UITheme.StyleSecondaryButton(btnBrowseImage);
            UITheme.StyleSecondaryButton(btnRemoveImage);
            UITheme.StyleSecondaryButton(btnImportExcel);
            UITheme.StyleSecondaryButton(btnClear);
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = UITheme.Primary;
            panelTop.BackColor = Color.White;
            panelForm.BackColor = Color.White;
            picProduct.BackColor = Color.FromArgb(255, 250, 245);
            picProduct.BorderStyle = BorderStyle.FixedSingle;
            picProduct.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void LoadCategories()
        {
            cboCategory.DataSource = DatabaseHelper.ExecuteQuery("SELECT CategoryID, CategoryName FROM Categories");
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryID";
        }

        private void LoadData()
        {
            // Initial load: all products via SP with no filters
            SearchProducts(null, null, null, null, null);
        }

        private void SearchProducts(int? productId, string keyword, int? categoryId, decimal? minPrice, decimal? maxPrice)
        {
            try
            {
                var parameters = new System.Collections.Generic.List<SqlParameter>
                {
                    new SqlParameter("@Keyword", (object)keyword ?? DBNull.Value),
                    new SqlParameter("@CategoryID", (object)categoryId ?? DBNull.Value),
                    new SqlParameter("@ProductID", (object)productId ?? DBNull.Value),
                    new SqlParameter("@MinPrice", (object)minPrice ?? DBNull.Value),
                    new SqlParameter("@MaxPrice", (object)maxPrice ?? DBNull.Value)
                };
                string sql = @"EXEC dbo.usp_SearchProducts @Keyword, @CategoryID, @ProductID, @MinPrice, @MaxPrice";
                dgvProducts.DataSource = DatabaseHelper.ExecuteQuery(sql, parameters.ToArray());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowImage(string path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path))
                {
                    picProduct.Image = null;
                    return;
                }
                string full = path;
                if (!Path.IsPathRooted(path))
                    full = Path.Combine(Application.StartupPath, path.TrimStart('/', '\\'));
                if (!File.Exists(full) && File.Exists(path))
                    full = path;
                if (File.Exists(full))
                {
                    using (var fs = new FileStream(full, FileMode.Open, FileAccess.Read))
                    {
                        picProduct.Image = Image.FromStream(fs);
                    }
                }
                else
                    picProduct.Image = null;
            }
            catch { picProduct.Image = null; }
        }

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "Image files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All files|*.*";
                dlg.Title = "Select product image";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    string ext = Path.GetExtension(dlg.FileName);
                    string fileName = "prod_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ext;
                    string dest = Path.Combine(imagesFolder, fileName);
                    File.Copy(dlg.FileName, dest, true);
                    string relative = Path.Combine("Images", fileName);
                    txtImagePath.Text = relative;
                    ShowImage(dest);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cannot copy image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int? productId = null;
            string idText = txtProductID.Text.Trim();
            if (!string.IsNullOrEmpty(idText))
            {
                if (!int.TryParse(idText, out int pid) || pid <= 0)
                {
                    MessageBox.Show("Invalid product ID", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                productId = pid;
            }

            decimal? minPrice = null, maxPrice = null;
            if (numMinPrice.Value > 0) minPrice = numMinPrice.Value;
            if (numMaxPrice.Value > 0) maxPrice = numMaxPrice.Value;

            if (minPrice.HasValue && maxPrice.HasValue && minPrice.Value > maxPrice.Value)
            {
                MessageBox.Show("Min price cannot be greater than Max price.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string keyword = txtSearch.Text.Trim();
            if (keyword == "") keyword = null;

            int? categoryId = null;
            // Optional: could filter by selected category in cbo if desired; leave null for name/ID/price search

            SearchProducts(productId, keyword, categoryId, minPrice, maxPrice);
        }

        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            txtImagePath.Clear();
            picProduct.Image = null;
            if (selectedProductId.HasValue)
            {
                try
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE Products SET ImagePath = NULL WHERE ProductID = @id",
                        new SqlParameter("@id", selectedProductId.Value));
                    MessageBox.Show("Image removed.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Please enter product name!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    @"INSERT INTO Products(CategoryID,ProductName,UnitPrice,CostPrice,StockQuantity,ImagePath)
                      VALUES(@cat,@name,@price,@cost,@stock,@img)",
                    new SqlParameter("@cat", cboCategory.SelectedValue),
                    new SqlParameter("@name", txtProductName.Text.Trim()),
                    new SqlParameter("@price", numUnitPrice.Value),
                    new SqlParameter("@cost", numCostPrice.Value),
                    new SqlParameter("@stock", numStock.Value),
                    new SqlParameter("@img", txtImagePath.Text.Trim()));
                MessageBox.Show("Added successfully!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProductId == null && dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Please select a product from the list first!", "Notice",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Please enter product name!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = selectedProductId ?? Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductID"].Value);
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    @"UPDATE Products SET CategoryID=@cat, ProductName=@name, UnitPrice=@price,
                          CostPrice=@cost, StockQuantity=@stock, ImagePath=@img WHERE ProductID=@id",
                    new SqlParameter("@cat", cboCategory.SelectedValue),
                    new SqlParameter("@name", txtProductName.Text.Trim()),
                    new SqlParameter("@price", numUnitPrice.Value),
                    new SqlParameter("@cost", numCostPrice.Value),
                    new SqlParameter("@stock", numStock.Value),
                    new SqlParameter("@img", txtImagePath.Text.Trim()),
                    new SqlParameter("@id", id));
                MessageBox.Show("Product updated successfully!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductId == null && dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Please select a product from the list first!", "Notice",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string name = txtProductName.Text.Trim();
            if (string.IsNullOrEmpty(name) && dgvProducts.CurrentRow != null)
            {
                object n = dgvProducts.CurrentRow.Cells["ProductName"].Value;
                name = n != null ? n.ToString() : "this product";
            }

            if (MessageBox.Show("Are you sure you want to delete '" + name + "'?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int id = selectedProductId ?? Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductID"].Value);
            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Products WHERE ProductID=@id", new SqlParameter("@id", id));
                MessageBox.Show("Product deleted successfully!", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadData();
            }
            catch (Exception ex)
            {
                try
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE Products SET Status=0 WHERE ProductID=@id", new SqlParameter("@id", id));
                    MessageBox.Show("Product is used in orders, so it was deactivated instead of deleted.",
                        "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadData();
                }
                catch
                {
                    MessageBox.Show("Cannot delete: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            selectedProductId = null;
            txtProductName.Clear();
            txtImagePath.Clear();
            numUnitPrice.Value = 0;
            numCostPrice.Value = 0;
            numStock.Value = 0;
            picProduct.Image = null;
            if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;
            dgvProducts.ClearSelection();
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) txtProductName.Focus();
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvProducts.Rows[e.RowIndex];
            selectedProductId = Convert.ToInt32(r.Cells["ProductID"].Value);
            txtProductName.Text = r.Cells["ProductName"].Value.ToString();
            numUnitPrice.Value = Convert.ToDecimal(r.Cells["UnitPrice"].Value);
            numCostPrice.Value = Convert.ToDecimal(r.Cells["CostPrice"].Value);
            numStock.Value = Convert.ToInt32(r.Cells["StockQuantity"].Value);
            object imgObj = r.Cells["ImagePath"].Value;
            string img = imgObj != null && imgObj != DBNull.Value ? imgObj.ToString() : "";
            txtImagePath.Text = img;
            ShowImage(img);
            string catName = r.Cells["CategoryName"].Value != null ? r.Cells["CategoryName"].Value.ToString() : "";
            if (!string.IsNullOrEmpty(catName))
            {
                for (int i = 0; i < cboCategory.Items.Count; i++)
                {
                    var row = ((DataRowView)cboCategory.Items[i]).Row;
                    if (row["CategoryName"].ToString() == catName)
                    {
                        cboCategory.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void btnImportExcel_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "Excel / CSV|*.xlsx;*.xls;*.csv|CSV files|*.csv|Excel files|*.xlsx;*.xls";
                dlg.Title = "Import products from Excel or CSV";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                string path = dlg.FileName;
                string ext = Path.GetExtension(path).ToLowerInvariant();
                try
                {
                    DataTable table;
                    if (ext == ".csv")
                        table = ReadCsv(path);
                    else
                        table = ReadExcel(path);

                    if (table == null || table.Rows.Count == 0)
                    {
                        MessageBox.Show("No data found in file.", "Import", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int ok = 0, fail = 0;
                    var errors = new StringBuilder();
                    foreach (DataRow row in table.Rows)
                    {
                        try
                        {
                            string name = GetCol(row, "ProductName", "Name", "TenSP");
                            if (string.IsNullOrWhiteSpace(name)) { fail++; continue; }

                            string catName = GetCol(row, "CategoryName", "Category", "DanhMuc");
                            decimal price = ParseDec(GetCol(row, "UnitPrice", "Price", "GiaBan"), 0);
                            decimal cost = ParseDec(GetCol(row, "CostPrice", "Cost", "GiaVon"), 0);
                            int stock = (int)ParseDec(GetCol(row, "StockQuantity", "Stock", "TonKho"), 0);
                            string img = GetCol(row, "ImagePath", "Image", "HinhAnh");

                            if (price <= 0) { fail++; errors.AppendLine(name + ": invalid price"); continue; }
                            if (cost < 0) cost = 0;
                            if (cost > price) cost = price;

                            int catId = ResolveCategoryId(catName);
                            object exists = DatabaseHelper.ExecuteScalar(
                                "SELECT COUNT(*) FROM Products WHERE ProductName=@n",
                                new SqlParameter("@n", name.Trim()));
                            if (Convert.ToInt32(exists) > 0)
                            {
                                DatabaseHelper.ExecuteNonQuery(
                                    @"UPDATE Products SET CategoryID=@cat, UnitPrice=@price, CostPrice=@cost,
                                          StockQuantity=@stock, ImagePath=@img WHERE ProductName=@name",
                                    new SqlParameter("@cat", catId),
                                    new SqlParameter("@price", price),
                                    new SqlParameter("@cost", cost),
                                    new SqlParameter("@stock", stock),
                                    new SqlParameter("@img", img ?? ""),
                                    new SqlParameter("@name", name.Trim()));
                            }
                            else
                            {
                                DatabaseHelper.ExecuteNonQuery(
                                    @"INSERT INTO Products(CategoryID,ProductName,UnitPrice,CostPrice,StockQuantity,ImagePath)
                                      VALUES(@cat,@name,@price,@cost,@stock,@img)",
                                    new SqlParameter("@cat", catId),
                                    new SqlParameter("@name", name.Trim()),
                                    new SqlParameter("@price", price),
                                    new SqlParameter("@cost", cost),
                                    new SqlParameter("@stock", stock),
                                    new SqlParameter("@img", img ?? ""));
                            }
                            ok++;
                        }
                        catch (Exception exRow)
                        {
                            fail++;
                            errors.AppendLine(exRow.Message);
                        }
                    }
                    string msg = "Import done.\nSuccess: " + ok + "\nFailed: " + fail;
                    if (errors.Length > 0)
                        msg += "\n\n" + errors.ToString().Substring(0, Math.Min(500, errors.Length));
                    MessageBox.Show(msg, "Import Excel", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Import error: " + ex.Message +
                        "\n\nTip: For .xlsx install Microsoft Access Database Engine, or save as CSV.\n" +
                        "CSV columns: ProductName, CategoryName, UnitPrice, CostPrice, StockQuantity, ImagePath",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string GetCol(DataRow row, params string[] names)
        {
            foreach (string n in names)
            {
                foreach (DataColumn c in row.Table.Columns)
                {
                    if (string.Equals(c.ColumnName.Trim(), n, StringComparison.OrdinalIgnoreCase))
                    {
                        object v = row[c];
                        return v != null && v != DBNull.Value ? v.ToString().Trim() : "";
                    }
                }
            }
            return "";
        }

        private static decimal ParseDec(string s, decimal def)
        {
            if (string.IsNullOrWhiteSpace(s)) return def;
            s = s.Replace(",", "").Replace(" ", "");
            decimal v;
            return decimal.TryParse(s, out v) ? v : def;
        }

        private int ResolveCategoryId(string catName)
        {
            if (!string.IsNullOrWhiteSpace(catName))
            {
                object id = DatabaseHelper.ExecuteScalar(
                    "SELECT CategoryID FROM Categories WHERE CategoryName=@n",
                    new SqlParameter("@n", catName.Trim()));
                if (id != null && id != DBNull.Value) return Convert.ToInt32(id);
            }
            object first = DatabaseHelper.ExecuteScalar("SELECT TOP 1 CategoryID FROM Categories ORDER BY CategoryID");
            return first != null ? Convert.ToInt32(first) : 1;
        }

        private DataTable ReadCsv(string path)
        {
            var dt = new DataTable();
            using (var sr = new StreamReader(path, Encoding.UTF8, true))
            {
                string header = sr.ReadLine();
                if (header == null) return dt;
                char sep = header.Contains(";") && !header.Contains(",") ? ';' : ',';
                var cols = SplitCsvLine(header, sep);
                foreach (var c in cols) dt.Columns.Add(c.Trim().Trim('"'));
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var vals = SplitCsvLine(line, sep);
                    var row = dt.NewRow();
                    for (int i = 0; i < Math.Min(vals.Count, dt.Columns.Count); i++)
                        row[i] = vals[i].Trim().Trim('"');
                    dt.Rows.Add(row);
                }
            }
            return dt;
        }

        private static System.Collections.Generic.List<string> SplitCsvLine(string line, char sep)
        {
            var list = new System.Collections.Generic.List<string>();
            var sb = new StringBuilder();
            bool inQ = false;
            foreach (char ch in line)
            {
                if (ch == '"') { inQ = !inQ; continue; }
                if (ch == sep && !inQ) { list.Add(sb.ToString()); sb.Clear(); continue; }
                sb.Append(ch);
            }
            list.Add(sb.ToString());
            return list;
        }

        private DataTable ReadExcel(string path)
        {
            string[] providers = {
                "Microsoft.ACE.OLEDB.16.0",
                "Microsoft.ACE.OLEDB.12.0",
                "Microsoft.Jet.OLEDB.4.0"
            };
            Exception last = null;
            foreach (var prov in providers)
            {
                try
                {
                    string ext = Path.GetExtension(path).ToLowerInvariant();
                    string props = ext == ".xls"
                        ? "Excel 8.0;HDR=YES;IMEX=1"
                        : "Excel 12.0 Xml;HDR=YES;IMEX=1";
                    string connStr = "Provider=" + prov + ";Data Source=" + path + ";Extended Properties=\"" + props + "\"";
                    using (var conn = new OleDbConnection(connStr))
                    {
                        conn.Open();
                        var schema = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                        string sheet = schema.Rows[0]["TABLE_NAME"].ToString();
                        var adapter = new OleDbDataAdapter("SELECT * FROM [" + sheet + "]", conn);
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
                catch (Exception ex) { last = ex; }
            }
            throw new Exception("Cannot read Excel. Install Access Database Engine or save as CSV.\n" +
                (last != null ? last.Message : ""));
        }
    }
}
