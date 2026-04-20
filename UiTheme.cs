using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace gym_mangment_system
{
    internal static class UiTheme
    {
        public static readonly Color AppBackground = Color.FromArgb(244, 247, 251);
        public static readonly Color Surface = Color.White;
        public static readonly Color MutedSurface = Color.FromArgb(237, 242, 247);
        public static readonly Color SidebarSurface = Color.FromArgb(15, 23, 42);
        public static readonly Color Accent = Color.FromArgb(37, 99, 235);
        public static readonly Color AccentSoft = Color.FromArgb(219, 234, 254);
        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);
        public static readonly Color TextSecondary = Color.FromArgb(100, 116, 139);
        public static readonly Color Border = Color.FromArgb(226, 232, 240);
        public static readonly Color Success = Color.FromArgb(22, 163, 74);
        public static readonly Color Warning = Color.FromArgb(217, 119, 6);
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);

        public static void ApplyFormStyle(Form form)
        {
            form.BackColor = AppBackground;
            form.ForeColor = TextPrimary;
            form.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            EnableDoubleBuffering(form);
        }

        public static void StyleCard(Panel panel, int padding = 20, bool muted = false)
        {
            panel.BackColor = muted ? MutedSurface : Surface;
            panel.Padding = new Padding(padding);
            panel.Paint += DrawCardBorder;
            EnableDoubleBuffering(panel);
        }

        public static void StylePrimaryButton(Button button)
        {
            button.BackColor = Accent;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            button.Cursor = Cursors.Hand;
            button.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
            button.UseVisualStyleBackColor = false;
        }

        public static void StyleSecondaryButton(Button button)
        {
            button.BackColor = Surface;
            button.ForeColor = TextPrimary;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Border;
            button.FlatAppearance.MouseOverBackColor = MutedSurface;
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            button.Cursor = Cursors.Hand;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            button.UseVisualStyleBackColor = false;
        }

        public static void StyleNavButton(Button button, bool active = false)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 41, 59);
            button.Cursor = Cursors.Hand;
            button.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
            button.TextAlign = ContentAlignment.MiddleRight;
            button.Padding = new Padding(18, 0, 18, 0);
            button.ForeColor = active ? Color.White : Color.FromArgb(203, 213, 225);
            button.BackColor = active ? Color.FromArgb(30, 41, 59) : SidebarSurface;
            button.UseVisualStyleBackColor = false;
        }

        public static void StyleTextBox(TextBox textBox)
        {
            textBox.BackColor = Surface;
            textBox.ForeColor = TextPrimary;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        }

        public static void StyleComboBox(ComboBox comboBox)
        {
            comboBox.BackColor = Surface;
            comboBox.ForeColor = TextPrimary;
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        }

        public static void StyleListBox(ListBox listBox)
        {
            listBox.BackColor = Surface;
            listBox.ForeColor = TextPrimary;
            listBox.BorderStyle = BorderStyle.None;
            listBox.DrawMode = DrawMode.OwnerDrawFixed;
            listBox.ItemHeight = 34;
            listBox.DrawItem += DrawListItem;
            EnableDoubleBuffering(listBox);
        }

        public static void StyleDataGrid(DataGridView grid)
        {
            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextPrimary;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            grid.ColumnHeadersHeight = 48;
            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = TextPrimary;
            grid.DefaultCellStyle.SelectionBackColor = AccentSoft;
            grid.DefaultCellStyle.SelectionForeColor = TextPrimary;
            grid.DefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            grid.GridColor = Border;
            grid.RowTemplate.Height = 44;
            EnableDoubleBuffering(grid);
        }

        public static void StyleMetricValue(Label label, Color color)
        {
            label.ForeColor = color;
            label.Font = new Font("Segoe UI", 21F, FontStyle.Bold, GraphicsUnit.Point);
        }

        private static void DrawCardBorder(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel == null)
            {
                return;
            }

            using (Pen pen = new Pen(Border))
            {
                Rectangle rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                e.Graphics.DrawRectangle(pen, rect);
            }
        }

        private static void DrawListItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
            {
                return;
            }

            ListBox listBox = sender as ListBox;
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color background = selected ? AccentSoft : Surface;
            Color foreground = TextPrimary;

            using (SolidBrush backgroundBrush = new SolidBrush(background))
            using (SolidBrush foregroundBrush = new SolidBrush(foreground))
            {
                e.Graphics.FillRectangle(backgroundBrush, e.Bounds);
                Rectangle textBounds = new Rectangle(e.Bounds.X + 14, e.Bounds.Y + 7, e.Bounds.Width - 28, e.Bounds.Height - 14);
                TextRenderer.DrawText(e.Graphics, listBox.Items[e.Index].ToString(), listBox.Font, textBounds, foreground, TextFormatFlags.RightToLeft | TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }

            using (Pen dividerPen = new Pen(Border))
            {
                e.Graphics.DrawLine(dividerPen, e.Bounds.Left + 12, e.Bounds.Bottom - 1, e.Bounds.Right - 12, e.Bounds.Bottom - 1);
            }
        }

        private static void EnableDoubleBuffering(Control control)
        {
            PropertyInfo property = typeof(Control).GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance);
            if (property != null)
            {
                property.SetValue(control, true, null);
            }
        }
    }
}
