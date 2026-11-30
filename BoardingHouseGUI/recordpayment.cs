using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BoardingHouseGUI
{
    static class RecordPaymentPage
    {
        // Small helper so the dropdown can hold the tenant id, name, room and rent
        class TenantItem
        {
            public int Id;
            public string Name;
            public string Room;
            public decimal Rent;

            public override string ToString() { return Name + "  (Room " + Room + ")"; }
        }

        public static void Show(Panel contentPanel)
        {
            contentPanel.Controls.Clear();

            // ---------- Title ----------
            Label title = new Label();
            title.Text = "Record Payment";
            title.Font = new Font("Georgia", 20, FontStyle.Italic);
            title.ForeColor = Color.FromArgb(52, 78, 65);
            title.AutoSize = true;
            title.Location = new Point(30, 20);

            // ---------- Tenant ----------
            Label lblTenant = new Label();
            lblTenant.Text = "Tenant";
            lblTenant.AutoSize = true;
            lblTenant.Location = new Point(30, 95);

            ComboBox cboTenant = new ComboBox();
            cboTenant.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTenant.Width = 300;
            cboTenant.Location = new Point(300, 90);

            // Load active tenants
            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql =
                        "SELECT t.tenant_id, t.full_name, t.monthly_rent, r.room_number " +
                        "FROM tenants t JOIN rooms r ON r.room_id = t.room_id " +
                        "WHERE t.is_active = 1 ORDER BY t.full_name";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TenantItem item = new TenantItem();
                            item.Id = Convert.ToInt32(reader["tenant_id"]);
                            item.Name = reader["full_name"].ToString();
                            item.Room = reader["room_number"].ToString();
                            item.Rent = Convert.ToDecimal(reader["monthly_rent"]);
                            cboTenant.Items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }

            // ---------- Month being paid ----------
            Label lblMonth = new Label();
            lblMonth.Text = "Payment for Month";
            lblMonth.AutoSize = true;
            lblMonth.Location = new Point(30, 145);

            DateTimePicker dtpMonth = new DateTimePicker();
            dtpMonth.Format = DateTimePickerFormat.Custom;
            dtpMonth.CustomFormat = "MMMM yyyy";
            dtpMonth.ShowUpDown = true;
            dtpMonth.Width = 300;
            dtpMonth.Location = new Point(300, 140);

            // ---------- Rent / Paid / Balance ----------
            Label lblBalance = new Label();
            lblBalance.AutoSize = true;
            lblBalance.ForeColor = Color.FromArgb(52, 78, 65);
            lblBalance.Location = new Point(300, 190);

            // ---------- Amount ----------
            Label lblAmount = new Label();
            lblAmount.Text = "Amount";
            lblAmount.AutoSize = true;
            lblAmount.Location = new Point(30, 245);

            NumericUpDown numAmount = new NumericUpDown();
            numAmount.Maximum = 1000000;
            numAmount.DecimalPlaces = 2;
            numAmount.Width = 300;
            numAmount.Location = new Point(300, 240);

            // ---------- Payment Method ----------
            Label lblMethod = new Label();
            lblMethod.Text = "Payment Method";
            lblMethod.AutoSize = true;
            lblMethod.Location = new Point(30, 295);

            ComboBox cboMethod = new ComboBox();
            cboMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMethod.Width = 300;
            cboMethod.Location = new Point(300, 290);
            cboMethod.Items.Add("Cash");
            cboMethod.Items.Add("GCash");
            cboMethod.Items.Add("Bank Transfer");
            cboMethod.SelectedIndex = 0;

            // ---------- Date Paid ----------
            Label lblDate = new Label();
            lblDate.Text = "Date Paid";
            lblDate.AutoSize = true;
            lblDate.Location = new Point(30, 345);

            DateTimePicker dtpPaid = new DateTimePicker();
            dtpPaid.Format = DateTimePickerFormat.Short;
            dtpPaid.Width = 300;
            dtpPaid.Location = new Point(300, 340);

            // ---------- Save Button ----------
            Button btnSave = new Button();
            btnSave.Text = "Save Payment";
            btnSave.Size = new Size(180, 50);
            btnSave.Location = new Point(300, 400);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.BackColor = Color.FromArgb(52, 78, 65);
            btnSave.ForeColor = Color.White;
            btnSave.Cursor = Cursors.Hand;

            // ---------- Recent Payments ----------
            Label lblRecent = new Label();
            lblRecent.Text = "Recent Payments";
            lblRecent.AutoSize = true;
            lblRecent.Location = new Point(30, 475);

            ListBox lstRecent = new ListBox();
            lstRecent.Location = new Point(30, 510);
            lstRecent.Size = new Size(700, 180);

            LoadRecent(lstRecent);

            // ---------- Update the balance label when tenant or month changes ----------
            Action updateBalance = () =>
            {
                TenantItem tenant = cboTenant.SelectedItem as TenantItem;
                if (tenant == null)
                {
                    lblBalance.Text = "";
                    return;
                }

                DateTime month = new DateTime(dtpMonth.Value.Year, dtpMonth.Value.Month, 1);
                decimal paid = GetPaid(tenant.Id, month);
                decimal balance = tenant.Rent - paid;

                lblBalance.Text = "Rent: " + tenant.Rent.ToString("N2") +
                                  "   |   Paid: " + paid.ToString("N2") +
                                  "   |   Balance: " + balance.ToString("N2");

                numAmount.Value = balance > 0 ? balance : 0;
            };

            cboTenant.SelectedIndexChanged += (s, e) => updateBalance();
            dtpMonth.ValueChanged += (s, e) => updateBalance();

            // ---------- Save ----------
            btnSave.Click += (s, e) =>
            {
                TenantItem tenant = cboTenant.SelectedItem as TenantItem;

                if (tenant == null)
                {
                    MessageBox.Show("Please select a tenant.");
                    return;
                }
                if (numAmount.Value <= 0)
                {
                    MessageBox.Show("Amount must be greater than 0.");
                    return;
                }

                DateTime month = new DateTime(dtpMonth.Value.Year, dtpMonth.Value.Month, 1);
                decimal balance = tenant.Rent - GetPaid(tenant.Id, month);

                // Warn if the amount is more than what is owed
                if (numAmount.Value > balance)
                {
                    DialogResult answer = MessageBox.Show(
                        "This is more than the balance (" + balance.ToString("N2") + "). Save anyway?",
                        "Overpayment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (answer != DialogResult.Yes)
                        return;
                }

                try
                {
                    using (MySqlConnection conn = Database.GetConnection())
                    {
                        conn.Open();

                        MySqlCommand insert = new MySqlCommand(
                            "INSERT INTO payments " +
                            "(tenant_id, amount, payment_date, month_covered, method) " +
                            "VALUES (@tenant, @amount, @paid, @month, @method)", conn);
                        insert.Parameters.AddWithValue("@tenant", tenant.Id);
                        insert.Parameters.AddWithValue("@amount", numAmount.Value);
                        insert.Parameters.AddWithValue("@paid", dtpPaid.Value.Date);
                        insert.Parameters.AddWithValue("@month", month);
                        insert.Parameters.AddWithValue("@method", cboMethod.Text);
                        insert.ExecuteNonQuery();
                    }

                    MessageBox.Show("Payment recorded for " + tenant.Name + ".");

                    // Reload the page so everything refreshes
                    Show(contentPanel);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            };

            // ---------- Add everything to the content panel ----------
            contentPanel.Controls.Add(title);
            contentPanel.Controls.Add(lblTenant);
            contentPanel.Controls.Add(cboTenant);
            contentPanel.Controls.Add(lblMonth);
            contentPanel.Controls.Add(dtpMonth);
            contentPanel.Controls.Add(lblBalance);
            contentPanel.Controls.Add(lblAmount);
            contentPanel.Controls.Add(numAmount);
            contentPanel.Controls.Add(lblMethod);
            contentPanel.Controls.Add(cboMethod);
            contentPanel.Controls.Add(lblDate);
            contentPanel.Controls.Add(dtpPaid);
            contentPanel.Controls.Add(btnSave);
            contentPanel.Controls.Add(lblRecent);
            contentPanel.Controls.Add(lstRecent);
        }

        // Total already paid by a tenant for one month
        static decimal GetPaid(int tenantId, DateTime month)
        {
            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand(
                        "SELECT COALESCE(SUM(amount), 0) FROM payments " +
                        "WHERE tenant_id = @tenant AND month_covered = @month", conn);
                    cmd.Parameters.AddWithValue("@tenant", tenantId);
                    cmd.Parameters.AddWithValue("@month", month);

                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
                return 0;
            }
        }

        // Last 10 payments
        static void LoadRecent(ListBox list)
        {
            list.Items.Clear();

            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql =
                        "SELECT p.payment_date, t.full_name, p.amount, p.month_covered, p.method " +
                        "FROM payments p JOIN tenants t ON t.tenant_id = p.tenant_id " +
                        "ORDER BY p.payment_id DESC LIMIT 10";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Items.Add(
                                Convert.ToDateTime(reader["payment_date"]).ToString("MMM dd, yyyy") +
                                "  |  " + reader["full_name"] +
                                "  |  " + Convert.ToDecimal(reader["amount"]).ToString("N2") +
                                "  |  for " + Convert.ToDateTime(reader["month_covered"]).ToString("MMM yyyy") +
                                "  |  " + reader["method"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
    }
}