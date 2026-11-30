using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BoardingHouseGUI
{
    static class AddRoomPage
    {
        public static void Show(Panel contentPanel)
        {
            contentPanel.Controls.Clear();

            // ---------- Title ----------
            Label title = new Label();
            title.Text = "Add Room";
            title.Font = new Font("Georgia", 20, FontStyle.Italic);
            title.ForeColor = Color.FromArgb(52, 78, 65);
            title.AutoSize = true;
            title.Location = new Point(30, 20);

            // ---------- Room Number ----------
            Label lblNumber = new Label();
            lblNumber.Text = "Room Number";
            lblNumber.AutoSize = true;
            lblNumber.Location = new Point(30, 95);

            TextBox txtNumber = new TextBox();
            txtNumber.Width = 250;
            txtNumber.Location = new Point(300, 90);

            // ---------- Capacity ----------
            Label lblCapacity = new Label();
            lblCapacity.Text = "Capacity (beds)";
            lblCapacity.AutoSize = true;
            lblCapacity.Location = new Point(30, 145);

            NumericUpDown numCapacity = new NumericUpDown();
            numCapacity.Minimum = 1;
            numCapacity.Maximum = 20;
            numCapacity.Width = 250;
            numCapacity.Location = new Point(300, 140);

            // ---------- Monthly Rate ----------
            Label lblRate = new Label();
            lblRate.Text = "Monthly Rate";
            lblRate.AutoSize = true;
            lblRate.Location = new Point(30, 195);

            NumericUpDown numRate = new NumericUpDown();
            numRate.Maximum = 1000000;
            numRate.DecimalPlaces = 2;
            numRate.Width = 250;
            numRate.Location = new Point(300, 190);

            // ---------- Save Button ----------
            Button btnSave = new Button();
            btnSave.Text = "Save Room";
            btnSave.Size = new Size(180, 50);
            btnSave.Location = new Point(300, 250);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.BackColor = Color.FromArgb(52, 78, 65);
            btnSave.ForeColor = Color.White;
            btnSave.Cursor = Cursors.Hand;

            // ---------- Room List ----------
            ListBox lstRooms = new ListBox();
            lstRooms.Location = new Point(30, 330);
            lstRooms.Size = new Size(520, 250);

            LoadRooms(lstRooms);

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

                        // Check for duplicate room number
                        MySqlCommand check = new MySqlCommand(
                            "SELECT COUNT(*) FROM rooms WHERE room_number = @number", conn);
                        check.Parameters.AddWithValue("@number", number);

                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Room " + number + " already exists.");
                            return;
                        }

                        // Insert the new room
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
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            };

            // ---------- Add everything to the content panel ----------
            contentPanel.Controls.Add(title);
            contentPanel.Controls.Add(lblNumber);
            contentPanel.Controls.Add(txtNumber);
            contentPanel.Controls.Add(lblCapacity);
            contentPanel.Controls.Add(numCapacity);
            contentPanel.Controls.Add(lblRate);
            contentPanel.Controls.Add(numRate);
            contentPanel.Controls.Add(btnSave);
            contentPanel.Controls.Add(lstRooms);
        }

        static void LoadRooms(ListBox list)
        {
            list.Items.Clear();

            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    string sql =
                        "SELECT r.room_number, r.capacity, r.monthly_rate, " +
                        "(SELECT COUNT(*) FROM tenants t " +
                        " WHERE t.room_id = r.room_id AND t.is_active = 1) AS occupied " +
                        "FROM rooms r ORDER BY r.room_number";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Items.Add(
                                "Room " + reader["room_number"] +
                                "  |  " + reader["occupied"] + "/" + reader["capacity"] + " beds" +
                                "  |  " + Convert.ToDecimal(reader["monthly_rate"]).ToString("N2"));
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