using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BoardingHouseGUI
{
    static class AddTenantPage
    {
        static readonly Color Green      = Color.FromArgb(52, 78, 65);
        static readonly Color GreenHover = Color.FromArgb(72, 104, 88);
        static readonly Color GreenSoft  = Color.FromArgb(233, 240, 236);
        static readonly Color PageBg     = Color.FromArgb(243, 246, 244);
        static readonly Color CardBorder = Color.FromArgb(222, 229, 225);
        static readonly Color Muted      = Color.FromArgb(115, 130, 122);
        static readonly Color Danger     = Color.FromArgb(185, 60, 60);

        // Small helper so the dropdown can hold the room id, number and rate
        class RoomItem
        {
            public int Id;
            public string Number;
            public decimal Rate;

            public override string ToString() { return "Room " + Number; }
        }

        // Stored in each ListView row so we know which tenant is selected
        class TenantRow
        {
            public int Id;
            public string Name;
            public string Contact;
            public int RoomId;
            public decimal Rent;
            public DateTime MoveIn;
        }

        public static void Show(Panel contentPanel)
        {
            contentPanel.Controls.Clear();
            contentPanel.BackColor = PageBg;

            TenantRow editing = null;       // null = adding, otherwise the tenant being edited
            bool fillingRooms = false;      // stops the rent auto-fill while we fill the dropdown by code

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

            Label title = new Label();
            title.Text = "Add Tenant";
            title.Font = new Font("Georgia", 26, FontStyle.Italic);
            title.ForeColor = Green;
            title.AutoSize = true;
            title.Margin = new Padding(0);

            Label subtitle = new Label();
            subtitle.Text = "Register or edit a tenant and assign them to a room with a free bed.";
            subtitle.Font = new Font("Segoe UI", 10.5f);
            subtitle.ForeColor = Muted;
            subtitle.AutoSize = true;
            subtitle.Margin = new Padding(2, 2, 0, 0);

            header.Controls.Add(title);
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
            formTitle.ForeColor = Green;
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

            // Load only rooms that still have a free bed
            fillingRooms = true;
            LoadRoomChoices(cboRoom, 0);
            fillingRooms = false;

            // ----- Monthly Rent -----
            NumericUpDown numRent = new NumericUpDown();
            numRent.Font = new Font("Segoe UI", 12);
            numRent.Dock = DockStyle.Fill;
            numRent.Maximum = 1000000;
            numRent.DecimalPlaces = 2;
            numRent.Increment = 100;
            numRent.ThousandsSeparator = true;
            numRent.Margin = new Padding(0);

            // Fill in the rent when a room is picked
            cboRoom.SelectedIndexChanged += (s, e) =>
            {
                if (fillingRooms) return;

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
            btnSave.BackColor = Green;
            btnSave.ForeColor = Color.White;
            btnSave.Cursor = Cursors.Hand;
            btnSave.MouseEnter += (s, e) => btnSave.BackColor = GreenHover;
            btnSave.MouseLeave += (s, e) => btnSave.BackColor = Green;

            // ----- Update Button (only visible while editing) -----
            Button btnUpdate = new Button();
            btnUpdate.Text = "Update Tenant";
            btnUpdate.Font = new Font("Segoe UI Semibold", 11);
            btnUpdate.AutoSize = false;
            btnUpdate.Size = new Size(180, 44);
            btnUpdate.Margin = new Padding(0, 0, 10, 0);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.BackColor = Green;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.Visible = false;
            btnUpdate.MouseEnter += (s, e) => btnUpdate.BackColor = GreenHover;
            btnUpdate.MouseLeave += (s, e) => btnUpdate.BackColor = Green;

            // ----- Cancel Button (only visible while editing) -----
            Button btnCancel = OutlineButton("Cancel", Muted, PageBg, 110);
            btnCancel.Height = 44;
            btnCancel.Margin = new Padding(0);
            btnCancel.Visible = false;

            // Buttons sit together in one row, right under the Move-in Date
            FlowLayoutPanel formButtons = new FlowLayoutPanel();
            formButtons.AutoSize = true;
            formButtons.WrapContents = false;
            formButtons.FlowDirection = FlowDirection.LeftToRight;
            formButtons.Anchor = AnchorStyles.Left;
            formButtons.Margin = new Padding(0, 20, 0, 0);   // gap above the buttons (lower = closer)
            formButtons.BackColor = Color.White;
            formButtons.Controls.Add(btnSave);
            formButtons.Controls.Add(btnUpdate);
            formButtons.Controls.Add(btnCancel);

            form.Controls.Add(formTitle);
            form.Controls.Add(FieldLabel("Full Name"));
            form.Controls.Add(txtName);
            form.Controls.Add(FieldLabel("Contact Number"));
            form.Controls.Add(txtContact);
            form.Controls.Add(FieldLabel("Room"));
            form.Controls.Add(cboRoom);

            // Hint when there is no room with a free bed
            if (cboRoom.Items.Count == 0)
            {
                Label noRooms = new Label();
                noRooms.Text = "No rooms with a free bed. Add a room first.";
                noRooms.Font = new Font("Segoe UI", 9.5f);
                noRooms.ForeColor = Danger;
                noRooms.AutoSize = true;
                noRooms.Margin = new Padding(0, 6, 0, 0);
                form.Controls.Add(noRooms);
            }

            form.Controls.Add(FieldLabel("Monthly Rent (₱)"));
            form.Controls.Add(numRent);
            form.Controls.Add(FieldLabel("Move-in Date"));
            form.Controls.Add(dtpMoveIn);
            form.Controls.Add(formButtons);

            formCard.Controls.Add(form);

            // ===== List card =====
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
            listLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            TableLayoutPanel listHeader = new TableLayoutPanel();
            listHeader.Dock = DockStyle.Fill;
            listHeader.AutoSize = true;
            listHeader.ColumnCount = 2;
            listHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            listHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            listHeader.Margin = new Padding(0, 0, 0, 12);
            listHeader.BackColor = Color.White;

            Label listTitle = new Label();
            listTitle.Text = "Current Tenants";
            listTitle.Font = new Font("Georgia", 16, FontStyle.Italic);
            listTitle.ForeColor = Green;
            listTitle.AutoSize = true;
            listTitle.Margin = new Padding(0);

            Label lblCount = new Label();
            lblCount.Font = new Font("Segoe UI", 10.5f);
            lblCount.ForeColor = Muted;
            lblCount.AutoSize = true;
            lblCount.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            lblCount.Margin = new Padding(0, 0, 0, 3);

            listHeader.Controls.Add(listTitle, 0, 0);
            listHeader.Controls.Add(lblCount, 1, 0);

            ListView lstTenants = new ListView();
            lstTenants.Dock = DockStyle.Fill;
            lstTenants.View = View.Details;
            lstTenants.FullRowSelect = true;
            lstTenants.MultiSelect = false;
            lstTenants.HideSelection = false;      // keep the selected row highlighted
            lstTenants.BorderStyle = BorderStyle.None;
            lstTenants.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lstTenants.Font = new Font("Segoe UI", 11);
            lstTenants.BackColor = Color.White;
            lstTenants.Margin = new Padding(0);

            // Trick to make rows taller
            ImageList rowHeight = new ImageList();
            rowHeight.ImageSize = new Size(1, 42);
            lstTenants.SmallImageList = rowHeight;

            lstTenants.Columns.Add("Tenant", 200);
            lstTenants.Columns.Add("Room", 100);
            lstTenants.Columns.Add("Contact", 150);
            lstTenants.Columns.Add("Monthly Rent", 140);
            lstTenants.Columns.Add("Move-in", 130);

            // Make the columns stretch with the window
            lstTenants.Resize += (s, e) =>
            {
                int w = lstTenants.ClientSize.Width;
                if (w <= 0) return;
                lstTenants.Columns[0].Width = (int)(w * 0.28);
                lstTenants.Columns[1].Width = (int)(w * 0.14);
                lstTenants.Columns[2].Width = (int)(w * 0.20);
                lstTenants.Columns[3].Width = (int)(w * 0.20);
                lstTenants.Columns[4].Width = w - lstTenants.Columns[0].Width
                                                - lstTenants.Columns[1].Width
                                                - lstTenants.Columns[2].Width
                                                - lstTenants.Columns[3].Width - 2;
            };

            // ----- Edit button under the tenant list -----
            Button btnEdit = OutlineButton("Edit Selected", Green, GreenSoft, 150);

            FlowLayoutPanel listButtons = new FlowLayoutPanel();
            listButtons.Dock = DockStyle.Fill;
            listButtons.AutoSize = true;
            listButtons.WrapContents = false;
            listButtons.FlowDirection = FlowDirection.LeftToRight;
            listButtons.Margin = new Padding(0, 14, 0, 0);
            listButtons.BackColor = Color.White;
            listButtons.Controls.Add(btnEdit);
         

            listLayout.Controls.Add(listHeader, 0, 0);
            listLayout.Controls.Add(lstTenants, 0, 1);
            listLayout.Controls.Add(listButtons, 0, 2);
            listCard.Controls.Add(listLayout);

            LoadTenants(lstTenants, lblCount);

            // ---------- Mode switching (add <-> edit) ----------
            void ExitEditMode()
            {
                editing = null;
                formTitle.Text = "New Tenant";
                btnSave.Visible = true;
                btnUpdate.Visible = false;
                btnCancel.Visible = false;

                txtName.Clear();
                txtContact.Clear();

                fillingRooms = true;
                LoadRoomChoices(cboRoom, 0);
                cboRoom.SelectedIndex = -1;
                fillingRooms = false;

                numRent.Value = 0;
                dtpMoveIn.Value = DateTime.Today;
                lstTenants.SelectedItems.Clear();
            }

            void StartEdit()
            {
                if (lstTenants.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Please select a tenant from the list first.");
                    return;
                }

                TenantRow t = (TenantRow)lstTenants.SelectedItems[0].Tag;

                editing = t;
                formTitle.Text = "Edit Tenant";
                btnSave.Visible = false;
                btnUpdate.Visible = true;
                btnCancel.Visible = true;

                txtName.Text = t.Name;
                txtContact.Text = t.Contact;

                // Free-bed rooms + this tenant's current room (even if it is full)
                fillingRooms = true;
                LoadRoomChoices(cboRoom, t.RoomId);
                foreach (object o in cboRoom.Items)
                {
                    if (((RoomItem)o).Id == t.RoomId)
                    {
                        cboRoom.SelectedItem = o;
                        break;
                    }
                }
                fillingRooms = false;

                numRent.Value = Math.Max(numRent.Minimum, Math.Min(numRent.Maximum, t.Rent));

                DateTime d = t.MoveIn;
                if (d < dtpMoveIn.MinDate) d = dtpMoveIn.MinDate;
                if (d > dtpMoveIn.MaxDate) d = dtpMoveIn.MaxDate;
                dtpMoveIn.Value = d;

                txtName.Focus();
            }

            btnEdit.Click += (s, e) => StartEdit();
            lstTenants.DoubleClick += (s, e) => StartEdit();
            btnCancel.Click += (s, e) => ExitEditMode();

            // ---------- Save logic (new tenant) ----------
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

                    // Reload the page so the room list and tenant list update
                    Show(contentPanel);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            };

            // ---------- Update logic (existing tenant) ----------
            btnUpdate.Click += (s, e) =>
            {
                if (editing == null) return;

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

                        // Moving to a different room? Make sure it still has a free bed.
                        if (room.Id != editing.RoomId)
                        {
                            MySqlCommand free = new MySqlCommand(
                                "SELECT (SELECT capacity FROM rooms WHERE room_id = @room) - " +
                                "(SELECT COUNT(*) FROM tenants WHERE room_id = @room AND is_active = 1)", conn);
                            free.Parameters.AddWithValue("@room", room.Id);

                            object result = free.ExecuteScalar();
                            int freeBeds = (result == null || result == DBNull.Value) ? 0 : Convert.ToInt32(result);

                            if (freeBeds <= 0)
                            {
                                MessageBox.Show("Room " + room.Number + " has no free bed.");
                                return;
                            }
                        }

                        MySqlCommand update = new MySqlCommand(
                            "UPDATE tenants SET full_name = @name, contact_number = @contact, " +
                            "room_id = @room, move_in_date = @date, monthly_rent = @rent " +
                            "WHERE tenant_id = @id", conn);
                        update.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        update.Parameters.AddWithValue("@contact", txtContact.Text.Trim());
                        update.Parameters.AddWithValue("@room", room.Id);
                        update.Parameters.AddWithValue("@date", dtpMoveIn.Value.Date);
                        update.Parameters.AddWithValue("@rent", numRent.Value);
                        update.Parameters.AddWithValue("@id", editing.Id);
                        update.ExecuteNonQuery();
                    }

                    MessageBox.Show("Tenant updated.");

                    ExitEditMode();
                    LoadTenants(lstTenants, lblCount);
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
            lbl.ForeColor = Green;
            lbl.Margin = new Padding(0, 18, 0, 6);
            return lbl;
        }

        static Button OutlineButton(string text, Color accent, Color hoverBack, int width)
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
            b.MouseEnter += (s, e) => b.BackColor = hoverBack;
            b.MouseLeave += (s, e) => b.BackColor = Color.White;
            return b;
        }

        // Fills the room dropdown with rooms that have a free bed.
        // includeRoomId = also include this room even if it is full (used when editing).
        static void LoadRoomChoices(ComboBox cbo, int includeRoomId)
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
                        "OR r.room_id = @include " +
                        "ORDER BY r.room_number";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@include", includeRoomId);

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

        static void LoadTenants(ListView list, Label countLabel)
        {
            list.Items.Clear();

            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql =
                        "SELECT t.tenant_id, t.room_id, t.full_name, r.room_number, " +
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
                            t.RoomId = Convert.ToInt32(reader["room_id"]);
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

                countLabel.Text = list.Items.Count + (list.Items.Count == 1 ? " tenant" : " tenants");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
    }
}