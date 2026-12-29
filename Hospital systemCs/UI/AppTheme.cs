using System.Drawing;
using System.Windows.Forms;

namespace Hospital_systemCs.UI
{
    /// <summary>
    /// Centralized design system following the 60-30-10 color distribution,
    /// semantic color tokens, WCAG AA contrast, and consistent RTL WinForms styling.
    /// </summary>
    public static class AppTheme
    {
        // 60% Dominant Surfaces
        public static readonly Color SurfaceBackground = Color.FromArgb(244, 246, 249);
        public static readonly Color CardSurface = Color.White;
        public static readonly Color InputReadOnly = Color.FromArgb(238, 242, 246);

        // 30% Brand & Structural
        public static readonly Color HeaderPrimary = Color.FromArgb(15, 76, 92);
        public static readonly Color HeaderSubtitle = Color.FromArgb(207, 232, 238);
        public static readonly Color BorderSubtle = Color.FromArgb(208, 215, 222);
        public static readonly Color TextPrimary = Color.FromArgb(22, 32, 42);
        public static readonly Color TextMuted = Color.FromArgb(87, 96, 106);

        // 10% Accent & Semantic Tokens
        public static readonly Color AccentPrimary = Color.FromArgb(23, 107, 91);
        public static readonly Color AccentHover = Color.FromArgb(17, 84, 71);
        public static readonly Color Success = Color.FromArgb(21, 115, 71);
        public static readonly Color Danger = Color.FromArgb(180, 35, 24);
        public static readonly Color DangerHover = Color.FromArgb(254, 228, 226);
        public static readonly Color Warning = Color.FromArgb(181, 71, 8);
        public static readonly Color GridAlternate = Color.FromArgb(248, 250, 252);
        public static readonly Color GridSelection = Color.FromArgb(214, 240, 234);

        // Standardized Typography
        public static readonly Font TitleFont = new Font("Tahoma", 14.5F, FontStyle.Bold);
        public static readonly Font SubtitleFont = new Font("Tahoma", 9.5F, FontStyle.Regular);
        public static readonly Font SectionFont = new Font("Tahoma", 10.5F, FontStyle.Bold);
        public static readonly Font BodyFont = new Font("Tahoma", 9.5F, FontStyle.Regular);
        public static readonly Font LabelBoldFont = new Font("Tahoma", 9.5F, FontStyle.Bold);
        public static readonly Font ButtonFont = new Font("Tahoma", 9.5F, FontStyle.Bold);
        public static readonly Font KpiFont = new Font("Tahoma", 24F, FontStyle.Bold);

        public static void ConfigureForm(Form form, string title, int width, int height, int minWidth, int minHeight, bool centerParent = true)
        {
            form.Text = title;
            form.RightToLeft = RightToLeft.Yes;
            form.RightToLeftLayout = true;
            form.BackColor = SurfaceBackground;
            form.ForeColor = TextPrimary;
            form.Font = BodyFont;
            form.ClientSize = new Size(width, height);
            form.MinimumSize = new Size(minWidth, minHeight);
            form.StartPosition = centerParent ? FormStartPosition.CenterParent : FormStartPosition.CenterScreen;
        }

        public static Panel CreateHeaderBanner(string title, string subtitle = null)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Top,
                Height = string.IsNullOrWhiteSpace(subtitle) ? 58 : 74,
                BackColor = HeaderPrimary,
                Padding = new Padding(18, 10, 18, 10)
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = TitleFont,
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 32,
                TextAlign = ContentAlignment.MiddleCenter
            };
            panel.Controls.Add(lblTitle);

            if (!string.IsNullOrWhiteSpace(subtitle))
            {
                var lblSub = new Label
                {
                    Text = subtitle,
                    Font = SubtitleFont,
                    ForeColor = HeaderSubtitle,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                panel.Controls.Add(lblSub);
                lblSub.BringToFront();
            }

            return panel;
        }

        public static Panel CreateCardPanel(Padding? padding = null)
        {
            return new Panel
            {
                BackColor = CardSurface,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = padding ?? new Padding(12),
                Dock = DockStyle.Fill
            };
        }

        public static void StylePrimaryButton(Button btn, int minHeight = 40)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = AccentHover;
            btn.BackColor = AccentPrimary;
            btn.ForeColor = Color.White;
            btn.Font = ButtonFont;
            btn.Cursor = Cursors.Hand;
            btn.MinimumSize = new Size(90, minHeight);
            btn.UseVisualStyleBackColor = false;
        }

        public static void StyleSecondaryButton(Button btn, int minHeight = 40)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = BorderSubtle;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = InputReadOnly;
            btn.BackColor = CardSurface;
            btn.ForeColor = TextPrimary;
            btn.Font = ButtonFont;
            btn.Cursor = Cursors.Hand;
            btn.MinimumSize = new Size(90, minHeight);
            btn.UseVisualStyleBackColor = false;
        }

        public static void StyleDangerButton(Button btn, int minHeight = 40)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Danger;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = DangerHover;
            btn.BackColor = CardSurface;
            btn.ForeColor = Danger;
            btn.Font = ButtonFont;
            btn.Cursor = Cursors.Hand;
            btn.MinimumSize = new Size(90, minHeight);
            btn.UseVisualStyleBackColor = false;
        }

        public static void StyleTextBox(TextBox tb, bool readOnly = false)
        {
            tb.Font = BodyFont;
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.ReadOnly = readOnly;
            tb.BackColor = readOnly ? InputReadOnly : CardSurface;
            tb.ForeColor = TextPrimary;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoGenerateColumns = false;
            grid.EnableHeadersVisualStyles = false;
            grid.BackgroundColor = CardSurface;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = BorderSubtle;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 32;
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            grid.ColumnHeadersDefaultCellStyle.BackColor = HeaderPrimary;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = LabelBoldFont;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            grid.DefaultCellStyle.BackColor = CardSurface;
            grid.DefaultCellStyle.ForeColor = TextPrimary;
            grid.DefaultCellStyle.Font = BodyFont;
            grid.DefaultCellStyle.SelectionBackColor = GridSelection;
            grid.DefaultCellStyle.SelectionForeColor = TextPrimary;
            grid.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);

            grid.AlternatingRowsDefaultCellStyle.BackColor = GridAlternate;
            grid.RightToLeft = RightToLeft.Yes;
        }
    }
}
