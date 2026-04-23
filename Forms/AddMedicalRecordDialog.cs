using ClinicManagementSystem.Database;
using ClinicManagementSystem.Helpers;
using ClinicManagementSystem.Models;
using Microsoft.Data.SqlClient;

namespace ClinicManagementSystem.Forms
{
    public class AddMedicalRecordDialog : Form
    {
        private ComboBox cboPatient, cboDoctor, cboAppointment;
        private TextBox txtDiagnosis, txtTreatment, txtPrescription, txtNotes;
        private DateTimePicker dtpVisitDate;
        private Button btnSave, btnCancel;
        private readonly MedicalRecord? _existing;

        public AddMedicalRecordDialog(MedicalRecord? existing = null)
        {
            _existing = existing;
            BuildUI();
            LoadCombos();
            if (existing != null) PopulateFields();
        }

        private void BuildUI()
        {
            Text = "Medical Examination Record";
            Size = new Size(500, 600);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9);

            var header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = UIHelper.SidebarColor };
            header.Controls.Add(new Label
            {
                Text = "  Medical Examination Record",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0)
            });

            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25, 10, 25, 10),
                RowCount = 8,
                ColumnCount = 2
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            cboPatient = UIHelper.MakeComboBox(290);
            cboDoctor = UIHelper.MakeComboBox(290);
            cboAppointment = UIHelper.MakeComboBox(290);
            dtpVisitDate = new DateTimePicker { Width = 290, Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 10) };

            txtDiagnosis = UIHelper.MakeTextBox(290);
            txtDiagnosis.Multiline = true; txtDiagnosis.Height = 55;
            txtTreatment = UIHelper.MakeTextBox(290);
            txtTreatment.Multiline = true; txtTreatment.Height = 55;
            txtPrescription = UIHelper.MakeTextBox(290);
            txtNotes = UIHelper.MakeTextBox(290);
            txtNotes.Multiline = true; txtNotes.Height = 45;

            cboPatient.SelectedIndexChanged += (s, e) => LoadAppointments();

            AddRow(body, 0, "Patient *", cboPatient);
            AddRow(body, 1, "Doctor *", cboDoctor);
            AddRow(body, 2, "Appointment", cboAppointment);
            AddRow(body, 3, "Visit Date", dtpVisitDate);
            AddRow(body, 4, "Diagnosis *", txtDiagnosis);
            AddRow(body, 5, "Treatment", txtTreatment);
            AddRow(body, 6, "Prescription", txtPrescription);
            AddRow(body, 7, "Notes", txtNotes);

            var btnPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(20, 10, 20, 10),
                BackColor = Color.FromArgb(248, 250, 255)
            };
            btnCancel = UIHelper.CreateActionButton("Cancel", Color.FromArgb(158, 158, 158));
            btnSave = UIHelper.CreateActionButton("Save Record", UIHelper.AccentGreen);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            btnSave.Click += BtnSave_Click;
            btnPanel.Controls.AddRange(new Control[] { btnCancel, btnSave });

            Controls.AddRange(new Control[] { header, body, btnPanel });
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
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, ctrl.Height > 30 ? ctrl.Height + 12 : 42));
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
            catch { }
        }

        private void LoadAppointments()
        {
            try
            {
                if (cboPatient.SelectedValue == null) return;
                var dt = DatabaseHelper.ExecuteQuery(
                    "SELECT AppointmentID, CONCAT(CONVERT(varchar,AppointmentDate,103),' ',AppointmentTime) AS Label FROM Appointments WHERE PatientID=@pid ORDER BY AppointmentDate DESC",
                    new SqlParameter("@pid", cboPatient.SelectedValue));
                cboAppointment.DisplayMember = "Label";
                cboAppointment.ValueMember = "AppointmentID";
                cboAppointment.DataSource = dt;
            }
            catch { }
        }

        private void PopulateFields()
        {
            cboPatient.SelectedValue = _existing!.PatientID;
            cboDoctor.SelectedValue = _existing.DoctorID;
            if (_existing.AppointmentID.HasValue) cboAppointment.SelectedValue = _existing.AppointmentID.Value;
            dtpVisitDate.Value = _existing.VisitDate;
            txtDiagnosis.Text = _existing.Diagnosis;
            txtTreatment.Text = _existing.Treatment;
            txtPrescription.Text = _existing.Prescription;
            txtNotes.Text = _existing.Notes;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (cboPatient.SelectedValue == null || cboDoctor.SelectedValue == null || string.IsNullOrWhiteSpace(txtDiagnosis.Text))
            {
                MessageBox.Show("Please fill in Patient, Doctor, and Diagnosis.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                object apptId = cboAppointment.SelectedValue ?? DBNull.Value;

                if (_existing == null)
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "INSERT INTO MedicalRecords (PatientID,DoctorID,AppointmentID,Diagnosis,Treatment,Prescription,VisitDate,Notes) VALUES (@pid,@did,@aid,@diag,@treat,@presc,@vd,@n)",
                        new SqlParameter("@pid", cboPatient.SelectedValue),
                        new SqlParameter("@did", cboDoctor.SelectedValue),
                        new SqlParameter("@aid", apptId),
                        new SqlParameter("@diag", txtDiagnosis.Text.Trim()),
                        new SqlParameter("@treat", txtTreatment.Text.Trim()),
                        new SqlParameter("@presc", txtPrescription.Text.Trim()),
                        new SqlParameter("@vd", dtpVisitDate.Value.Date),
                        new SqlParameter("@n", txtNotes.Text.Trim()));
                }
                else
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE MedicalRecords SET PatientID=@pid,DoctorID=@did,AppointmentID=@aid,Diagnosis=@diag,Treatment=@treat,Prescription=@presc,VisitDate=@vd,Notes=@n WHERE RecordID=@id",
                        new SqlParameter("@pid", cboPatient.SelectedValue),
                        new SqlParameter("@did", cboDoctor.SelectedValue),
                        new SqlParameter("@aid", apptId),
                        new SqlParameter("@diag", txtDiagnosis.Text.Trim()),
                        new SqlParameter("@treat", txtTreatment.Text.Trim()),
                        new SqlParameter("@presc", txtPrescription.Text.Trim()),
                        new SqlParameter("@vd", dtpVisitDate.Value.Date),
                        new SqlParameter("@n", txtNotes.Text.Trim()),
                        new SqlParameter("@id", _existing.RecordID));
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
