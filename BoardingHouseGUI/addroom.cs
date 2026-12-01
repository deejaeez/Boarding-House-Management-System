using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BoardingHouseGUI
{
    static class AddRoomPage
    {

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
            contentPanel.BackColor = Color.FromArgb(243, 246, 244);

            // ---------- Root layout: header row + body row ----------
            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 2;
            root.Padding = new Padding(40, 30, 40, 30);
            root.BackColor = Color.FromArgb(243, 246, 244);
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
            title.ForeColor = Color.FromArgb(52, 78, 65);
            title.AutoSize = true;
            title.Margin = new Padding(0);

            Label subtitle = new Label();
            subtitle.Text = "Create or remove rooms and see every room's occupancy at a glance.";
            subtitle.Font = new Font("Segoe UI", 10.5f);
            subtitle.ForeColor = Color.FromArgb(115, 130, 122);
            subtitle.AutoSize = true;
            subtitle.Margin = new Padding(2, 2, 0, 0);

            header.Controls.Add(title);
            header.Controls.Add(subtitle);

            // ---------- Body: form card (left) + list card (right) ----------
            TableLayoutPanel body = new TableLayoutPanel();
            body.Dock = DockStyle.Fill;
            body.ColumnCount = 2;
            body.RowCount = 1;
            body.BackColor = Color.FromArgb(243, 246, 244);
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // ===== Form card =====
            Panel formCard = MakeCard();
            formCard.Margin = new Padding(0, 0, 14, 0);

            TableLayoutPanel form = new TableLayoutPanel();
            form.Dock = DockStyle.Top;
            form.AutoSize = true;
            form.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            form.ColumnCount = 1;
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            form.BackColor = Color.White;

            Label formTitle = new Label();
            formTitle.Text = "New Room";
            formTitle.Font = new Font("Georgia", 16, FontStyle.Italic);
            formTitle.ForeColor = Color.FromArgb(52, 78, 65);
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

            // Save button
            Button btnSave = new Button();
            btnSave.Text = "Save Room";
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
            formButtons.Margin = new Padding(0);
            formButtons.BackColor = Color.White;
            formButtons.Controls.Add(btnSave);

            form.Controls.Add(formTitle);
            form.Controls.Add(FieldLabel("Room Number"));
            form.Controls.Add(txtNumber);
            form.Controls.Add(FieldLabel("Capacity (beds)"));
            form.Controls.Add(numCapacity);
            form.Controls.Add(FieldLabel("Monthly Rate (₱)"));
            form.Controls.Add(numRate);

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
            listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));

            TableLayoutPanel listHeader = new TableLayoutPanel();
            listHeader.Dock = DockStyle.Fill;
            listHeader.AutoSize = true;
            listHeader.ColumnCount = 1;
            listHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            listHeader.Margin = new Padding(0, 0, 0, 12);
            listHeader.BackColor = Color.White;

            Label listTitle = new Label();
            listTitle.Text = "All Rooms";
            listTitle.Font = new Font("Georgia", 16, FontStyle.Italic);
            listTitle.ForeColor = Color.FromArgb(52, 78, 65);
            listTitle.AutoSize = true;
            listTitle.Margin = new Padding(0);

            listHeader.Controls.Add(listTitle, 0, 0);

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

            lstRooms.Columns.Add("Room", 220);
            lstRooms.Columns.Add("Beds", 160);
            lstRooms.Columns.Add("Monthly Rate", 230);
            lstRooms.Columns.Add("Status", 210);

            // ----- Delete button under the list -----
            Button btnDelete = OutlineButton("Delete Selected", Color.FromArgb(185, 60, 60), 160);
            btnDelete.Height = 44;

            FlowLayoutPanel listButtons = new FlowLayoutPanel();
            listButtons.Dock = DockStyle.Fill;
            listButtons.AutoSize = false;
            listButtons.WrapContents = false;
            listButtons.FlowDirection = FlowDirection.RightToLeft;
            listButtons.Margin = new Padding(0);
            listButtons.BackColor = Color.White;
            listButtons.Controls.Add(btnDelete);
            

            listLayout.Controls.Add(listHeader, 0, 0);
            listLayout.Controls.Add(lstRooms, 0, 1);
            listLayout.Controls.Add(listButtons, 0, 2);
            listCard.Controls.Add(listLayout);

            LoadRooms(lstRooms);

            // ---------- Delete room ----------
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

                    LoadRooms(lstRooms);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            };

            // ---------- Save new room ----------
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

                        MySqlCommand check = new MySqlCommand(
                            "SELECT COUNT(*) FROM rooms WHERE room_number = @number", conn);
                        check.Parameters.AddWithValue("@number", number);

                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Room " + number + " already exists.");
                            return;
                        }

                        MySqlCommand insert = new MySqlCommand(
                            "INSERT INTO rooms (room_number, capacity, monthly_rate) " +
                            "VALUES (@number, @capacity, @rate)", conn);
                        insert.Parameters.AddWithValue("@number", number);
                        insert.Parameters.AddWithValue("@capacity", (int)numCapacity.Value);
                        insert.Parameters.AddWithValue("@rate", numRate.Value);
                        insert.ExecuteNonQuery();
                    }

                    txtNumber.Clear();
                    numCapacity.Value = 1;
                    numRate.Value = 0;
                    LoadRooms(lstRooms);
                    txtNumber.Focus();
                    MessageBox.Show("Room added.");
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

        static void LoadRooms(ListView list)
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
                            status.ForeColor = full ? Color.FromArgb(185, 60, 60) : Color.FromArgb(52, 78, 65);
                            status.Font = new Font(list.Font, FontStyle.Bold);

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