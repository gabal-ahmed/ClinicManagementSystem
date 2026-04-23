namespace ClinicManagementSystem.Helpers
{
    public static class UIHelper
    {
        public static readonly Color SidebarColor      = Color.FromArgb(26, 42, 107);
        public static readonly Color SidebarHover      = Color.FromArgb(46, 64, 153);
        public static readonly Color ActiveBtn         = Color.FromArgb(65, 105, 225);
        public static readonly Color ContentBg         = Color.FromArgb(240, 244, 255);
        public static readonly Color AccentGreen       = Color.FromArgb(76, 175, 80);
        public static readonly Color AccentOrange      = Color.FromArgb(255, 152, 0);
        public static readonly Color AccentRed         = Color.FromArgb(244, 67, 54);
        public static readonly Color AccentBlue        = Color.FromArgb(33, 150, 243);
        public static readonly Color TextDark          = Color.FromArgb(44, 62, 80);

        public static Button CreateSidebarButton(string text)
        {
            var btn = new Button
            {
                Text = "  " + text,
                Dock = DockStyle.Top,
                Height = 52,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(200, 220, 255),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand,
                Padding = new Padding(15, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = SidebarHover;
            return btn;
        }

        public static Button CreateActionButton(string text, Color backColor)
        {
            var btn = new Button
            {
                Text = text,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Height = 38,
                AutoSize = true,
                MinimumSize = new Size(90, 38),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Padding = new Padding(12, 0, 12, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(backColor, 0.2f);
            return btn;
        }

        public static DataGridView CreateStyledGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9),
                GridColor = Color.FromArgb(220, 228, 245),
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = SidebarColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            grid.ColumnHeadersHeight = 42;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 255);
            grid.DefaultCellStyle.SelectionBackColor = ActiveBtn;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.Padding = new Padding(5, 0, 0, 0);
            grid.RowTemplate.Height = 36;
            return grid;
        }

        public static Panel CreateCard(string title, string value, Color accentColor, int x, int y)
        {
            var card = new Panel
            {
                Size = new Size(200, 100),
                Location = new Point(x, y),
                BackColor = Color.White,
                Padding = new Padding(0)
            };

            var accent = new Panel
            {
                Size = new Size(6, 100),
                Location = new Point(0, 0),
                BackColor = accentColor
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(120, 130, 150),
                Location = new Point(20, 22),
                AutoSize = true
            };

            var lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = TextDark,
                Location = new Point(18, 44),
                AutoSize = true
            };

            card.Controls.AddRange(new Control[] { accent, lblTitle, lblValue });
            return card;
        }

        public static Label MakeLabel(string text, int fontSize = 9, FontStyle style = FontStyle.Regular)
            => new Label
            {
                Text = text,
                Font = new Font("Segoe UI", fontSize, style),
                ForeColor = TextDark,
                AutoSize = true
            };

        public static TextBox MakeTextBox(int width = 250)
            => new TextBox
            {
                Width = width,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };

        public static ComboBox MakeComboBox(int width = 250)
            => new ComboBox
            {
                Width = width,
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
    }
}
