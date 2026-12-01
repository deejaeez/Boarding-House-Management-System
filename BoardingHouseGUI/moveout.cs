using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BoardingHouseGUI
{
    static class MoveOutPage
    {
        class TenantItem
        {
            public int Id;
            public string Name, Room;
            public decimal Rent;
            public DateTime MoveIn;

            public override string ToString()
            {
                return Name + "  (Room " + Room + ")";
            }
        }

        public static void Show(Panel contentPanel)
        {
            contentPanel.Controls.Clear();
            contentPanel.BackColor = Color.FromArgb(243, 246, 244);

            // Root layout
            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 2;
            root.Padding = new Padding(40, 30, 40, 30);
            root.BackColor = Color.FromArgb(243, 246, 244);
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Header
            FlowLayoutPanel header = new FlowLayoutPanel();
            header.Dock = DockStyle.Fill;
            header.FlowDirection = FlowDirection.TopDown;
            header.WrapContents = false;
            header.AutoSize = true;
            header.Margin = new Padding(0, 0, 0, 20);

            Label subtitle = new Label();
            subtitle.Text = "Move a tenant out, check any unpaid balance, and see who left recently.";
            subtitle.Font = new Font("Segoe UI", 10.5f);
            subtitle.ForeColor = Color.FromArgb(115, 130, 122);
            subtitle.AutoSize = true;
            subtitle.Margin = new Padding(2, 2, 0, 0);

            header.Controls.Add(TitleLabel("Move Out", 26));
            header.Controls.Add(subtitle);

            // Body: move-out form on the left, history on the right
            TableLayoutPanel body = new TableLayoutPanel();
            body.Dock = DockStyle.Fill;
            body.ColumnCount = 2;
            body.RowCount = 1;
            body.BackColor = Color.FromArgb(243, 246, 244);
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Form card fits the height of its contents
            Panel formCard = MakeCard();
            formCard.Dock = DockStyle.Top;
            formCard.AutoSize = true;
            formCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            formCard.Margin = new Padding(0, 0, 14, 0);
            formCard.AutoScroll = true;

            TableLayoutPanel form = new TableLayoutPanel();
            form.Dock = DockStyle.Top;
            form.AutoSize = true;
            form.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            form.ColumnCount = 1;
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            form.BackColor = Color.White;

            Label formTitle = TitleLabel("Tenant Move-out", 16);
            formTitle.Margin = new Padding(0, 0, 0, 4);

            ComboBox cboTenant = new ComboBox();
            cboTenant.Font = new Font("Segoe UI", 12);
            cboTenant.Dock = DockStyle.Fill;
            cboTenant.Margin = new Padding(0);
            cboTenant.DropDownStyle = ComboBoxStyle.DropDownList;
            LoadTenants(cboTenant);

            Label lblInfo = InfoBox(Color.FromArgb(52, 78, 65), Color.FromArgb(233, 240, 236));
            Label lblUnpaid = InfoBox(Color.FromArgb(150, 70, 60), Color.FromArgb(251, 235, 235));
            lblUnpaid.Margin = new Padding(0, 10, 0, 0);

            DateTimePicker dtpMoveOut = new DateTimePicker();
            dtpMoveOut.Font = new Font("Segoe UI", 12);
            dtpMoveOut.Dock = DockStyle.Fill;
            dtpMoveOut.Margin = new Padding(0);
            dtpMoveOut.Format = DateTimePickerFormat.Short;

            Button btnMoveOut = new Button();
            btnMoveOut.Text = "Move Out Tenant";
            btnMoveOut.Font = new Font("Segoe UI Semibold", 11);
            btnMoveOut.AutoSize = false;
            btnMoveOut.Size = new Size(200, 44);
            btnMoveOut.Anchor = AnchorStyles.Right;
            btnMoveOut.Margin = new Padding(0, 24, 0, 0);
            btnMoveOut.FlatStyle = FlatStyle.Flat;
            btnMoveOut.FlatAppearance.BorderSize = 0;
            btnMoveOut.BackColor = Color.FromArgb(150, 70, 60);
            btnMoveOut.ForeColor = Color.White;
            btnMoveOut.Cursor = Cursors.Hand;

            form.Controls.AddRange(new Control[] {
                formTitle,
                FieldLabel("Tenant"), cboTenant,
                lblInfo, lblUnpaid,
                FieldLabel("Move-out Date"), dtpMoveOut,
                btnMoveOut
            });

            // Message when there are no active tenants
            if (cboTenant.Items.Count == 0)
            {
                Label none = new Label();
                none.Text = "No active tenants to move out.";
                none.Font = new Font("Segoe UI", 9.5f);
                none.ForeColor = Color.FromArgb(150, 70, 60);
                none.AutoSize = true;
                none.Margin = new Padding(0, 6, 0, 0);
                form.Controls.Add(none);
                form.Controls.SetChildIndex(none, 3);
            }

            formCard.Controls.Add(form);

            // Recent move-outs history
            Panel listCard = MakeCard();
            listCard.Margin = new Padding(14, 0, 0, 0);

            TableLayoutPanel listLayout = new TableLayoutPanel();
            listLayout.Dock = DockStyle.Fill;
            listLayout.ColumnCount = 1;
            listLayout.RowCount = 2;
            listLayout.BackColor = Color.White;
            listLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            listLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            listLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label historyTitle = TitleLabel("Recent Move-outs", 16);
            historyTitle.Margin = new Padding(0, 0, 0, 12);

            ListView lstRecent = new ListView();
            lstRecent.Dock = DockStyle.Fill;
            lstRecent.View = View.Details;
            lstRecent.FullRowSelect = true;
            lstRecent.MultiSelect = false;
            lstRecent.BorderStyle = BorderStyle.None;
            lstRecent.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lstRecent.Font = new Font("Segoe UI", 11);
            lstRecent.BackColor = Color.White;
            lstRecent.Margin = new Padding(0);

            lstRecent.Columns.Add("Tenant", 350);
            lstRecent.Columns.Add("Room", 230);
            lstRecent.Columns.Add("Date Left", 260);

            listLayout.Controls.Add(historyTitle, 0, 0);
            listLayout.Controls.Add(lstRecent, 0, 1);
            listCard.Controls.Add(listLayout);

            LoadRecent(lstRecent);

            // Show tenant details and estimated unpaid balance
            Action updateInfo = () =>
            {
                TenantItem tenant = cboTenant.SelectedItem as TenantItem;
                if (tenant == null)
                {
                    lblInfo.Visible = false;
                    lblUnpaid.Visible = false;
                    return;
                }

                lblInfo.Text = "Moved in:  " + tenant.MoveIn.ToString("MMM dd, yyyy") + "\n" +
                               "Rent:  ₱" + tenant.Rent.ToString("N2");

                decimal unpaid = GetUnpaid(tenant, dtpMoveOut.Value.Date);
                lblUnpaid.Text = unpaid > 0
                    ? "Estimated unpaid balance:  ₱" + unpaid.ToString("N2")
                    : "No unpaid balance.";
                lblUnpaid.ForeColor = unpaid > 0
                    ? Color.FromArgb(150, 70, 60)
                    : Color.FromArgb(52, 78, 65);
                lblUnpaid.BackColor = unpaid > 0
                    ? Color.FromArgb(251, 235, 235)
                    : Color.FromArgb(233, 240, 236);

                lblInfo.Visible = true;
                lblUnpaid.Visible = true;
            };

            cboTenant.SelectedIndexChanged += (s, e) => updateInfo();
            dtpMoveOut.ValueChanged += (s, e) => updateInfo();

            // Move out tenant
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
                    Show(contentPanel);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            };

            // Assemble the page
            body.Controls.Add(formCard, 0, 0);
            body.Controls.Add(listCard, 1, 0);

            root.Controls.Add(header, 0, 0);
            root.Controls.Add(body, 0, 1);

            contentPanel.Controls.Add(root);
        }

        static Panel MakeCard()
        {
            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.BackColor = Color.White;
            card.Padding = new Padding(28);
            card.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Color.FromArgb(222, 229, 225)))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
            return card;
        }

        static Label TitleLabel(string text, float size)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Georgia", size, FontStyle.Italic);
            lbl.ForeColor = Color.FromArgb(52, 78, 65);
            lbl.AutoSize = true;
            lbl.Margin = new Padding(0);
            return lbl;
        }

        static Label FieldLabel(string text)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI Semibold", 10);
            lbl.ForeColor = Color.FromArgb(52, 78, 65);
            lbl.Margin = new Padding(0, 14, 0, 6);
            return lbl;
        }

        static Label InfoBox(Color text, Color back)
        {
            Label lbl = new Label();
            lbl.Dock = DockStyle.Fill;
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI Semibold", 10.5f);
            lbl.ForeColor = text;
            lbl.BackColor = back;
            lbl.Padding = new Padding(14, 10, 14, 10);
            lbl.Margin = new Padding(0, 14, 0, 0);
            lbl.Visible = false;
            return lbl;
        }

        static void LoadTenants(ComboBox cbo)
        {
            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand(
                        "SELECT t.tenant_id, t.full_name, t.monthly_rent, t.move_in_date, r.room_number " +
                        "FROM tenants t JOIN rooms r ON r.room_id = t.room_id " +
                        "WHERE t.is_active = 1 ORDER BY t.full_name", conn);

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
                            cbo.Items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        static void LoadRecent(ListView list)
        {
            list.Items.Clear();

            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand(
                        "SELECT t.full_name, r.room_number, t.move_out_date " +
                        "FROM tenants t JOIN rooms r ON r.room_id = t.room_id " +
                        "WHERE t.is_active = 0 ORDER BY t.move_out_date DESC LIMIT 50", conn);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string date = reader["move_out_date"] == DBNull.Value
                                ? "-"
                                : Convert.ToDateTime(reader["move_out_date"]).ToString("MMM dd, yyyy");

                            ListViewItem item = new ListViewItem(reader["full_name"].ToString());
                            item.SubItems.Add("Room " + reader["room_number"]);
                            item.SubItems.Add(date);
                            list.Items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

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

    }
}
