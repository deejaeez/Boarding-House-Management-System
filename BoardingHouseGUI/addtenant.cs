using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BoardingHouseGUI
{
    static class AddTenantPage
    {
        // Small helper so the dropdown can hold the room id, number and rate
        class RoomItem
        {
            public int Id;
            public string Number;
            public decimal Rate;

            public override string ToString() { return "Room " + Number; }
        }

        public static void Show(Panel contentPanel)
        {
            contentPanel.Controls.Clear();

            // ---------- Title ----------
            Label title = new Label();
            title.Text = "Add Tenant";
            title.Font = new Font("Georgia", 20, FontStyle.Italic);
            title.ForeColor = Color.FromArgb(52, 78, 65);
            title.AutoSize = true;
            title.Location = new Point(30, 20);

            // ---------- Full Name ----------
            Label lblName = new Label();
            lblName.Text = "Full Name";
            lblName.AutoSize = true;
            lblName.Location = new Point(30, 95);

            TextBox txtName = new TextBox();
            txtName.Width = 250;
            txtName.Location = new Point(300, 90);

            // ---------- Contact Number ----------
            Label lblContact = new Label();
            lblContact.Text = "Contact Number";
            lblContact.AutoSize = true;
            lblContact.Location = new Point(30, 145);

            TextBox txtContact = new TextBox();
            txtContact.Width = 250;
            txtContact.Location = new Point(300, 140);

            // ---------- Room ----------
            Label lblRoom = new Label();
            lblRoom.Text = "Room";
            lblRoom.AutoSize = true;
            lblRoom.Location = new Point(30, 195);

            ComboBox cboRoom = new ComboBox();
            cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoom.Width = 250;
            cboRoom.Location = new Point(300, 190);

            // Load only rooms that still have a free bed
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
                            cboRoom.Items.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }

            // ---------- Monthly Rent ----------
            Label lblRent = new Label();
            lblRent.Text = "Monthly Rent";
            lblRent.AutoSize = true;
            lblRent.Location = new Point(30, 245);

            NumericUpDown numRent = new NumericUpDown();
            numRent.Maximum = 1000000;
            numRent.DecimalPlaces = 2;
            numRent.Width = 250;
            numRent.Location = new Point(300, 240);

            // Fill in the rent when a room is picked
            cboRoom.SelectedIndexChanged += (s, e) =>
            {
                RoomItem selected = cboRoom.SelectedItem as RoomItem;
                if (selected != null)
                    numRent.Value = selected.Rate;
            };

            // ---------- Move-in Date ----------
            Label lblDate = new Label();
            lblDate.Text = "Move-in Date";
            lblDate.AutoSize = true;
            lblDate.Location = new Point(30, 295);

            DateTimePicker dtpMoveIn = new DateTimePicker();
            dtpMoveIn.Format = DateTimePickerFormat.Short;
            dtpMoveIn.Width = 250;
            dtpMoveIn.Location = new Point(300, 290);

            // ---------- Save Button ----------
            Button btnSave = new Button();
            btnSave.Text = "Save Tenant";
            btnSave.Size = new Size(180, 50);
            btnSave.Location = new Point(300, 350);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.BackColor = Color.FromArgb(52, 78, 65);
            btnSave.ForeColor = Color.White;
            btnSave.Cursor = Cursors.Hand;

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

                    // Reload the page so the room list updates
                    Show(contentPanel);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            };

            // ---------- Add everything to the content panel ----------
            contentPanel.Controls.Add(title);
            contentPanel.Controls.Add(lblName);
            contentPanel.Controls.Add(txtName);
            contentPanel.Controls.Add(lblContact);
            contentPanel.Controls.Add(txtContact);
            contentPanel.Controls.Add(lblRoom);
            contentPanel.Controls.Add(cboRoom);
            contentPanel.Controls.Add(lblRent);
            contentPanel.Controls.Add(numRent);
            contentPanel.Controls.Add(lblDate);
            contentPanel.Controls.Add(dtpMoveIn);
            contentPanel.Controls.Add(btnSave);
        }
    }
}