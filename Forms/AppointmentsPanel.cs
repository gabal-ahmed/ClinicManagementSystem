using ClinicManagementSystem.Database;
using ClinicManagementSystem.Helpers;
using ClinicManagementSystem.Models;
using Microsoft.Data.SqlClient;

namespace ClinicManagementSystem.Forms
{
    public class AppointmentsPanel : UserControl
    {
        private DataGridView grid;
        private ComboBox cboFilter;
        private DateTimePicker dtpFilter;
        private Button btnAdd, btnEdit, btnDelete, btnRefresh, btnMarkComplete;

        public AppointmentsPanel()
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
                Text = "Appointments",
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

            cboFilter = UIHelper.MakeComboBox(130);
            cboFilter.Items.AddRange(new[] { "All", "Today", "Scheduled", "Completed", "Cancelled" });
            cboFilter.SelectedIndex = 0;
            cboFilter.SelectedIndexChanged += (s, e) => LoadData();

            dtpFilter = new DateTimePicker
            {
                Width = 150,
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 10),
                Value = DateTime.Today,
                Visible = false
            };
            dtpFilter.ValueChanged += (s, e) => LoadData();
            cboFilter.SelectedIndexChanged += (s, e) => dtpFilter.Visible = cboFilter.Text == "Date";

            btnRefresh = UIHelper.CreateActionButton("Refresh", UIHelper.AccentBlue);
            btnAdd = UIHelper.CreateActionButton("+ Schedule", UIHelper.AccentGreen);
            btnEdit = UIHelper.CreateActionButton("Edit", UIHelper.AccentOrange);
            btnDelete = UIHelper.CreateActionButton("Delete", UIHelper.AccentRed);
            btnMarkComplete = UIHelper.CreateActionButton("Mark Complete", Color.FromArgb(0, 150, 136));

            btnRefresh.Click += (s, e) => LoadData();
            btnAdd.Click += (s, e) => OpenAddDialog();
            btnEdit.Click += (s, e) => OpenEditDialog();
            btnDelete.Click += (s, e) => DeleteSelected();
            btnMarkComplete.Click += (s, e) => MarkComplete();

            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            flow.Controls.AddRange(new Control[] { cboFilter, dtpFilter, btnRefresh, btnAdd, btnEdit, btnMarkComplete, btnDelete });
            toolbar.Controls.Add(flow);

            var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            grid = UIHelper.CreateStyledGrid();
            grid.DoubleClick += (s, e) => OpenEditDialog();
            card.Controls.Add(grid);

            var spacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = UIHelper.ContentBg };
            Controls.AddRange(new Control[] { card, spacer, toolbar, header });
        }

        private void LoadData()
        {
            try
            {
                var filter = cboFilter.Text;
                var sql = @"SELECT a.AppointmentID AS ID,
                                   p.FullName AS Patient,
                                   d.FullName AS Doctor,
                                   d.Specialty,
                                   CONVERT(varchar, a.AppointmentDate, 103) AS Date,
                                   CONVERT(varchar, a.AppointmentTime, 108) AS Time,
                                   a.Status,
                                   a.Notes
                            FROM Appointments a
                            JOIN Patients p ON a.PatientID = p.PatientID
                            JOIN Doctors  d ON a.DoctorID  = d.DoctorID
                            WHERE 1=1 {0}
                            ORDER BY a.AppointmentDate DESC, a.AppointmentTime";

                string where = filter switch
                {
                    "Today"     => "AND a.AppointmentDate = CAST(GETDATE() AS DATE)",
                    "Scheduled" => "AND a.Status = 'Scheduled'",
                    "Completed" => "AND a.Status = 'Completed'",
                    "Cancelled" => "AND a.Status = 'Cancelled'",
                    _           => ""
                };

                var dt = DatabaseHelper.ExecuteQuery(string.Format(sql, where));
                grid.DataSource = dt;
                ColorStatusRows();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading appointments: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ColorStatusRows()
        {
            if (!grid.Columns.Contains("Status")) return;
            foreach (DataGridViewRow row in grid.Rows)
            {
                var status = row.Cells["Status"].Value?.ToString();
                row.DefaultCellStyle.ForeColor = status switch
                {
                    "Completed" => Color.FromArgb(56, 142, 60),
                    "Cancelled" => Color.FromArgb(198, 40, 40),
                    _           => UIHelper.TextDark
                };
            }
        }

        private int GetSelectedId()
        {
            if (grid.SelectedRows.Count == 0) return -1;
            return Convert.ToInt32(grid.SelectedRows[0].Cells["ID"].Value);
        }

        private Appointment? GetSelectedAppointment()
        {
            if (grid.SelectedRows.Count == 0) return null;
            var row = grid.SelectedRows[0];
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Appointments a JOIN Patients p ON a.PatientID=p.PatientID JOIN Doctors d ON a.DoctorID=d.DoctorID WHERE AppointmentID=@id",
                new SqlParameter("@id", Convert.ToInt32(row.Cells["ID"].Value)));
            if (dt.Rows.Count == 0) return null;
            var r = dt.Rows[0];
            return new Appointment
            {
                AppointmentID = Convert.ToInt32(r["AppointmentID"]),
                PatientID = Convert.ToInt32(r["PatientID"]),
                DoctorID = Convert.ToInt32(r["DoctorID"]),
                AppointmentDate = Convert.ToDateTime(r["AppointmentDate"]),
                AppointmentTime = (TimeSpan)r["AppointmentTime"],
                Status = r["Status"].ToString() ?? "",
                Notes = r["Notes"].ToString() ?? ""
            };
        }

        private void OpenAddDialog()
        {
            using var dlg = new AddAppointmentDialog();
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void OpenEditDialog()
        {
            var a = GetSelectedAppointment();
            if (a == null) { MessageBox.Show("Please select an appointment.", "Info"); return; }
            using var dlg = new AddAppointmentDialog(a);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void MarkComplete()
        {
            int id = GetSelectedId();
            if (id == -1) { MessageBox.Show("Please select an appointment.", "Info"); return; }
            DatabaseHelper.ExecuteNonQuery("UPDATE Appointments SET Status='Completed' WHERE AppointmentID=@id",
                new SqlParameter("@id", id));
            LoadData();
        }

        private void DeleteSelected()
        {
            int id = GetSelectedId();
            if (id == -1) { MessageBox.Show("Please select an appointment.", "Info"); return; }
            if (MessageBox.Show("Delete this appointment?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Billing WHERE AppointmentID=@id", new SqlParameter("@id", id));
                DatabaseHelper.ExecuteNonQuery("DELETE FROM MedicalRecords WHERE AppointmentID=@id", new SqlParameter("@id", id));
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Appointments WHERE AppointmentID=@id", new SqlParameter("@id", id));
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
