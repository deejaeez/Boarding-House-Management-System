using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BoardingHouseGUI
{
    static class AddTenantPage
    {

        class RoomItem
        {
            public int Id;
            public string Number;
            public decimal Rate;

            public override string ToString() { return "Room " + Number; }
        }

        class TenantRow
        {
            public int Id;
            public string Name;
            public string Contact;
            public decimal Rent;
            public DateTime MoveIn;
        }

        public static void Show(Panel contentPanel)
        {
            contentPanel.Controls.Clear();
            contentPanel.BackColor = Color.FromArgb(243, 246, 244);


            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 2;
            root.Padding = new Padding(40, 30, 40, 30);
            root.BackColor = Color.FromArgb(243, 246, 244);
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            FlowLayoutPanel header = new FlowLayoutPanel();
            header.Dock = DockStyle.Fill;
            header.FlowDirection = FlowDirection.TopDown;
            header.WrapContents = false;
            header.AutoSize = true;
            header.Margin = new Padding(0, 0, 0, 20);

            Label title = new Label();
            title.Text = "Add Tenant";
            title.Font = new Font("Georgia", 26, FontStyle.Italic);
            title.ForeColor = Color.FromArgb(52, 78, 65);
            title.AutoSize = true;
            title.Margin = new Padding(0);

            Label subtitle = new Label();
            subtitle.Text = "Register a new tenant and assign them to a room with a free bed.";
            subtitle.Font = new Font("Segoe UI", 10.5f);
            subtitle.ForeColor = Color.FromArgb(115, 130, 122);
            subtitle.AutoSize = true;
            subtitle.Margin = new Padding(2, 2, 0, 0);

            header.Controls.Add(title);
            header.Controls.Add(subtitle);

            TableLayoutPanel body = new TableLayoutPanel();
            body.Dock = DockStyle.Fill;
            body.ColumnCount = 2;
            body.RowCount = 1;
            body.BackColor = Color.FromArgb(243, 246, 244);
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Panel formCard = MakeCard();
            formCard.Margin = new Padding(0, 0, 14, 0);
            formCard.AutoScroll = true;                      // the CARD scrolls on small screens

            TableLayoutPanel form = new TableLayoutPanel();
            form.Dock = DockStyle.Top;                       // only as tall as its content
            form.AutoSize = true;
            form.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            form.ColumnCount = 1;
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            form.BackColor = Color.White;

            Label formTitle = new Label();
            formTitle.Text = "New Tenant";
            formTitle.Font = new Font("Georgia", 16, FontStyle.Italic);
            formTitle.ForeColor = Color.FromArgb(52, 78, 65);
            formTitle.AutoSize = true;
            formTitle.Margin = new Padding(0, 0, 0, 4);

            // ----- Full Name -----
            TextBox txtName = new TextBox();
            txtName.Font = new Font("Segoe UI", 12);
            txtName.Dock = DockStyle.Fill;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.PlaceholderText = "e.g. Juan Dela Cruz";
            txtName.Margin = new Padding(0);

            // ----- Contact Number -----
            TextBox txtContact = new TextBox();
            txtContact.Font = new Font("Segoe UI", 12);
            txtContact.Dock = DockStyle.Fill;
            txtContact.BorderStyle = BorderStyle.FixedSingle;
            txtContact.PlaceholderText = "e.g. 09123456789";
            txtContact.Margin = new Padding(0);

            // ----- Room -----
            ComboBox cboRoom = new ComboBox();
            cboRoom.Font = new Font("Segoe UI", 12);
            cboRoom.Dock = DockStyle.Fill;
            cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoom.Margin = new Padding(0);

            LoadRoomChoices(cboRoom);

            // ----- Monthly Rent -----
            NumericUpDown numRent = new NumericUpDown();
            numRent.Font = new Font("Segoe UI", 12);
            numRent.Dock = DockStyle.Fill;
            numRent.Maximum = 1000000;
            numRent.DecimalPlaces = 2;
            numRent.Increment = 100;
            numRent.ThousandsSeparator = true;
            numRent.Margin = new Padding(0);

            cboRoom.SelectedIndexChanged += (s, e) =>
            {
                RoomItem selected = cboRoom.SelectedItem as RoomItem;
                if (selected != null)
                    numRent.Value = Math.Min(numRent.Maximum, selected.Rate);
            };

            // ----- Move-in Date -----
            DateTimePicker dtpMoveIn = new DateTimePicker();
            dtpMoveIn.Font = new Font("Segoe UI", 12);
            dtpMoveIn.Dock = DockStyle.Fill;
            dtpMoveIn.Format = DateTimePickerFormat.Short;
            dtpMoveIn.Margin = new Padding(0);

            // ----- Save Button -----
            Button btnSave = new Button();
            btnSave.Text = "Save Tenant";
            btnSave.Font = new Font("Segoe UI Semibold", 11);
            btnSave.AutoSize = false;
            btnSave.Size = new Size(180, 44);
            btnSave.Margin = new Padding(0, 0, 10, 0);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.BackColor = Color.FromArgb(52, 78, 65);
            btnSave.ForeColor = Color.White;
            btnSave.Cursor = Cursors.Hand;

            FlowLayoutPanel formButtons = new FlowLayoutPanel();
            formButtons.Dock = DockStyle.Fill;
            formButtons.AutoSize = false;
            formButtons.WrapContents = false;
            formButtons.FlowDirection = FlowDirection.RightToLeft;
            formButtons.Margin = new Padding(0, 14, 0, 0);
            formButtons.BackColor = Color.White;
            formButtons.Controls.Add(btnSave);

            form.Controls.Add(formTitle);
            form.Controls.Add(FieldLabel("Full Name"));
            form.Controls.Add(txtName);
            form.Controls.Add(FieldLabel("Contact Number"));
            form.Controls.Add(txtContact);
            form.Controls.Add(FieldLabel("Room"));
            form.Controls.Add(cboRoom);

            if (cboRoom.Items.Count == 0)
            {
                Label noRooms = new Label();
                noRooms.Text = "No rooms with a free bed. Add a room first.";
                noRooms.Font = new Font("Segoe UI", 9.5f);
                noRooms.ForeColor = Color.FromArgb(185, 60, 60);
                noRooms.AutoSize = true;
                noRooms.Margin = new Padding(0, 6, 0, 0);
                form.Controls.Add(noRooms);
            }

            form.Controls.Add(FieldLabel("Monthly Rent (₱)"));
            form.Controls.Add(numRent);
            form.Controls.Add(FieldLabel("Move-in Date"));
            form.Controls.Add(dtpMoveIn);

            TableLayoutPanel formCardLayout = new TableLayoutPanel();
            formCardLayout.Dock = DockStyle.Fill;
            formCardLayout.ColumnCount = 1;
            formCardLayout.RowCount = 2;
            formCardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            formCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            formCardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            formCardLayout.BackColor = Color.White;
            formCardLayout.Controls.Add(form, 0, 0);
            formCardLayout.Controls.Add(formButtons, 0, 1);
            formCard.Controls.Add(formCardLayout);

            Panel listCard = MakeCard();
            listCard.Margin = new Padding(14, 0, 0, 0);

            TableLayoutPanel listLayout = new TableLayoutPanel();
            listLayout.Dock = DockStyle.Fill;
            listLayout.ColumnCount = 1;
            listLayout.RowCount = 3;
            listLayout.BackColor = Color.White;
            listLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            listLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            listLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));

            TableLayoutPanel listHeader = new TableLayoutPanel();
            listHeader.Dock = DockStyle.Fill;
            listHeader.AutoSize = true;
            listHeader.ColumnCount = 1;
            listHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            listHeader.Margin = new Padding(0, 0, 0, 12);
            listHeader.BackColor = Color.White;

            Label listTitle = new Label();
            listTitle.Text = "Current Tenants";
            listTitle.Font = new Font("Georgia", 16, FontStyle.Italic);
            listTitle.ForeColor = Color.FromArgb(52, 78, 65);
            listTitle.AutoSize = true;
            listTitle.Margin = new Padding(0);

            listHeader.Controls.Add(listTitle, 0, 0);

            ListView lstTenants = new ListView();
            lstTenants.Dock = DockStyle.Fill;
            lstTenants.View = View.Details;
            lstTenants.FullRowSelect = true;
            lstTenants.MultiSelect = false;
            lstTenants.HideSelection = false;
            lstTenants.BorderStyle = BorderStyle.None;
            lstTenants.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lstTenants.Font = new Font("Segoe UI", 11);
            lstTenants.BackColor = Color.White;
            lstTenants.Margin = new Padding(0);

            lstTenants.Columns.Add("Tenant", 200);
            lstTenants.Columns.Add("Room", 100);
            lstTenants.Columns.Add("Contact", 150);
            lstTenants.Columns.Add("Monthly Rent", 140);
            lstTenants.Columns.Add("Move-in", 130);

            // Divide the columns based on the available list width.
            lstTenants.Resize += (s, e) =>
            {
                int width = lstTenants.ClientSize.Width - 4;

                lstTenants.Columns[0].Width = (int)(width * 0.25);
                lstTenants.Columns[1].Width = (int)(width * 0.12);
                lstTenants.Columns[2].Width = (int)(width * 0.20);
                lstTenants.Columns[3].Width = (int)(width * 0.20);
                lstTenants.Columns[4].Width = width
                    - lstTenants.Columns[0].Width
                    - lstTenants.Columns[1].Width
                    - lstTenants.Columns[2].Width
                    - lstTenants.Columns[3].Width;
            };

            Button btnDelete = OutlineButton("Delete Selected", Color.FromArgb(185, 60, 60), 160);
            btnDelete.Height = 44;

            FlowLayoutPanel listButtons = new FlowLayoutPanel();
            listButtons.Dock = DockStyle.Fill;
            listButtons.AutoSize = false;
            listButtons.WrapContents = false;
            listButtons.FlowDirection = FlowDirection.RightToLeft;
            listButtons.Margin = new Padding(0, 14, 0, 0);
            listButtons.BackColor = Color.White;
            listButtons.Controls.Add(btnDelete);
         

            listLayout.Controls.Add(listHeader, 0, 0);
            listLayout.Controls.Add(lstTenants, 0, 1);
            listLayout.Controls.Add(listButtons, 0, 2);
            listCard.Controls.Add(listLayout);

            LoadTenants(lstTenants);

            btnDelete.Click += (s, e) =>
            {
                if (lstTenants.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Please select a tenant from the list first.");
                    return;
                }

                TenantRow selectedTenant = (TenantRow)lstTenants.SelectedItems[0].Tag;

                DialogResult answer = MessageBox.Show(
                    "Are you sure you want to delete " + selectedTenant.Name + "?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (answer != DialogResult.Yes) return;

                try
                {
                    using (MySqlConnection conn = Database.GetConnection())
                    {
                        conn.Open();

                        MySqlCommand delete = new MySqlCommand(
                            "UPDATE tenants SET is_active = 0 WHERE tenant_id = @id", conn);
                        delete.Parameters.AddWithValue("@id", selectedTenant.Id);
                        delete.ExecuteNonQuery();
                    }

                    LoadTenants(lstTenants);
                    MessageBox.Show("Tenant deleted.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            };

            btnSave.Click += (s, e) =>
            {
                RoomItem room = cboRoom.SelectedItem as RoomItem;

                if (txtName.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter the tenant's name.");
                    return;
                }
                if (txtContact.Text.Trim() == "")
                {
                    MessageBox.Show("Please enter a contact number.");
                    return;
                }
                if (room == null)
                {
                    MessageBox.Show("Please select a room.");
                    return;
                }

                try
                {
                    using (MySqlConnection conn = Database.GetConnection())
                    {
                        conn.Open();

                        MySqlCommand insert = new MySqlCommand(
                            "INSERT INTO tenants " +
                            "(full_name, contact_number, room_id, move_in_date, monthly_rent) " +
                            "VALUES (@name, @contact, @room, @date, @rent)", conn);
                        insert.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        insert.Parameters.AddWithValue("@contact", txtContact.Text.Trim());
                        insert.Parameters.AddWithValue("@room", room.Id);
                        insert.Parameters.AddWithValue("@date", dtpMoveIn.Value.Date);
                        insert.Parameters.AddWithValue("@rent", numRent.Value);
                        insert.ExecuteNonQuery();
                    }

                    MessageBox.Show("Tenant added to Room " + room.Number + ".");

                    Show(contentPanel);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            };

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
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                }
            };
            return card;
        }

        static Label FieldLabel(string text)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI Semibold", 10);
            lbl.ForeColor = Color.FromArgb(52, 78, 65);
            lbl.Margin = new Padding(0, 18, 0, 6);
            return lbl;
        }

        static Button OutlineButton(string text, Color accent, int width)
        {
            Button b = new Button();
            b.Text = text;
            b.Font = new Font("Segoe UI Semibold", 10.5f);
            b.AutoSize = false;
            b.Size = new Size(width, 40);
            b.Margin = new Padding(0, 0, 10, 0);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = accent;
            b.BackColor = Color.White;
            b.ForeColor = accent;
            b.Cursor = Cursors.Hand;
            return b;
        }

        static void LoadRoomChoices(ComboBox cbo)
        {
            cbo.Items.Clear();

            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql =
                        "SELECT r.room_id, r.room_number, r.monthly_rate FROM rooms r " +
                        "WHERE r.capacity > (SELECT COUNT(*) FROM tenants t " +
                        "WHERE t.room_id = r.room_id AND t.is_active = 1) " +
                        "ORDER BY r.room_number";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            RoomItem item = new RoomItem();
                            item.Id = Convert.ToInt32(reader["room_id"]);
                            item.Number = reader["room_number"].ToString();
                            item.Rate = Convert.ToDecimal(reader["monthly_rate"]);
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

        static void LoadTenants(ListView list)
        {
            list.Items.Clear();

            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql =
                        "SELECT t.tenant_id, t.full_name, r.room_number, " +
                        "t.contact_number, t.monthly_rent, t.move_in_date " +
                        "FROM tenants t JOIN rooms r ON r.room_id = t.room_id " +
                        "WHERE t.is_active = 1 " +
                        "ORDER BY t.full_name";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TenantRow t = new TenantRow();
                            t.Id = Convert.ToInt32(reader["tenant_id"]);
                            t.Name = reader["full_name"].ToString();
                            t.Contact = reader["contact_number"].ToString();
                            t.Rent = Convert.ToDecimal(reader["monthly_rent"]);
                            t.MoveIn = Convert.ToDateTime(reader["move_in_date"]);

                            ListViewItem item = new ListViewItem(t.Name);
                            item.Tag = t;
                            item.SubItems.Add("Room " + reader["room_number"]);
                            item.SubItems.Add(t.Contact);
                            item.SubItems.Add("₱" + t.Rent.ToString("N2"));
                            item.SubItems.Add(t.MoveIn.ToString("MMM dd, yyyy"));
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
    }
}
