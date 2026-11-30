using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BoardingHouseGUI
{
    static class UnpaidBalancesPage
    {
        // One row of the report
        class Row
        {
            public string Name;
            public string Room;
            public decimal Rent;
            public int Months;
            public decimal Due;
            public decimal Paid;
            public decimal Balance;
        }

        public static void Show(Panel contentPanel)
        {
            contentPanel.Controls.Clear();

            // ---------- Title ----------
            Label title = new Label();
            title.Text = "Unpaid Balances";
            title.Font = new Font("Georgia", 20, FontStyle.Italic);
            title.ForeColor = Color.FromArgb(52, 78, 65);
            title.AutoSize = true;
            title.Location = new Point(30, 20);

            // ---------- Summary ----------
            Label lblSummary = new Label();
            lblSummary.AutoSize = true;
            lblSummary.ForeColor = Color.FromArgb(52, 78, 65);
            lblSummary.Location = new Point(30, 75);

            // ---------- List ----------
            ListView lvBalances = new ListView();
            lvBalances.View = View.Details;
            lvBalances.FullRowSelect = true;
            lvBalances.GridLines = true;
            lvBalances.Location = new Point(30, 115);
            lvBalances.Size = new Size(960, 450);

            lvBalances.Columns.Add("Tenant", 220);
            lvBalances.Columns.Add("Room", 100);
            lvBalances.Columns.Add("Monthly Rent", 130);
            lvBalances.Columns.Add("Months", 90);
            lvBalances.Columns.Add("Total Due", 130);
            lvBalances.Columns.Add("Paid", 130);
            lvBalances.Columns.Add("Balance", 140);

            LoadBalances(lvBalances, lblSummary);

            contentPanel.Controls.Add(title);
            contentPanel.Controls.Add(lblSummary);
            contentPanel.Controls.Add(lvBalances);
        }

        static void LoadBalances(ListView list, Label summary)
        {
            list.Items.Clear();

            List<Row> rows = new List<Row>();
            DateTime today = DateTime.Today;

            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql =
                        "SELECT t.full_name, r.room_number, t.monthly_rent, t.move_in_date, " +
                        "COALESCE((SELECT SUM(p.amount) FROM payments p " +
                        "          WHERE p.tenant_id = t.tenant_id), 0) AS paid " +
                        "FROM tenants t JOIN rooms r ON r.room_id = t.room_id " +
                        "WHERE t.is_active = 1";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime moveIn = Convert.ToDateTime(reader["move_in_date"]);

                            // Every calendar month from move-in up to this month counts as due
                            int months = (today.Year - moveIn.Year) * 12 + today.Month - moveIn.Month + 1;
                            if (months < 0) months = 0;

                            Row row = new Row();
                            row.Name = reader["full_name"].ToString();
                            row.Room = reader["room_number"].ToString();
                            row.Rent = Convert.ToDecimal(reader["monthly_rent"]);
                            row.Months = months;
                            row.Due = months * row.Rent;
                            row.Paid = Convert.ToDecimal(reader["paid"]);
                            row.Balance = row.Due - row.Paid;

                            if (row.Balance > 0)
                                rows.Add(row);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
                return;
            }

            // Biggest balance first
            rows.Sort((a, b) => b.Balance.CompareTo(a.Balance));

            decimal total = 0;

            foreach (Row row in rows)
            {
                ListViewItem item = new ListViewItem(row.Name);
                item.SubItems.Add("Room " + row.Room);
                item.SubItems.Add(row.Rent.ToString("N2"));
                item.SubItems.Add(row.Months.ToString());
                item.SubItems.Add(row.Due.ToString("N2"));
                item.SubItems.Add(row.Paid.ToString("N2"));
                item.SubItems.Add(row.Balance.ToString("N2"));

                // Shade tenants who are more than one month behind
                if (row.Balance > row.Rent)
                    item.BackColor = Color.FromArgb(240, 205, 200);

                list.Items.Add(item);
                total += row.Balance;
            }

            if (rows.Count == 0)
                summary.Text = "All tenants are fully paid.";
            else
                summary.Text = "Tenants with a balance: " + rows.Count +
                               "   |   Total unpaid: " + total.ToString("N2");
        }
    }
}