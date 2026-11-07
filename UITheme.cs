using System.Drawing;
using System.Windows.Forms;

namespace ASM
{
    /// <summary>
    /// Shared modern UI theme for Milk Tea Store - Soft cream / milk-tea palette
    /// </summary>
    public static class UITheme
    {
        public static readonly Color BgMain = Color.FromArgb(255, 248, 240);
        public static readonly Color BgPanel = Color.FromArgb(255, 255, 255);
        public static readonly Color Primary = Color.FromArgb(194, 124, 91);
        public static readonly Color PrimaryDark = Color.FromArgb(160, 95, 65);
        public static readonly Color Accent = Color.FromArgb(232, 180, 160);
        public static readonly Color Success = Color.FromArgb(123, 160, 91);
        public static readonly Color Danger = Color.FromArgb(200, 90, 90);
        public static readonly Color Warning = Color.FromArgb(220, 170, 80);
        public static readonly Color TextPrimary = Color.FromArgb(55, 45, 40);
        public static readonly Color TextSecondary = Color.FromArgb(120, 110, 100);
        public static readonly Color Border = Color.FromArgb(230, 220, 210);
        public static readonly Color GridHeader = Color.FromArgb(194, 124, 91);
        public static readonly Color GridAltRow = Color.FromArgb(255, 250, 245);

        public static readonly Font FontTitle = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font FontHeader = new Font("Segoe UI", 12F, FontStyle.Bold);
        public static readonly Font FontNormal = new Font("Segoe UI", 10F);
        public static readonly Font FontSmall = new Font("Segoe UI", 9F);

        public static void ApplyForm(Form form)
        {
            form.BackColor = BgMain;
            form.Font = FontNormal;
            form.ForeColor = TextPrimary;
        }

        public static void StylePrimaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Primary;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.MouseOverBackColor = PrimaryDark;
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(140, 80, 55);
        }

        public static void StyleSecondaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Primary;
            btn.BackColor = Color.White;
            btn.ForeColor = Primary;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.MouseOverBackColor = Accent;
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 170, 150);
        }

        public static void StyleDangerButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Danger;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(170, 70, 70);
        }

        public static void StyleSuccessButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Success;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(100, 140, 70);
        }

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.GridColor = Border;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 32;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = GridHeader;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgv.ColumnHeadersHeight = 40;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.Font = FontNormal;
            dgv.DefaultCellStyle.SelectionBackColor = Accent;
            dgv.DefaultCellStyle.SelectionForeColor = TextPrimary;
            dgv.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = GridAltRow;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Accent;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextPrimary;
        }

        public static void StyleTextBox(TextBox txt)
        {
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor = Color.White;
            txt.Font = FontNormal;
            txt.ForeColor = TextPrimary;
        }

        public static void StyleComboBox(ComboBox cbo)
        {
            cbo.FlatStyle = FlatStyle.Flat;
            cbo.BackColor = Color.White;
            cbo.Font = FontNormal;
            cbo.ForeColor = TextPrimary;
        }

        public static void StyleNumericUpDown(NumericUpDown num)
        {
            num.BorderStyle = BorderStyle.FixedSingle;
            num.BackColor = Color.White;
            num.Font = FontNormal;
            num.ForeColor = TextPrimary;
        }
    }
}
