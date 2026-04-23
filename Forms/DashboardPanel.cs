using ClinicManagementSystem.Database;
using ClinicManagementSystem.Helpers;

namespace ClinicManagementSystem.Forms
{
    public class DashboardPanel : UserControl
    {
        private Label lblPatients, lblTodayAppt, lblPendingBills, lblCompletedToday;
        private DataGridView gridToday, gridRecent;
        private System.Windows.Forms.Timer refreshTimer;

        public DashboardPanel()
        {
            BuildUI();
            LoadData();
            refreshTimer = new System.Windows.Forms.Timer { Interval = 60000 };
            refreshTimer.Tick += (s, e) => LoadData();
            refreshTimer.Start();
        }

        private void BuildUI()
        {
            Dock = DockStyle.Fill;
            BackColor = UIHelper.ContentBg;
            Padding = new Padding(20);

            // Header
            var header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = UIHelper.ContentBg };
            var lblWelcome = new Label
            {
                Text = "Dashboard",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = UIHelper.SidebarColor,
                AutoSize = true,
                Location = new Point(0, 10)
            };
            var lblDate = new Label
            {
                Text = DateTime.Now.ToString("dddd, dd MMMM yyyy"),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(0, 42)
            };
            header.Controls.AddRange(new Control[] { lblWelcome, lblDate });

            // Stats cards row
            var statsPanel = new Panel { Dock = DockStyle.Top, Height = 115, BackColor = UIHelper.ContentBg, Padding = new Padding(0, 5, 0, 5) };
            lblPatients = new Label { Text = "0", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = UIHelper.TextDark, AutoSize = true };
            lblTodayAppt = new Label { Text = "0", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = UIHelper.TextDark, AutoSize = true };
            lblPendingBills = new Label { Text = "0", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = UIHelper.TextDark, AutoSize = true };
            lblCompletedToday = new Label { Text = "0", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = UIHelper.TextDark, AutoSize = true };

            var cardsFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            cardsFlow.Controls.Add(MakeStatCard("Total Patients", lblPatients, UIHelper.AccentBlue));
            cardsFlow.Controls.Add(MakeStatCard("Today's Appointments", lblTodayAppt, UIHelper.AccentGreen));
            cardsFlow.Controls.Add(MakeStatCard("Pending Bills", lblPendingBills, UIHelper.AccentOrange));
            cardsFlow.Controls.Add(MakeStatCard("Completed Today", lblCompletedToday, Color.FromArgb(0, 150, 136)));
            statsPanel.Controls.Add(cardsFlow);

            // Two grids
            var gridRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 10, 0, 0)
            };
            gridRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            gridRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));

            gridToday = UIHelper.CreateStyledGrid();
            gridRecent = UIHelper.CreateStyledGrid();

            var card1 = MakeGridCard("Today's Appointments", gridToday);
            var card2 = MakeGridCard("Recent Patients", gridRecent);
            gridRow.Controls.Add(card1, 0, 0);
            gridRow.Controls.Add(card2, 1, 0);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = UIHelper.ContentBg };
            Controls.AddRange(new Control[] { gridRow, spacer, statsPanel, header });
        }

        private static Panel MakeStatCard(string title, Label valueLabel, Color accent)
        {
            var card = new Panel
            {
                Size = new Size(195, 100),
                BackColor = Color.White,
                Margin = new Padding(0, 0, 15, 0)
            };
            var bar = new Panel { Size = new Size(5, 100), Location = new Point(0, 0), BackColor = accent };
            var lbl = new Label { Text = title, Font = new Font("Segoe UI", 8), ForeColor = Color.Gray, Location = new Point(16, 18), AutoSize = true };
            valueLabel.Location = new Point(14, 44);
            card.Controls.AddRange(new Control[] { bar, lbl, valueLabel });
            return card;
        }

        private static Panel MakeGridCard(string title, DataGridView grid)
        {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(5, 0, 5, 0) };
            var titleLabel = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = UIHelper.TextDark,
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                BackColor = Color.FromArgb(248, 250, 255)
            };
            card.Controls.Add(grid);
            card.Controls.Add(titleLabel);
            return card;
        }

        private void LoadData()
        {
            try
            {
                lblPatients.Text = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Patients")?.ToString() ?? "0";
                lblTodayAppt.Text = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Appointments WHERE AppointmentDate = CAST(GETDATE() AS DATE)")?.ToString() ?? "0";
                lblPendingBills.Text = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Billing WHERE PaymentStatus='Pending'")?.ToString() ?? "0";
                lblCompletedToday.Text = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Appointments WHERE AppointmentDate=CAST(GETDATE() AS DATE) AND Status='Completed'")?.ToString() ?? "0";

                var todayAppts = DatabaseHelper.ExecuteQuery(
                    @"SELECT p.FullName AS Patient,
                             d.FullName AS Doctor,
                             CONVERT(varchar, a.AppointmentTime, 108) AS Time,
                             a.Status
                      FROM Appointments a
                      JOIN Patients p ON a.PatientID = p.PatientID
                      JOIN Doctors  d ON a.DoctorID  = d.DoctorID
                      WHERE a.AppointmentDate = CAST(GETDATE() AS DATE)
                      ORDER BY a.AppointmentTime");
                gridToday.DataSource = todayAppts;

                var recentPatients = DatabaseHelper.ExecuteQuery(
                    @"SELECT TOP 15 FullName AS Name, Phone,
                             Gender, BloodType AS Blood,
                             CONVERT(varchar, CreatedAt, 103) AS Registered
                      FROM Patients ORDER BY CreatedAt DESC");
                gridRecent.DataSource = recentPatients;
            }
            catch { }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) refreshTimer?.Dispose();
            base.Dispose(disposing);
        }
    }
}
