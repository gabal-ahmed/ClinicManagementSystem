using ClinicManagementSystem.Database;
using ClinicManagementSystem.Helpers;
using ClinicManagementSystem.Models;
using Microsoft.Data.SqlClient;

namespace ClinicManagementSystem.Forms
{
    public class MedicalPanel : UserControl
    {
        private DataGridView grid;
        private TextBox txtSearch;
        private Button btnAdd, btnEdit, btnDelete, btnRefresh;

        public MedicalPanel()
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
                Text = "Medical Records",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = UIHelper.SidebarColor,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(0, 10, 0, 0)
            });

            var toolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.White,
                Padding = new Padding(10, 8, 10, 8)
            };

            txtSearch = new TextBox
            {
                PlaceholderText = "  Search by patient name...",
                Width = 250,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearch.TextChanged += (s, e) => LoadData(txtSearch.Text.Trim());

            btnRefresh = UIHelper.CreateActionButton("Refresh", UIHelper.AccentBlue);
            btnAdd = UIHelper.CreateActionButton("+ New Record", UIHelper.AccentGreen);
            btnEdit = UIHelper.CreateActionButton("Edit", UIHelper.AccentOrange);
            btnDelete = UIHelper.CreateActionButton("Delete", UIHelper.AccentRed);

            btnRefresh.Click += (s, e) => LoadData();
            btnAdd.Click += (s, e) => OpenAddDialog();
            btnEdit.Click += (s, e) => OpenEditDialog();
            btnDelete.Click += (s, e) => DeleteSelected();

            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            flow.Controls.AddRange(new Control[] { txtSearch, btnRefresh, btnAdd, btnEdit, btnDelete });
            toolbar.Controls.Add(flow);

            var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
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
                var sql = @"SELECT m.RecordID AS ID,
                                   p.FullName AS Patient,
                                   d.FullName AS Doctor,
                                   d.Specialty,
                                   m.Diagnosis,
                                   m.Treatment,
                                   m.Prescription,
                                   CONVERT(varchar, m.VisitDate, 103) AS [Visit Date],
                                   m.Notes
                            FROM MedicalRecords m
                            JOIN Patients p ON m.PatientID = p.PatientID
                            JOIN Doctors  d ON m.DoctorID  = d.DoctorID
                            WHERE p.FullName LIKE @f
                            ORDER BY m.VisitDate DESC";
                var dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@f", $"%{filter}%"));
                grid.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading records: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private MedicalRecord? GetSelectedRecord()
        {
            if (grid.SelectedRows.Count == 0) return null;
            var id = Convert.ToInt32(grid.SelectedRows[0].Cells["ID"].Value);
            var dt = DatabaseHelper.ExecuteQuery("SELECT * FROM MedicalRecords WHERE RecordID=@id",
                new SqlParameter("@id", id));
            if (dt.Rows.Count == 0) return null;
            var r = dt.Rows[0];
            return new MedicalRecord
            {
                RecordID = id,
                PatientID = Convert.ToInt32(r["PatientID"]),
                DoctorID = Convert.ToInt32(r["DoctorID"]),
                AppointmentID = r["AppointmentID"] == DBNull.Value ? null : Convert.ToInt32(r["AppointmentID"]),
                Diagnosis = r["Diagnosis"].ToString() ?? "",
                Treatment = r["Treatment"].ToString() ?? "",
                Prescription = r["Prescription"].ToString() ?? "",
                VisitDate = Convert.ToDateTime(r["VisitDate"]),
                Notes = r["Notes"].ToString() ?? ""
            };
        }

        private void OpenAddDialog()
        {
            using var dlg = new AddMedicalRecordDialog();
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void OpenEditDialog()
        {
            var rec = GetSelectedRecord();
            if (rec == null) { MessageBox.Show("Please select a record.", "Info"); return; }
            using var dlg = new AddMedicalRecordDialog(rec);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void DeleteSelected()
        {
            if (grid.SelectedRows.Count == 0) { MessageBox.Show("Please select a record.", "Info"); return; }
            if (MessageBox.Show("Delete this medical record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            var id = Convert.ToInt32(grid.SelectedRows[0].Cells["ID"].Value);
            DatabaseHelper.ExecuteNonQuery("DELETE FROM MedicalRecords WHERE RecordID=@id", new SqlParameter("@id", id));
            LoadData();
        }
    }
}
