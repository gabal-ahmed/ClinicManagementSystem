using ClinicManagementSystem.Database;
using ClinicManagementSystem.Helpers;
using ClinicManagementSystem.Models;
using Microsoft.Data.SqlClient;

namespace ClinicManagementSystem.Forms
{
    public class BillingPanel : UserControl
    {
        private DataGridView grid;
        private ComboBox cboFilter;
        private Button btnAdd, btnEdit, btnDelete, btnPay, btnRefresh;
        private Label lblTotal;

        public BillingPanel()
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
                Text = "Billing & Payments",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = UIHelper.SidebarColor,
                AutoSize = true,
                Padding = new Padding(0, 10, 0, 0)
            });

            var toolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.White,
                Padding = new Padding(10, 8, 10, 8)
            };

            cboFilter = UIHelper.MakeComboBox(120);
            cboFilter.Items.AddRange(new[] { "All", "Pending", "Paid", "Cancelled" });
            cboFilter.SelectedIndex = 0;
            cboFilter.SelectedIndexChanged += (s, e) => LoadData();

            lblTotal = new Label
            {
                Text = "Total: EGP 0.00",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = UIHelper.SidebarColor,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = true,
                Padding = new Padding(5, 6, 0, 0)
            };

            btnRefresh = UIHelper.CreateActionButton("Refresh", UIHelper.AccentBlue);
            btnAdd = UIHelper.CreateActionButton("+ New Bill", UIHelper.AccentGreen);
            btnEdit = UIHelper.CreateActionButton("Edit", UIHelper.AccentOrange);
            btnDelete = UIHelper.CreateActionButton("Delete", UIHelper.AccentRed);
            btnPay = UIHelper.CreateActionButton("Mark Paid", Color.FromArgb(0, 150, 136));

            btnRefresh.Click += (s, e) => LoadData();
            btnAdd.Click += (s, e) => OpenAddDialog();
            btnEdit.Click += (s, e) => OpenEditDialog();
            btnDelete.Click += (s, e) => DeleteSelected();
            btnPay.Click += (s, e) => MarkPaid();

            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            var btnPrint = UIHelper.CreateActionButton("Print Invoice", Color.FromArgb(96, 125, 139));
            btnPrint.Click += (s, e) => PrintInvoice();
            flow.Controls.AddRange(new Control[] { cboFilter, lblTotal, btnRefresh, btnAdd, btnEdit, btnPay, btnPrint, btnDelete });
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
                var whereClause = filter == "All" ? "" : $"AND b.PaymentStatus = '{filter}'";
                var sql = $@"SELECT b.BillID AS ID,
                                    p.FullName AS Patient,
                                    b.Amount AS [Amount (EGP)],
                                    b.PaymentStatus AS Status,
                                    CONVERT(varchar, b.BillDate, 103) AS [Bill Date],
                                    CONVERT(varchar, b.PaymentDate, 103) AS [Payment Date],
                                    b.Description
                             FROM Billing b
                             JOIN Patients p ON b.PatientID = p.PatientID
                             WHERE 1=1 {whereClause}
                             ORDER BY b.BillDate DESC";
                var dt = DatabaseHelper.ExecuteQuery(sql);
                grid.DataSource = dt;

                decimal total = 0;
                foreach (System.Data.DataRow row in dt.Rows)
                    total += Convert.ToDecimal(row["Amount (EGP)"]);
                lblTotal.Text = $"Total: EGP {total:N2}";

                ColorStatusRows();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading billing: " + ex.Message, "Error",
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
                    "Paid"      => Color.FromArgb(56, 142, 60),
                    "Cancelled" => Color.FromArgb(198, 40, 40),
                    "Pending"   => Color.FromArgb(230, 81, 0),
                    _           => UIHelper.TextDark
                };
            }
        }

        private Bill? GetSelectedBill()
        {
            if (grid.SelectedRows.Count == 0) return null;
            var id = Convert.ToInt32(grid.SelectedRows[0].Cells["ID"].Value);
            var dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Billing WHERE BillID=@id",
                new SqlParameter("@id", id));
            if (dt.Rows.Count == 0) return null;
            var r = dt.Rows[0];
            return new Bill
            {
                BillID = id,
                PatientID = Convert.ToInt32(r["PatientID"]),
                AppointmentID = r["AppointmentID"] == DBNull.Value ? null : Convert.ToInt32(r["AppointmentID"]),
                Amount = Convert.ToDecimal(r["Amount"]),
                PaymentStatus = r["PaymentStatus"].ToString() ?? "",
                Description = r["Description"].ToString() ?? ""
            };
        }

        private void OpenAddDialog()
        {
            using var dlg = new AddBillDialog();
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void OpenEditDialog()
        {
            var b = GetSelectedBill();
            if (b == null) { MessageBox.Show("Please select a bill.", "Info"); return; }
            using var dlg = new AddBillDialog(b);
            if (dlg.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void MarkPaid()
        {
            if (grid.SelectedRows.Count == 0) { MessageBox.Show("Please select a bill.", "Info"); return; }
            var id = Convert.ToInt32(grid.SelectedRows[0].Cells["ID"].Value);
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE Billing SET PaymentStatus='Paid', PaymentDate=CAST(GETDATE() AS DATE) WHERE BillID=@id",
                new SqlParameter("@id", id));
            LoadData();
        }

        private void DeleteSelected()
        {
            if (grid.SelectedRows.Count == 0) { MessageBox.Show("Please select a bill.", "Info"); return; }
            if (MessageBox.Show("Delete this bill?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            var id = Convert.ToInt32(grid.SelectedRows[0].Cells["ID"].Value);
            DatabaseHelper.ExecuteNonQuery("DELETE FROM Billing WHERE BillID=@id", new SqlParameter("@id", id));
            LoadData();
        }

        private void PrintInvoice()
        {
            if (grid.SelectedRows.Count == 0) { MessageBox.Show("Please select a bill.", "Info"); return; }
            
            var row = grid.SelectedRows[0];
            var id = row.Cells["ID"].Value.ToString();
            var patient = row.Cells["Patient"].Value.ToString();
            var amount = row.Cells["Amount (EGP)"].Value.ToString();
            var status = row.Cells["Status"].Value.ToString();
            var date = row.Cells["Bill Date"].Value.ToString();
            
            var invoiceText = $"--- CLINIC INVOICE ---\n\n" +
                              $"Invoice ID: {id}\n" +
                              $"Date: {date}\n" +
                              $"Patient: {patient}\n" +
                              $"Amount: EGP {amount}\n" +
                              $"Status: {status}\n\n" +
                              $"Thank you for trusting our clinic!";
                              
            MessageBox.Show(invoiceText, "Invoice Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
