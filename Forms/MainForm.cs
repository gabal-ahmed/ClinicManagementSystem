using ClinicManagementSystem.Database;
using ClinicManagementSystem.Helpers;

namespace ClinicManagementSystem.Forms
{
    public class MainForm : Form
    {
        private Panel panelSidebar, panelContent, panelHeader;
        private Label lblPageTitle, lblDateTime;
        private Button btnDashboard, btnPatients, btnAppointments, btnMedical, btnBilling, btnReports;
        private Button? activeButton;
        private System.Windows.Forms.Timer clockTimer;

        public MainForm()
        {
            BuildUI();
            ShowPanel(btnDashboard, new DashboardPanel(), "Dashboard");
        }

        private void BuildUI()
        {
            Text = "Clinic Management System";
            Size = new Size(1250, 780);
            MinimumSize = new Size(1050, 650);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9);
            BackColor = Color.White;

            BuildSidebar();
            BuildMainArea();
            SetupClock();
        }

        private void BuildSidebar()
        {
            panelSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = UIHelper.SidebarColor
            };

            // Logo area
            var logoPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(15, 30, 90)
            };
            var lblLogo = new Label
            {
                Text = "+ Clinic System",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            logoPanel.Controls.Add(lblLogo);

            // Spacer
            var spacer1 = new Panel { Dock = DockStyle.Top, Height = 15, BackColor = UIHelper.SidebarColor };

            // Section label
            var lblMenu = new Label
            {
                Text = "  MAIN MENU",
                Font = new Font("Segoe UI", 7, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 130, 200),
                Dock = DockStyle.Top,
                Height = 25,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0)
            };

            // Nav buttons (added in reverse because Dock=Top stacks upward)
            btnReports = UIHelper.CreateSidebarButton("Reports & Analytics");
            btnBilling = UIHelper.CreateSidebarButton("Billing & Payments");
            btnMedical = UIHelper.CreateSidebarButton("Medical Records");
            btnAppointments = UIHelper.CreateSidebarButton("Appointments");
            btnPatients = UIHelper.CreateSidebarButton("Patients");
            btnDashboard = UIHelper.CreateSidebarButton("Dashboard");

            btnDashboard.Click += (s, e)      => ShowPanel(btnDashboard, new DashboardPanel(), "Dashboard");
            btnPatients.Click += (s, e)        => ShowPanel(btnPatients, new PatientsPanel(), "Patients");
            btnAppointments.Click += (s, e)    => ShowPanel(btnAppointments, new AppointmentsPanel(), "Appointments");
            btnMedical.Click += (s, e)         => ShowPanel(btnMedical, new MedicalPanel(), "Medical Records");
            btnBilling.Click += (s, e)         => ShowPanel(btnBilling, new BillingPanel(), "Billing & Payments");
            btnReports.Click += (s, e)         => ShowPanel(btnReports, new ReportsPanel(), "Reports");

            // Bottom version label
            var lblVersion = new Label
            {
                Text = "v1.0  |  Clinic System",
                Font = new Font("Segoe UI", 7),
                ForeColor = Color.FromArgb(80, 110, 180),
                Dock = DockStyle.Bottom,
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter
            };

            panelSidebar.Controls.AddRange(new Control[]
            {
                lblVersion,
                btnReports, btnBilling, btnMedical, btnAppointments, btnPatients, btnDashboard,
                lblMenu, spacer1, logoPanel
            });

            Controls.Add(panelSidebar);
        }

        private void BuildMainArea()
        {
            // Wrapper panel to the right of the sidebar
            var panelRight = new Panel { Dock = DockStyle.Fill };

            // Header bar (inside panelRight, NOT directly on form)
            panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.White,
                Padding = new Padding(20, 0, 20, 0)
            };
            panelHeader.Paint += (s, e) =>
            {
                e.Graphics.DrawLine(new Pen(Color.FromArgb(220, 225, 245), 1),
                    0, panelHeader.Height - 1, panelHeader.Width, panelHeader.Height - 1);
            };

            lblPageTitle = new Label
            {
                Text = "Dashboard",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = UIHelper.SidebarColor,
                Dock = DockStyle.Left,
                AutoSize = false,
                Width = 300,
                TextAlign = ContentAlignment.MiddleLeft
            };

            lblDateTime = new Label
            {
                Text = DateTime.Now.ToString("HH:mm  |  dd/MM/yyyy"),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Dock = DockStyle.Right,
                AutoSize = false,
                Width = 200,
                TextAlign = ContentAlignment.MiddleRight
            };

            panelHeader.Controls.AddRange(new Control[] { lblDateTime, lblPageTitle });

            // Content area (inside panelRight)
            panelContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UIHelper.ContentBg
            };

            // Build right side: header on top, content fills rest
            panelRight.Controls.Add(panelContent);
            panelRight.Controls.Add(panelHeader);

            // Add right panel AFTER sidebar so docking works correctly
            Controls.Add(panelSidebar);
            Controls.Add(panelRight);
            panelRight.BringToFront();
        }

        private void ShowPanel(Button sender, UserControl panel, string title)
        {
            // Update active button style
            if (activeButton != null)
            {
                activeButton.BackColor = Color.Transparent;
                activeButton.ForeColor = Color.FromArgb(200, 220, 255);
                activeButton.Font = new Font("Segoe UI", 10);
            }
            activeButton = sender;
            activeButton.BackColor = UIHelper.ActiveBtn;
            activeButton.ForeColor = Color.White;
            activeButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            lblPageTitle.Text = title;

            // Clear and load new panel
            panelContent.SuspendLayout();
            foreach (Control c in panelContent.Controls)
                c.Dispose();
            panelContent.Controls.Clear();
            panel.Dock = DockStyle.Fill;
            panelContent.Controls.Add(panel);
            panelContent.ResumeLayout();
        }

        private void SetupClock()
        {
            clockTimer = new System.Windows.Forms.Timer { Interval = 30000 };
            clockTimer.Tick += (s, e) => lblDateTime.Text = DateTime.Now.ToString("HH:mm  |  dd/MM/yyyy");
            clockTimer.Start();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) clockTimer?.Dispose();
            base.Dispose(disposing);
        }
    }
}
