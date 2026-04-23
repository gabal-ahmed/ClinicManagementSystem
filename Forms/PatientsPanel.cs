using ClinicManagementSystem.Database;
using ClinicManagementSystem.Helpers;
using ClinicManagementSystem.Models;
using Microsoft.Data.SqlClient;

namespace ClinicManagementSystem.Forms
{
    public class PatientsPanel : UserControl
    {
        private DataGridView grid = null!;
        private TextBox txtSearch = null!;
        private Button btnAdd = null!, btnEdit = null!, btnDelete = null!, btnRefresh = null!;
        private Label lblCount = null!;

        public PatientsPanel()
        {
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            Dock = DockStyle.Fill;
            BackColor = UIHelper.ContentBg;
            Padding = new Padding(20);

            // Top toolbar
            var toolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.White,
                Padding = new Padding(10, 8, 10, 8)
            };

            txtSearch = new TextBox
            {
                PlaceholderText = "  Search by name or phone...",
                Width = 260,
                Height = 32,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearch.TextChanged += (s, e) => FilterGrid();

            btnRefresh = UIHelper.CreateActionButton("Refresh", UIHelper.AccentBlue);
            btnAdd = UIHelper.CreateActionButton("+ Add Patient", UIHelper.AccentGreen);
            btnEdit = UIHelper.CreateActionButton("Edit", UIHelper.AccentOrange);
            btnDelete = UIHelper.CreateActionButton("Delete", UIHelper.AccentRed);
            lblCount = new Label
            {
                Text = "0 patients",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = true
            };

            btnAdd.Click += (s, e) => OpenAddDialog();
            btnEdit.Click += (s, e) => OpenEditDialog();
            btnDelete.Click += (s, e) => DeleteSelected();
            btnRefresh.Click += (s, e) => LoadData();

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };
            lblCount = new Label
            {
                Text = "0 patients",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = true,
                Padding = new Padding(5, 6, 0, 0)
            };
            flow.Controls.AddRange(new Control[] { txtSearch, btnRefresh, btnAdd, btnEdit, btnDelete, lblCount });
            toolbar.Controls.Add(flow);

            // Section header
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = UIHelper.ContentBg
            };
            var lblTitle = new Label
            {
                Text = "Patients",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = UIHelper.SidebarColor,
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(0, 10, 0, 0)
            };
            header.Controls.Add(lblTitle);

            // Grid card
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(0),
                Margin = new Padding(0, 10, 0, 0)
            };

            grid = UIHelper.CreateStyledGrid();
            grid.DoubleClick += (s, e) => OpenEditDialog();
            card.Controls.Add(grid);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = UIHelper.ContentBg };

            Controls.AddRange(new Control[] { card, spacer, toolbar, header });
        }

        private void LoadData(string filter = "")
        {
            try
            {
                var sql = @"SELECT PatientID AS ID, FullName AS [Full Name],
                                   CONVERT(varchar, DateOfBirth, 103) AS [Date of Birth],
                                   DATEDIFF(YEAR, DateOfBirth, GETDATE()) AS Age,
                                   Gender, BloodType AS [Blood Type],
                                   Phone, Email, Address,
                                   CONVERT(varchar, CreatedAt, 103) AS [Registered]
                            FROM Patients
                            WHERE FullName LIKE @f OR Phone LIKE @f
                            ORDER BY FullName";
                var dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@f", $"%{filter}%"));
                grid.DataSource = dt;
                lblCount.Text = $"{dt.Rows.Count} patients";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading patients: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterGrid() => LoadData(txtSearch.Text.Trim());

        private Patient? GetSelectedPatient()
        {
            if (grid.SelectedRows.Count == 0) return null;
            var row = grid.SelectedRows[0];
            return new Patient
            {
                PatientID = Convert.ToInt32(row.Cells["ID"].Value),
                FullName = row.Cells["Full Name"].Value?.ToString() ?? "",
                Gender = row.Cells["Gender"].Value?.ToString() ?? "",
                BloodType = row.Cells["Blood Type"].Value?.ToString() ?? "",
                Phone = row.Cells["Phone"].Value?.ToString() ?? "",
                Email = row.Cells["Email"].Value?.ToString() ?? "",
                Address = row.Cells["Address"].Value?.ToString() ?? ""
            };
        }

        private void OpenAddDialog()
        {
            using var dlg = new AddPatientDialog();
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void OpenEditDialog()
        {
            var p = GetSelectedPatient();
            if (p == null) { MessageBox.Show("Please select a patient.", "Info"); return; }
            using var dlg = new AddPatientDialog(p);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void DeleteSelected()
        {
            var p = GetSelectedPatient();
            if (p == null) { MessageBox.Show("Please select a patient.", "Info"); return; }
            if (MessageBox.Show($"Delete patient '{p.FullName}'?\nThis will also delete related appointments and records.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Billing WHERE PatientID=@id", new SqlParameter("@id", p.PatientID));
                DatabaseHelper.ExecuteNonQuery("DELETE FROM MedicalRecords WHERE PatientID=@id", new SqlParameter("@id", p.PatientID));
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Appointments WHERE PatientID=@id", new SqlParameter("@id", p.PatientID));
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Patients WHERE PatientID=@id", new SqlParameter("@id", p.PatientID));
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
