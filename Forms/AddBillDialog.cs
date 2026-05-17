using ClinicManagementSystem.Database;
using ClinicManagementSystem.Helpers;
using ClinicManagementSystem.Models;
using Microsoft.Data.SqlClient;

namespace ClinicManagementSystem.Forms
{
    public class AddBillDialog : Form
    {
        private ComboBox cboPatient, cboAppointment, cboStatus;
        private NumericUpDown nudAmount;
        private TextBox txtDescription;
        private Button btnSave, btnCancel;
        private readonly Bill? _existing;

        public AddBillDialog(Bill? existing = null)
        {
            _existing = existing;
            BuildUI();
            LoadCombos();
            if (existing != null) PopulateFields();
        }

        private void BuildUI()
        {
            Text = _existing == null ? "Generate Bill" : "Edit Bill";
            Size = new Size(460, 440);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9);

            var header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = UIHelper.SidebarColor };
            header.Controls.Add(new Label
            {
                Text = "  Generate Bill",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0)
            });

            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25, 15, 25, 10),
                RowCount = 6,
                ColumnCount = 2
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            cboPatient = UIHelper.MakeComboBox(270);
            cboAppointment = UIHelper.MakeComboBox(270);
            nudAmount = new NumericUpDown
            {
                Width = 270,
                Font = new Font("Segoe UI", 10),
                DecimalPlaces = 2,
                Maximum = 99999,
                Minimum = 0,
                Value = 100
            };
            cboStatus = UIHelper.MakeComboBox(270);
            cboStatus.Items.AddRange(new[] { "Pending", "Paid", "Cancelled" });
            cboStatus.SelectedIndex = 0;
            txtDescription = UIHelper.MakeTextBox(270);
            txtDescription.Multiline = true;
            txtDescription.Height = 55;

            cboPatient.SelectedIndexChanged += (s, e) => LoadAppointments();

            AddRow(body, 0, "Patient *", cboPatient);
            AddRow(body, 1, "Appointment", cboAppointment);
            AddRow(body, 2, "Amount (EGP)*", nudAmount);
            AddRow(body, 3, "Status", cboStatus);
            AddRow(body, 4, "Description", txtDescription);

            var btnPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(20, 10, 20, 10),
                BackColor = Color.FromArgb(248, 250, 255)
            };
            btnCancel = UIHelper.CreateActionButton("Cancel", Color.FromArgb(158, 158, 158));
            btnSave = UIHelper.CreateActionButton("Generate Bill", UIHelper.AccentGreen);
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
            }
            catch { }
        }

        private void LoadAppointments()
        {
            try
            {
                if (cboPatient.SelectedValue == null) return;
                var dt = DatabaseHelper.ExecuteQuery(
                    "SELECT AppointmentID, CONCAT(CONVERT(varchar,AppointmentDate,103),' - ',Status) AS Label FROM Appointments WHERE PatientID=@pid ORDER BY AppointmentDate DESC",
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
            if (_existing.AppointmentID.HasValue) cboAppointment.SelectedValue = _existing.AppointmentID.Value;
            nudAmount.Value = _existing.Amount;
            cboStatus.Text = _existing.PaymentStatus;
            txtDescription.Text = _existing.Description;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (cboPatient.SelectedValue == null || nudAmount.Value <= 0)
            {
                MessageBox.Show("Please select a patient and enter an amount.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                object apptId = cboAppointment.SelectedValue ?? DBNull.Value;

                if (_existing == null)
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "INSERT INTO Billing (PatientID,AppointmentID,Amount,PaymentStatus,Description) VALUES (@pid,@aid,@amt,@s,@d)",
                        new SqlParameter("@pid", cboPatient.SelectedValue),
                        new SqlParameter("@aid", apptId),
                        new SqlParameter("@amt", nudAmount.Value),
                        new SqlParameter("@s", cboStatus.Text),
                        new SqlParameter("@d", txtDescription.Text.Trim()));
                }
                else
                {
                    var payDate = cboStatus.Text == "Paid" ? (object)DateTime.Today : DBNull.Value;
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE Billing SET PatientID=@pid,AppointmentID=@aid,Amount=@amt,PaymentStatus=@s,Description=@d,PaymentDate=@pd WHERE BillID=@id",
                        new SqlParameter("@pid", cboPatient.SelectedValue),
                        new SqlParameter("@aid", apptId),
                        new SqlParameter("@amt", nudAmount.Value),
                        new SqlParameter("@s", cboStatus.Text),
                        new SqlParameter("@d", txtDescription.Text.Trim()),
                        new SqlParameter("@pd", payDate),
                        new SqlParameter("@id", _existing.BillID));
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
