using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BoardingHouseGUI
{
    static class MoveOutPage
    {
        // Small helper so the dropdown can hold the tenant details
        class TenantItem
        {
            public int Id;
            public string Name;
            public string Room;
            public decimal Rent;
            public DateTime MoveIn;

            public override string ToString() { return Name + "  (Room " + Room + ")"; }
        }

        public static void Show(Panel contentPanel)
        {
            contentPanel.Controls.Clear();

            // ---------- Title ----------
            Label title = new Label();
            title.Text = "Move Out";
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
                        "SELECT t.tenant_id, t.full_name, t.monthly_rent, t.move_in_date, r.room_number " +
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
                            item.MoveIn = Convert.ToDateTime(reader["move_in_date"]);
                            cboTenant.Items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }

            // ---------- Tenant info ----------
            Label lblInfo = new Label();
            lblInfo.AutoSize = true;
            lblInfo.ForeColor = Color.FromArgb(52, 78, 65);
            lblInfo.Location = new Point(300, 140);

            Label lblUnpaid = new Label();
            lblUnpaid.AutoSize = true;
            lblUnpaid.ForeColor = Color.FromArgb(150, 70, 60);
            lblUnpaid.Location = new Point(300, 180);

            // ---------- Move-out Date ----------
            Label lblDate = new Label();
            lblDate.Text = "Move-out Date";
            lblDate.AutoSize = true;
            lblDate.Location = new Point(30, 235);

            DateTimePicker dtpMoveOut = new DateTimePicker();
            dtpMoveOut.Format = DateTimePickerFormat.Short;
            dtpMoveOut.Width = 300;
            dtpMoveOut.Location = new Point(300, 230);

            // ---------- Move Out Button ----------
            Button btnMoveOut = new Button();
            btnMoveOut.Text = "Move Out Tenant";
            btnMoveOut.Size = new Size(200, 50);
            btnMoveOut.Location = new Point(300, 290);
            btnMoveOut.FlatStyle = FlatStyle.Flat;
            btnMoveOut.FlatAppearance.BorderSize = 0;
            btnMoveOut.BackColor = Color.FromArgb(150, 70, 60);
            btnMoveOut.ForeColor = Color.White;
            btnMoveOut.Cursor = Cursors.Hand;

            // ---------- Recent Move-outs ----------
            Label lblRecent = new Label();
            lblRecent.Text = "Recent Move-outs";
            lblRecent.AutoSize = true;
            lblRecent.Location = new Point(30, 375);

            ListBox lstRecent = new ListBox();
            lstRecent.Location = new Point(30, 410);
            lstRecent.Size = new Size(700, 180);

            LoadRecent(lstRecent);

            // ---------- Show details and estimated unpaid balance ----------
            Action updateInfo = () =>
            {
                TenantItem tenant = cboTenant.SelectedItem as TenantItem;
                if (tenant == null)
                {
                    lblInfo.Text = "";
                    lblUnpaid.Text = "";
                    return;
                }

                lblInfo.Text = "Moved in: " + tenant.MoveIn.ToString("MMM dd, yyyy") +
                               "   |   Rent: " + tenant.Rent.ToString("N2");

                decimal unpaid = GetUnpaid(tenant, dtpMoveOut.Value.Date);
                lblUnpaid.Text = unpaid > 0
                    ? "Estimated unpaid balance: " + unpaid.ToString("N2")
                    : "No unpaid balance.";
            };

            cboTenant.SelectedIndexChanged += (s, e) => updateInfo();
            dtpMoveOut.ValueChanged += (s, e) => updateInfo();

            // ---------- Move out ----------
            btnMoveOut.Click += (s, e) =>
            {
                TenantItem tenant = cboTenant.SelectedItem as TenantItem;

                if (tenant == null)
                {
                    MessageBox.Show("Please select a tenant.");
                    return;
                }
                if (dtpMoveOut.Value.Date < tenant.MoveIn.Date)
                {
                    MessageBox.Show("Move-out date can't be before the move-in date.");
                    return;
                }

                decimal unpaid = GetUnpaid(tenant, dtpMoveOut.Value.Date);
                string message = "Move out " + tenant.Name + " from Room " + tenant.Room + "?";

                if (unpaid > 0)
                    message += "\n\nThis tenant still has an estimated unpaid balance of " + unpaid.ToString("N2") + ".";

                if (MessageBox.Show(message, "Confirm Move Out",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                try
                {
                    using (MySqlConnection conn = Database.GetConnection())
                    {
                        conn.Open();

                        MySqlCommand update = new MySqlCommand(
                            "UPDATE tenants SET is_active = 0, move_out_date = @date " +
                            "WHERE tenant_id = @id", conn);
                        update.Parameters.AddWithValue("@date", dtpMoveOut.Value.Date);
                        update.Parameters.AddWithValue("@id", tenant.Id);
                        update.ExecuteNonQuery();
                    }

                    MessageBox.Show(tenant.Name + " has moved out. Room " + tenant.Room + " now has a free bed.");

                    // Reload the page so the lists refresh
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
            contentPanel.Controls.Add(lblInfo);
            contentPanel.Controls.Add(lblUnpaid);
            contentPanel.Controls.Add(lblDate);
            contentPanel.Controls.Add(dtpMoveOut);
            contentPanel.Controls.Add(btnMoveOut);
            contentPanel.Controls.Add(lblRecent);
            contentPanel.Controls.Add(lstRecent);
        }

        // Estimated unpaid = (months from move-in to move-out x rent) - total paid
        static decimal GetUnpaid(TenantItem tenant, DateTime moveOutDate)
        {
            int months = (moveOutDate.Year - tenant.MoveIn.Year) * 12
                       + moveOutDate.Month - tenant.MoveIn.Month + 1;
            if (months < 0) months = 0;

            decimal owed = months * tenant.Rent;
            decimal paid = 0;

            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand(
                        "SELECT COALESCE(SUM(amount), 0) FROM payments WHERE tenant_id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", tenant.Id);
                    paid = Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }

            return owed - paid;
        }

        // Last 10 tenants who moved out
        static void LoadRecent(ListBox list)
        {
            list.Items.Clear();

            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql =
                        "SELECT t.full_name, r.room_number, t.move_out_date " +
                        "FROM tenants t JOIN rooms r ON r.room_id = t.room_id " +
                        "WHERE t.is_active = 0 ORDER BY t.move_out_date DESC LIMIT 10";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string date = reader["move_out_date"] == DBNull.Value
                                ? "-"
                                : Convert.ToDateTime(reader["move_out_date"]).ToString("MMM dd, yyyy");

                            list.Items.Add(reader["full_name"] + "  |  Room " + reader["room_number"] + "  |  left " + date);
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