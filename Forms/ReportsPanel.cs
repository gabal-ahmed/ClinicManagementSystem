using ClinicManagementSystem.Database;
using ClinicManagementSystem.Helpers;
using Microsoft.Data.SqlClient;

namespace ClinicManagementSystem.Forms
{
    public class ReportsPanel : UserControl
    {
        private DataGridView gridRevenue, gridDoctors, gridPatients;
        private Label lblTotalRevenue, lblPendingAmount, lblPaidCount, lblPendingCount;
        private DateTimePicker dtpFrom, dtpTo;
        private Button btnFilter;

        public ReportsPanel()
        {
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            Dock = DockStyle.Fill;
            BackColor = UIHelper.ContentBg;
            Padding = new Padding(20);

            var header = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = UIHelper.ContentBg };
            header.Controls.Add(new Label
            {
                Text = "Reports & Analytics",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = UIHelper.SidebarColor,
                AutoSize = true,
                Padding = new Padding(0, 10, 0, 0)
            });

            // Date filter bar
            var filterBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.White,
                Padding = new Padding(10, 8, 10, 8)
            };
            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            flow.Controls.Add(new Label { Text = "From:", AutoSize = true, Font = new Font("Segoe UI", 9), Padding = new Padding(0, 8, 5, 0) });
            dtpFrom = new DateTimePicker { Width = 130, Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 10), Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1) };
            flow.Controls.Add(dtpFrom);
            flow.Controls.Add(new Label { Text = "  To:", AutoSize = true, Font = new Font("Segoe UI", 9), Padding = new Padding(0, 8, 5, 0) });
            dtpTo = new DateTimePicker { Width = 130, Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 10), Value = DateTime.Today };
            flow.Controls.Add(dtpTo);
            btnFilter = UIHelper.CreateActionButton("Apply Filter", UIHelper.SidebarColor);
            btnFilter.Click += (s, e) => LoadData();
            flow.Controls.Add(btnFilter);
            filterBar.Controls.Add(flow);

            // Summary cards row
            var cardsPanel = new Panel { Dock = DockStyle.Top, Height = 120, BackColor = UIHelper.ContentBg, Padding = new Padding(0, 10, 0, 10) };
            var cardFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };

            lblTotalRevenue = new Label { Text = "EGP 0.00", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = UIHelper.TextDark, AutoSize = true };
            lblPendingAmount = new Label { Text = "EGP 0.00", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = UIHelper.TextDark, AutoSize = true };
            lblPaidCount = new Label { Text = "0", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = UIHelper.TextDark, AutoSize = true };
            lblPendingCount = new Label { Text = "0", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = UIHelper.TextDark, AutoSize = true };

            cardFlow.Controls.Add(MakeCard("Total Revenue", lblTotalRevenue, UIHelper.AccentGreen));
            cardFlow.Controls.Add(MakeCard("Pending Amount", lblPendingAmount, UIHelper.AccentOrange));
            cardFlow.Controls.Add(MakeCard("Paid Bills", lblPaidCount, UIHelper.AccentBlue));
            cardFlow.Controls.Add(MakeCard("Pending Bills", lblPendingCount, UIHelper.AccentRed));
            cardsPanel.Controls.Add(cardFlow);

            // Two grids side by side
            var gridRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 10, 0, 0)
            };
            gridRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            gridRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            var card1 = MakeGridCard("Revenue by Doctor", out gridDoctors);
            var card2 = MakeGridCard("Top Patients by Visits", out gridPatients);
            gridRow.Controls.Add(card1, 0, 0);
            gridRow.Controls.Add(card2, 1, 0);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 5, BackColor = UIHelper.ContentBg };
            Controls.AddRange(new Control[] { gridRow, cardsPanel, filterBar, spacer, header });
        }

        private static Panel MakeCard(string title, Label valueLabel, Color accent)
        {
            var card = new Panel
            {
                Size = new Size(210, 90),
                BackColor = Color.White,
                Margin = new Padding(0, 0, 15, 0)
            };
            var bar = new Panel { Size = new Size(6, 90), Location = new Point(0, 0), BackColor = accent };
            var lbl = new Label { Text = title, Font = new Font("Segoe UI", 8), ForeColor = Color.Gray, Location = new Point(18, 18), AutoSize = true };
            valueLabel.Location = new Point(16, 42);
            card.Controls.AddRange(new Control[] { bar, lbl, valueLabel });
            return card;
        }

        private static Panel MakeGridCard(string title, out DataGridView grid)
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
            grid = UIHelper.CreateStyledGrid();
            card.Controls.Add(grid);
            card.Controls.Add(titleLabel);
            return card;
        }

        private void LoadData()
        {
            try
            {
                var from = dtpFrom.Value.Date;
                var to = dtpTo.Value.Date.AddDays(1);

                var summary = DatabaseHelper.ExecuteQuery(
                    @"SELECT
                        SUM(CASE WHEN PaymentStatus='Paid' THEN Amount ELSE 0 END) AS TotalRevenue,
                        SUM(CASE WHEN PaymentStatus='Pending' THEN Amount ELSE 0 END) AS PendingAmount,
                        COUNT(CASE WHEN PaymentStatus='Paid' THEN 1 END) AS PaidCount,
                        COUNT(CASE WHEN PaymentStatus='Pending' THEN 1 END) AS PendingCount
                      FROM Billing WHERE BillDate >= @from AND BillDate < @to",
                    new SqlParameter("@from", from), new SqlParameter("@to", to));

                if (summary.Rows.Count > 0)
                {
                    var r = summary.Rows[0];
                    lblTotalRevenue.Text = $"EGP {(r["TotalRevenue"] == DBNull.Value ? 0 : Convert.ToDecimal(r["TotalRevenue"])):N2}";
                    lblPendingAmount.Text = $"EGP {(r["PendingAmount"] == DBNull.Value ? 0 : Convert.ToDecimal(r["PendingAmount"])):N2}";
                    lblPaidCount.Text = r["PaidCount"].ToString() ?? "0";
                    lblPendingCount.Text = r["PendingCount"].ToString() ?? "0";
                }

                var doctorRevenue = DatabaseHelper.ExecuteQuery(
                    @"SELECT d.FullName AS Doctor, d.Specialty,
                             COUNT(b.BillID) AS [Total Bills],
                             SUM(CASE WHEN b.PaymentStatus='Paid' THEN b.Amount ELSE 0 END) AS [Revenue (EGP)]
                      FROM Doctors d
                      LEFT JOIN Appointments a ON d.DoctorID = a.DoctorID
                      LEFT JOIN Billing b ON a.AppointmentID = b.AppointmentID AND b.BillDate >= @from AND b.BillDate < @to
                      GROUP BY d.FullName, d.Specialty
                      ORDER BY [Revenue (EGP)] DESC",
                    new SqlParameter("@from", from), new SqlParameter("@to", to));
                gridDoctors.DataSource = doctorRevenue;

                var topPatients = DatabaseHelper.ExecuteQuery(
                    @"SELECT pt.FullName AS Patient,
                             COUNT(DISTINCT a.AppointmentID) AS [Total Visits],
                             SUM(ISNULL(b.Amount, 0)) AS [Total Billed (EGP)]
                      FROM Patients pt
                      LEFT JOIN Appointments a ON pt.PatientID = a.PatientID AND a.AppointmentDate >= @from AND a.AppointmentDate < @to
                      LEFT JOIN Billing b ON pt.PatientID = b.PatientID AND b.BillDate >= @from AND b.BillDate < @to
                      GROUP BY pt.FullName
                      ORDER BY [Total Visits] DESC",
                    new SqlParameter("@from", from), new SqlParameter("@to", to));
                gridPatients.DataSource = topPatients;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading reports: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
