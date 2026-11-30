using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BoardingHouseGUI
{
    static class MoveOutPage
    {
        static readonly Color Green      = Color.FromArgb(52, 78, 65);
        static readonly Color GreenSoft  = Color.FromArgb(233, 240, 236);
        static readonly Color PageBg     = Color.FromArgb(243, 246, 244);
        static readonly Color CardBorder = Color.FromArgb(222, 229, 225);
        static readonly Color Muted      = Color.FromArgb(115, 130, 122);
        static readonly Color Danger     = Color.FromArgb(150, 70, 60);
        static readonly Color DangerHover = Color.FromArgb(175, 85, 74);
        static readonly Color DangerSoft = Color.FromArgb(251, 235, 235);

        // Dropdown item: holds the tenant details
        class TenantItem
        {
            public int Id;
            public string Name, Room;
            public decimal Rent;
            public DateTime MoveIn;

            public override string ToString() { return Name + "  (Room " + Room + ")"; }
        }

        public static void Show(Panel contentPanel)
        {
            contentPanel.Controls.Clear();
            contentPanel.BackColor = PageBg;

            // ---------- Root layout: header row + body row ----------
            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 2;
            root.Padding = new Padding(40, 30, 40, 30);
            root.BackColor = PageBg;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // ---------- Header ----------
            FlowLayoutPanel header = new FlowLayoutPanel();
            header.Dock = DockStyle.Fill;
            header.FlowDirection = FlowDirection.TopDown;
            header.WrapContents = false;
            header.AutoSize = true;
            header.Margin = new Padding(0, 0, 0, 20);

            Label subtitle = new Label();
            subtitle.Text = "Move a tenant out, check any unpaid balance, and see who left recently.";
            subtitle.Font = new Font("Segoe UI", 10.5f);
            subtitle.ForeColor = Muted;
            subtitle.AutoSize = true;
            subtitle.Margin = new Padding(2, 2, 0, 0);

            header.Controls.Add(TitleLabel("Move Out", 26));
            header.Controls.Add(subtitle);

            // ---------- Body: form card (left) + list card (right) ----------
            TableLayoutPanel body = new TableLayoutPanel();
            body.Dock = DockStyle.Fill;
            body.ColumnCount = 2;
            body.RowCount = 1;
            body.BackColor = PageBg;
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // ===== Form card =====
            Panel formCard = MakeCard();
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

            ComboBox cboTenant = Input(new ComboBox());
            cboTenant.DropDownStyle = ComboBoxStyle.DropDownList;
            LoadTenants(cboTenant);

            // Info boxes (only visible once a tenant is picked)
            Label lblInfo = InfoBox(Green, GreenSoft);
            Label lblUnpaid = InfoBox(Danger, DangerSoft);
            lblUnpaid.Margin = new Padding(0, 10, 0, 0);

            DateTimePicker dtpMoveOut = Input(new DateTimePicker());
            dtpMoveOut.Format = DateTimePickerFormat.Short;

            Button btnMoveOut = new Button();
            btnMoveOut.Text = "Move Out Tenant";
            btnMoveOut.Font = new Font("Segoe UI Semibold", 11);
            btnMoveOut.AutoSize = false;
            btnMoveOut.Size = new Size(200, 44);
            btnMoveOut.Anchor = AnchorStyles.Left;
            btnMoveOut.Margin = new Padding(0, 24, 0, 0);
            btnMoveOut.FlatStyle = FlatStyle.Flat;
            btnMoveOut.FlatAppearance.BorderSize = 0;
            btnMoveOut.BackColor = Danger;
            btnMoveOut.ForeColor = Color.White;
            btnMoveOut.Cursor = Cursors.Hand;
            btnMoveOut.MouseEnter += (s, e) => btnMoveOut.BackColor = DangerHover;
            btnMoveOut.MouseLeave += (s, e) => btnMoveOut.BackColor = Danger;

            form.Controls.AddRange(new Control[] {
                formTitle,
                FieldLabel("Tenant"), cboTenant,
                lblInfo, lblUnpaid,
                FieldLabel("Move-out Date"), dtpMoveOut,
                btnMoveOut });

            // Hint when there are no active tenants
            if (cboTenant.Items.Count == 0)
            {
                Label none = new Label();
                none.Text = "No active tenants to move out.";
                none.Font = new Font("Segoe UI", 9.5f);
                none.ForeColor = Danger;
                none.AutoSize = true;
                none.Margin = new Padding(0, 6, 0, 0);
                form.Controls.Add(none);
                form.Controls.SetChildIndex(none, 3);
            }

            formCard.Controls.Add(form);

            // ===== List card (fills the right side) =====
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

            TableLayoutPanel listHeader = new TableLayoutPanel();
            listHeader.Dock = DockStyle.Fill;
            listHeader.AutoSize = true;
            listHeader.ColumnCount = 2;
            listHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            listHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            listHeader.Margin = new Padding(0, 0, 0, 12);
            listHeader.BackColor = Color.White;

            Label lblCount = new Label();
            lblCount.Font = new Font("Segoe UI", 10.5f);
            lblCount.ForeColor = Muted;
            lblCount.AutoSize = true;
            lblCount.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            lblCount.Margin = new Padding(0, 0, 0, 3);

            listHeader.Controls.Add(TitleLabel("Recent Move-outs", 16), 0, 0);
            listHeader.Controls.Add(lblCount, 1, 0);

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

            // Trick to make rows taller
            ImageList rowHeight = new ImageList();
            rowHeight.ImageSize = new Size(1, 42);
            lstRecent.SmallImageList = rowHeight;

            foreach (string col in new string[] { "Tenant", "Room", "Date Left" })
                lstRecent.Columns.Add(col, 120);

            // Make the columns stretch with the window
            lstRecent.Resize += (s, e) =>
            {
                int w = lstRecent.ClientSize.Width;
                if (w <= 0) return;

                lstRecent.Columns[0].Width = (int)(w * 0.45);
                lstRecent.Columns[1].Width = (int)(w * 0.22);
                lstRecent.Columns[2].Width = w - lstRecent.Columns[0].Width - lstRecent.Columns[1].Width - 2;
            };

            listLayout.Controls.Add(listHeader, 0, 0);
            listLayout.Controls.Add(lstRecent, 0, 1);
            listCard.Controls.Add(listLayout);

            LoadRecent(lstRecent, lblCount);

            // ---------- Show details and estimated unpaid balance ----------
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
                lblUnpaid.ForeColor = unpaid > 0 ? Danger : Green;
                lblUnpaid.BackColor = unpaid > 0 ? DangerSoft : GreenSoft;

                lblInfo.Visible = true;
                lblUnpaid.Visible = true;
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

                    Show(contentPanel);        // reload the page so the lists refresh
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            };

            // ---------- Assemble ----------
            body.Controls.Add(formCard, 0, 0);
            body.Controls.Add(listCard, 1, 0);

            root.Controls.Add(header, 0, 0);
            root.Controls.Add(body, 0, 1);

            contentPanel.Controls.Add(root);
        }

        // ---------- Helpers ----------
        static Panel MakeCard()
        {
            Panel card = new Panel();
            card.Dock = DockStyle.Fill;
            card.BackColor = Color.White;
            card.Padding = new Padding(28);
            card.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(CardBorder))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
            return card;
        }

        static Label TitleLabel(string text, float size)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Georgia", size, FontStyle.Italic);
            lbl.ForeColor = Green;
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
            lbl.ForeColor = Green;
            lbl.Margin = new Padding(0, 14, 0, 6);
            return lbl;
        }

        // Common look for all the form inputs
        static T Input<T>(T control) where T : Control
        {
            control.Font = new Font("Segoe UI", 12);
            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(0);
            return control;
        }

        // Coloured box for the tenant details and the unpaid balance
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

        // Fills the dropdown with active tenants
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
        static void LoadRecent(ListView list, Label countLabel)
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

                countLabel.Text = list.Items.Count + (list.Items.Count == 1 ? " tenant" : " tenants");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
    }
}
