using ClinicManagementSystem.Database;
using ClinicManagementSystem.Helpers;
using ClinicManagementSystem.Models;
using Microsoft.Data.SqlClient;

namespace ClinicManagementSystem.Forms
{
    public class AddPatientDialog : Form
    {
        private TextBox txtName, txtPhone, txtEmail, txtAddress;
        private DateTimePicker dtpDob;
        private ComboBox cboGender, cboBlood;
        private Button btnSave, btnCancel;
        private readonly Patient? _existing;

        public AddPatientDialog(Patient? existing = null)
        {
            _existing = existing;
            BuildUI();
            if (existing != null) PopulateFields();
        }

        private void BuildUI()
        {
            Text = _existing == null ? "Add New Patient" : "Edit Patient";
            Size = new Size(460, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9);

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = UIHelper.SidebarColor
            };
            var lblHeader = new Label
            {
                Text = _existing == null ? "  New Patient Registration" : "  Edit Patient",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0)
            };
            header.Controls.Add(lblHeader);

            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(25, 15, 25, 15),
                RowCount = 8,
                ColumnCount = 2,
                AutoSize = true
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            txtName = UIHelper.MakeTextBox(270);
            dtpDob = new DateTimePicker { Width = 270, Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 10) };
            dtpDob.Value = DateTime.Now.AddYears(-30);
            cboGender = UIHelper.MakeComboBox(270);
            cboGender.Items.AddRange(new[] { "Male", "Female" });
            cboGender.SelectedIndex = 0;
            txtPhone = UIHelper.MakeTextBox(270);
            txtEmail = UIHelper.MakeTextBox(270);
            txtAddress = UIHelper.MakeTextBox(270);
            txtAddress.Multiline = true;
            txtAddress.Height = 55;
            cboBlood = UIHelper.MakeComboBox(270);
            cboBlood.Items.AddRange(new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-", "Unknown" });
            cboBlood.SelectedIndex = 0;

            AddRow(body, 0, "Full Name *", txtName);
            AddRow(body, 1, "Date of Birth", dtpDob);
            AddRow(body, 2, "Gender", cboGender);
            AddRow(body, 3, "Blood Type", cboBlood);
            AddRow(body, 4, "Phone *", txtPhone);
            AddRow(body, 5, "Email", txtEmail);
            AddRow(body, 6, "Address", txtAddress);

            var btnPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(20, 10, 20, 10),
                BackColor = Color.FromArgb(248, 250, 255)
            };
            btnCancel = UIHelper.CreateActionButton("Cancel", Color.FromArgb(158, 158, 158));
            btnSave = UIHelper.CreateActionButton(_existing == null ? "Save Patient" : "Update", UIHelper.AccentGreen);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            btnSave.Click += BtnSave_Click;
            btnPanel.Controls.AddRange(new Control[] { btnCancel, btnSave });

            Controls.AddRange(new Control[] { body, header, btnPanel });
        }

        private static void AddRow(TableLayoutPanel table, int row, string label, Control ctrl)
        {
            var lbl = new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 9),
                ForeColor = UIHelper.TextDark,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 10, 0)
            };
            table.Controls.Add(lbl, 0, row);
            table.Controls.Add(ctrl, 1, row);
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, ctrl.Height > 30 ? ctrl.Height + 15 : 45));
        }

        private void PopulateFields()
        {
            txtName.Text = _existing!.FullName;
            if (_existing.DateOfBirth.HasValue) dtpDob.Value = _existing.DateOfBirth.Value;
            cboGender.Text = _existing.Gender;
            cboBlood.Text = _existing.BloodType;
            txtPhone.Text = _existing.Phone;
            txtEmail.Text = _existing.Email;
            txtAddress.Text = _existing.Address;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Please fill in required fields (Name and Phone).", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_existing == null)
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "INSERT INTO Patients (FullName,DateOfBirth,Gender,Phone,Email,Address,BloodType) VALUES (@n,@d,@g,@p,@e,@a,@b)",
                        new SqlParameter("@n", txtName.Text.Trim()),
                        new SqlParameter("@d", dtpDob.Value.Date),
                        new SqlParameter("@g", cboGender.Text),
                        new SqlParameter("@p", txtPhone.Text.Trim()),
                        new SqlParameter("@e", txtEmail.Text.Trim()),
                        new SqlParameter("@a", txtAddress.Text.Trim()),
                        new SqlParameter("@b", cboBlood.Text));
                }
                else
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE Patients SET FullName=@n,DateOfBirth=@d,Gender=@g,Phone=@p,Email=@e,Address=@a,BloodType=@b WHERE PatientID=@id",
                        new SqlParameter("@n", txtName.Text.Trim()),
                        new SqlParameter("@d", dtpDob.Value.Date),
                        new SqlParameter("@g", cboGender.Text),
                        new SqlParameter("@p", txtPhone.Text.Trim()),
                        new SqlParameter("@e", txtEmail.Text.Trim()),
                        new SqlParameter("@a", txtAddress.Text.Trim()),
                        new SqlParameter("@b", cboBlood.Text),
                        new SqlParameter("@id", _existing.PatientID));
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving patient: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
