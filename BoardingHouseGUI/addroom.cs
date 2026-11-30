using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BoardingHouseGUI
{
    static class AddRoomPage
    {
        static readonly Color Green      = Color.FromArgb(52, 78, 65);
        static readonly Color GreenHover = Color.FromArgb(72, 104, 88);
        static readonly Color GreenSoft  = Color.FromArgb(233, 240, 236);
        static readonly Color PageBg     = Color.FromArgb(243, 246, 244);
        static readonly Color CardBorder = Color.FromArgb(222, 229, 225);
        static readonly Color Muted      = Color.FromArgb(115, 130, 122);
        static readonly Color Danger     = Color.FromArgb(185, 60, 60);
        static readonly Color DangerSoft = Color.FromArgb(251, 235, 235);

        // Stored in each ListView row so we know which room is selected
        class RoomRow
        {
            public int Id;
            public string Number;
            public int Capacity;
            public decimal Rate;
            public int Occupied;
        }

        public static void Show(Panel contentPanel)
        {
            contentPanel.Controls.Clear();
            contentPanel.BackColor = PageBg;

            // 0 = adding a new room, otherwise the room_id being edited
            int editingId = 0;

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
            title.Text = "Add Room";
            title.Font = new Font("Georgia", 26, FontStyle.Italic);
            title.ForeColor = Green;
            title.AutoSize = true;
            title.Margin = new Padding(0);

            Label subtitle = new Label();
            subtitle.Text = "Create, edit, or remove rooms and see every room's occupancy at a glance.";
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

            TableLayoutPanel form = new TableLayoutPanel();
            form.Dock = DockStyle.Fill;
            form.ColumnCount = 1;
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            form.BackColor = Color.White;

            Label formTitle = new Label();
            formTitle.Text = "New Room";
            formTitle.Font = new Font("Georgia", 16, FontStyle.Italic);
            formTitle.ForeColor = Green;
            formTitle.AutoSize = true;
            formTitle.Margin = new Padding(0, 0, 0, 4);

            TextBox txtNumber = new TextBox();
            txtNumber.Font = new Font("Segoe UI", 12);
            txtNumber.Dock = DockStyle.Fill;
            txtNumber.BorderStyle = BorderStyle.FixedSingle;
            txtNumber.PlaceholderText = "e.g. 101";
            txtNumber.Margin = new Padding(0);

            NumericUpDown numCapacity = new NumericUpDown();
            numCapacity.Font = new Font("Segoe UI", 12);
            numCapacity.Dock = DockStyle.Fill;
            numCapacity.Minimum = 1;
            numCapacity.Maximum = 20;
            numCapacity.Margin = new Padding(0);

            NumericUpDown numRate = new NumericUpDown();
            numRate.Font = new Font("Segoe UI", 12);
            numRate.Dock = DockStyle.Fill;
            numRate.Maximum = 1000000;
            numRate.DecimalPlaces = 2;
            numRate.Increment = 100;
            numRate.ThousandsSeparator = true;
            numRate.Margin = new Padding(0);

            // Save / Update button
            Button btnSave = new Button();
            btnSave.Text = "Save Room";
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

            // Cancel button (only visible while editing)
            Button btnCancel = OutlineButton("Cancel", Muted, PageBg, 110);
            btnCancel.Height = 44;
            btnCancel.Margin = new Padding(0);
            btnCancel.Visible = false;

            FlowLayoutPanel formButtons = new FlowLayoutPanel();
            formButtons.AutoSize = true;
            formButtons.WrapContents = false;
            formButtons.FlowDirection = FlowDirection.LeftToRight;
            formButtons.Margin = new Padding(0, 30, 0, 0);
            formButtons.BackColor = Color.White;
            formButtons.Controls.Add(btnSave);
            formButtons.Controls.Add(btnCancel);

            form.Controls.Add(formTitle);
            form.Controls.Add(FieldLabel("Room Number"));
            form.Controls.Add(txtNumber);
            form.Controls.Add(FieldLabel("Capacity (beds)"));
            form.Controls.Add(numCapacity);
            form.Controls.Add(FieldLabel("Monthly Rate (₱)"));
            form.Controls.Add(numRate);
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
            listTitle.Text = "All Rooms";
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

            ListView lstRooms = new ListView();
            lstRooms.Dock = DockStyle.Fill;
            lstRooms.View = View.Details;
            lstRooms.FullRowSelect = true;
            lstRooms.MultiSelect = false;
            lstRooms.HideSelection = false;
            lstRooms.BorderStyle = BorderStyle.None;
            lstRooms.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lstRooms.Font = new Font("Segoe UI", 11);
            lstRooms.BackColor = Color.White;
            lstRooms.Margin = new Padding(0);

            // Trick to make rows taller
            ImageList rowHeight = new ImageList();
            rowHeight.ImageSize = new Size(1, 42);
            lstRooms.SmallImageList = rowHeight;

            lstRooms.Columns.Add("Room", 150);
            lstRooms.Columns.Add("Beds", 100);
            lstRooms.Columns.Add("Monthly Rate", 150);
            lstRooms.Columns.Add("Status", 120);

            // Make the columns stretch with the window
            lstRooms.Resize += (s, e) =>
            {
                int w = lstRooms.ClientSize.Width;
                if (w <= 0) return;
                lstRooms.Columns[0].Width = (int)(w * 0.28);
                lstRooms.Columns[1].Width = (int)(w * 0.20);
                lstRooms.Columns[2].Width = (int)(w * 0.28);
                lstRooms.Columns[3].Width = w - lstRooms.Columns[0].Width
                                              - lstRooms.Columns[1].Width
                                              - lstRooms.Columns[2].Width - 2;
            };

            // ----- Edit / Delete buttons under the list -----
            Button btnEdit = OutlineButton("Edit Selected", Green, GreenSoft, 150);
            Button btnDelete = OutlineButton("Delete Selected", Danger, DangerSoft, 160);


            FlowLayoutPanel listButtons = new FlowLayoutPanel();
            listButtons.Dock = DockStyle.Fill;
            listButtons.AutoSize = true;
            listButtons.WrapContents = false;
            listButtons.FlowDirection = FlowDirection.LeftToRight;
            listButtons.Margin = new Padding(0, 14, 0, 0);
            listButtons.BackColor = Color.White;
            listButtons.Controls.Add(btnEdit);
            listButtons.Controls.Add(btnDelete);
            

            listLayout.Controls.Add(listHeader, 0, 0);
            listLayout.Controls.Add(lstRooms, 0, 1);
            listLayout.Controls.Add(listButtons, 0, 2);
            listCard.Controls.Add(listLayout);

            LoadRooms(lstRooms, lblCount);

            // ---------- Mode switching (add <-> edit) ----------
            void ExitEditMode()
            {
                editingId = 0;
                formTitle.Text = "New Room";
                btnSave.Text = "Save Room";
                btnCancel.Visible = false;
                txtNumber.Clear();
                numCapacity.Value = 1;
                numRate.Value = 0;
                lstRooms.SelectedItems.Clear();
            }

            void StartEdit()
            {
                if (lstRooms.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Please select a room from the list first.");
                    return;
                }

                RoomRow room = (RoomRow)lstRooms.SelectedItems[0].Tag;

                editingId = room.Id;
                formTitle.Text = "Edit Room";
                btnSave.Text = "Update Room";
                btnCancel.Visible = true;

                txtNumber.Text = room.Number;
                numCapacity.Value = Math.Max(numCapacity.Minimum, Math.Min(numCapacity.Maximum, room.Capacity));
                numRate.Value = Math.Max(numRate.Minimum, Math.Min(numRate.Maximum, room.Rate));
                txtNumber.Focus();
            }

            btnEdit.Click += (s, e) => StartEdit();
            lstRooms.DoubleClick += (s, e) => StartEdit();
            btnCancel.Click += (s, e) => ExitEditMode();

            // ---------- Delete ----------
            btnDelete.Click += (s, e) =>
            {
                if (lstRooms.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Please select a room from the list first.");
                    return;
                }

                RoomRow room = (RoomRow)lstRooms.SelectedItems[0].Tag;

                DialogResult answer = MessageBox.Show(
                    "Delete Room " + room.Number + "? This cannot be undone.",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (answer != DialogResult.Yes) return;

                try
                {
                    using (MySqlConnection conn = Database.GetConnection())
                    {
                        conn.Open();

                        // Any tenant record (active or moved out) blocks deletion
                        MySqlCommand check = new MySqlCommand(
                            "SELECT COUNT(*) FROM tenants WHERE room_id = @id", conn);
                        check.Parameters.AddWithValue("@id", room.Id);

                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Room " + room.Number +
                                " has tenant records linked to it, so it can't be deleted.");
                            return;
                        }

                        MySqlCommand delete = new MySqlCommand(
                            "DELETE FROM rooms WHERE room_id = @id", conn);
                        delete.Parameters.AddWithValue("@id", room.Id);
                        delete.ExecuteNonQuery();
                    }

                    if (editingId == room.Id) ExitEditMode();
                    LoadRooms(lstRooms, lblCount);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            };

            // ---------- Save / Update ----------
            btnSave.Click += (s, e) =>
            {
                string number = txtNumber.Text.Trim();

                if (number == "")
                {
                    MessageBox.Show("Please enter a room number.");
                    return;
                }
                if (numRate.Value <= 0)
                {
                    MessageBox.Show("Monthly rate must be greater than 0.");
                    return;
                }

                try
                {
                    using (MySqlConnection conn = Database.GetConnection())
                    {
                        conn.Open();

                        // Check for duplicate room number (ignoring the room being edited)
                        MySqlCommand check = new MySqlCommand(
                            "SELECT COUNT(*) FROM rooms WHERE room_number = @number AND room_id <> @id", conn);
                        check.Parameters.AddWithValue("@number", number);
                        check.Parameters.AddWithValue("@id", editingId);

                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Room " + number + " already exists.");
                            return;
                        }

                        if (editingId == 0)
                        {
                            // Insert the new room
                            MySqlCommand insert = new MySqlCommand(
                                "INSERT INTO rooms (room_number, capacity, monthly_rate) " +
                                "VALUES (@number, @capacity, @rate)", conn);
                            insert.Parameters.AddWithValue("@number", number);
                            insert.Parameters.AddWithValue("@capacity", (int)numCapacity.Value);
                            insert.Parameters.AddWithValue("@rate", numRate.Value);
                            insert.ExecuteNonQuery();
                        }
                        else
                        {
                            // Capacity can't go below the number of active tenants
                            MySqlCommand occ = new MySqlCommand(
                                "SELECT COUNT(*) FROM tenants WHERE room_id = @id AND is_active = 1", conn);
                            occ.Parameters.AddWithValue("@id", editingId);
                            int occupied = Convert.ToInt32(occ.ExecuteScalar());

                            if ((int)numCapacity.Value < occupied)
                            {
                                MessageBox.Show("This room currently has " + occupied +
                                    " active tenant(s), so capacity can't be lower than that.");
                                return;
                            }

                            MySqlCommand update = new MySqlCommand(
                                "UPDATE rooms SET room_number = @number, capacity = @capacity, " +
                                "monthly_rate = @rate WHERE room_id = @id", conn);
                            update.Parameters.AddWithValue("@number", number);
                            update.Parameters.AddWithValue("@capacity", (int)numCapacity.Value);
                            update.Parameters.AddWithValue("@rate", numRate.Value);
                            update.Parameters.AddWithValue("@id", editingId);
                            update.ExecuteNonQuery();
                        }
                    }

                    ExitEditMode();
                    LoadRooms(lstRooms, lblCount);
                    txtNumber.Focus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            };

            // Press Enter in the room number box to save
            txtNumber.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    btnSave.PerformClick();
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

        static void LoadRooms(ListView list, Label countLabel)
        {
            list.Items.Clear();

            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql =
                        "SELECT r.room_id, r.room_number, r.capacity, r.monthly_rate, " +
                        "(SELECT COUNT(*) FROM tenants t " +
                        " WHERE t.room_id = r.room_id AND t.is_active = 1) AS occupied " +
                        "FROM rooms r ORDER BY r.room_number";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            RoomRow room = new RoomRow();
                            room.Id = Convert.ToInt32(reader["room_id"]);
                            room.Number = reader["room_number"].ToString();
                            room.Capacity = Convert.ToInt32(reader["capacity"]);
                            room.Rate = Convert.ToDecimal(reader["monthly_rate"]);
                            room.Occupied = Convert.ToInt32(reader["occupied"]);

                            bool full = room.Occupied >= room.Capacity;

                            ListViewItem item = new ListViewItem("Room " + room.Number);
                            item.Tag = room;
                            item.UseItemStyleForSubItems = false;
                            item.SubItems.Add(room.Occupied + " / " + room.Capacity);
                            item.SubItems.Add("₱" + room.Rate.ToString("N2"));

                            ListViewItem.ListViewSubItem status = item.SubItems.Add(full ? "Full" : "Available");
                            status.ForeColor = full ? Danger : Green;
                            status.Font = new Font(list.Font, FontStyle.Bold);

                            list.Items.Add(item);
                        }
                    }
                }

                countLabel.Text = list.Items.Count + (list.Items.Count == 1 ? " room" : " rooms");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
    }
}