using ClinicManagementSystem.Database;
using ClinicManagementSystem.Helpers;
using ClinicManagementSystem.Models;
using Microsoft.Data.SqlClient;

namespace ClinicManagementSystem.Forms
{
    public class AddAppointmentDialog : Form
    {
        private ComboBox cboPatient, cboDoctor, cboStatus;
        private DateTimePicker dtpDate, dtpTime;
        private TextBox txtNotes;
        private Button btnSave, btnCancel;
        private readonly Appointment? _existing;

        public AddAppointmentDialog(Appointment? existing = null)
        {
            _existing = existing;
            BuildUI();
            LoadCombos();
            if (existing != null) PopulateFields();
        }

        private void BuildUI()
        {
            Text = _existing == null ? "Schedule Appointment" : "Edit Appointment";
            Size = new Size(460, 500);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9);

            var header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = UIHelper.SidebarColor };
            header.Controls.Add(new Label
            {
                Text = "  Schedule Appointment",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0)
            });

            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25, 15, 25, 15),
                RowCount = 7,
                ColumnCount = 2
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            cboPatient = UIHelper.MakeComboBox(280);
            cboDoctor = UIHelper.MakeComboBox(280);
            dtpDate = new DateTimePicker { Width = 280, Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 10), Value = DateTime.Today };
            dtpTime = new DateTimePicker { Width = 280, Format = DateTimePickerFormat.Time, ShowUpDown = true, Font = new Font("Segoe UI", 10) };
            cboStatus = UIHelper.MakeComboBox(280);
            cboStatus.Items.AddRange(new[] { "Scheduled", "Completed", "Cancelled" });
            cboStatus.SelectedIndex = 0;
            txtNotes = UIHelper.MakeTextBox(280);
            txtNotes.Multiline = true;
            txtNotes.Height = 60;

            AddRow(body, 0, "Patient *", cboPatient);
            AddRow(body, 1, "Doctor *", cboDoctor);
            AddRow(body, 2, "Date *", dtpDate);
            AddRow(body, 3, "Time *", dtpTime);
            AddRow(body, 4, "Status", cboStatus);
            AddRow(body, 5, "Notes", txtNotes);

            var btnPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(20, 10, 20, 10),
                BackColor = Color.FromArgb(248, 250, 255)
            };
            btnCancel = UIHelper.CreateActionButton("Cancel", Color.FromArgb(158, 158, 158));
            btnSave = UIHelper.CreateActionButton("Save", UIHelper.AccentGreen);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            btnSave.Click += BtnSave_Click;
            btnPanel.Controls.AddRange(new Control[] { btnCancel, btnSave });

            Controls.AddRange(new Control[] { body, header, btnPanel });
        }

        private static void AddRow(TableLayoutPanel table, int row, string label, Control ctrl)
        {
            table.Controls.Add(new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 9),
                ForeColor = UIHelper.TextDark,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 10, 0)
            }, 0, row);
            table.Controls.Add(ctrl, 1, row);
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, ctrl.Height > 30 ? ctrl.Height + 15 : 45));
        }

        private void LoadCombos()
        {
            try
            {
                var patients = DatabaseHelper.ExecuteQuery("SELECT PatientID, FullName FROM Patients ORDER BY FullName");
                cboPatient.DisplayMember = "FullName";
                cboPatient.ValueMember = "PatientID";
                cboPatient.DataSource = patients;

                var doctors = DatabaseHelper.ExecuteQuery("SELECT DoctorID, FullName FROM Doctors ORDER BY FullName");
                cboDoctor.DisplayMember = "FullName";
                cboDoctor.ValueMember = "DoctorID";
                cboDoctor.DataSource = doctors;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateFields()
        {
            cboPatient.SelectedValue = _existing!.PatientID;
            cboDoctor.SelectedValue = _existing.DoctorID;
            dtpDate.Value = _existing.AppointmentDate;
            dtpTime.Value = DateTime.Today.Add(_existing.AppointmentTime);
            cboStatus.Text = _existing.Status;
            txtNotes.Text = _existing.Notes;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (cboPatient.SelectedValue == null || cboDoctor.SelectedValue == null)
            {
                MessageBox.Show("Please select Patient and Doctor.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var patientId = (int)cboPatient.SelectedValue;
                var doctorId = (int)cboDoctor.SelectedValue;
                var date = dtpDate.Value.Date;
                var time = dtpTime.Value.TimeOfDay;

                if (_existing == null)
                {
                    // Check availability
                    var conflict = DatabaseHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM Appointments WHERE DoctorID=@did AND AppointmentDate=@d AND AppointmentTime=@t AND Status != 'Cancelled'",
                        new SqlParameter("@did", doctorId),
                        new SqlParameter("@d", date),
                        new SqlParameter("@t", time));

                    if (Convert.ToInt32(conflict) > 0)
                    {
                        MessageBox.Show("The doctor already has an appointment at this time.", "Availability Conflict",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    DatabaseHelper.ExecuteNonQuery(
                        "INSERT INTO Appointments (PatientID,DoctorID,AppointmentDate,AppointmentTime,Status,Notes) VALUES (@pid,@did,@d,@t,@s,@n)",
                        new SqlParameter("@pid", patientId),
                        new SqlParameter("@did", doctorId),
                        new SqlParameter("@d", date),
                        new SqlParameter("@t", time),
                        new SqlParameter("@s", cboStatus.Text),
                        new SqlParameter("@n", txtNotes.Text.Trim()));
                }
                else
                {
                    // Check availability excluding current appointment
                    var conflict = DatabaseHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM Appointments WHERE DoctorID=@did AND AppointmentDate=@d AND AppointmentTime=@t AND Status != 'Cancelled' AND AppointmentID != @id",
                        new SqlParameter("@did", doctorId),
                        new SqlParameter("@d", date),
                        new SqlParameter("@t", time),
                        new SqlParameter("@id", _existing.AppointmentID));

                    if (Convert.ToInt32(conflict) > 0)
                    {
                        MessageBox.Show("The doctor already has an appointment at this time.", "Availability Conflict",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE Appointments SET PatientID=@pid,DoctorID=@did,AppointmentDate=@d,AppointmentTime=@t,Status=@s,Notes=@n WHERE AppointmentID=@id",
                        new SqlParameter("@pid", patientId),
                        new SqlParameter("@did", doctorId),
                        new SqlParameter("@d", date),
                        new SqlParameter("@t", time),
                        new SqlParameter("@s", cboStatus.Text),
                        new SqlParameter("@n", txtNotes.Text.Trim()),
                        new SqlParameter("@id", _existing.AppointmentID));
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving appointment: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
