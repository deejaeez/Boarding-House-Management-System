using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BoardingHouseGUI
{
    static class RoomOccupancyPage
    {
        public static void Show(Panel contentPanel)
        {
            contentPanel.Controls.Clear();

            // ---------- Title ----------
            Label title = new Label();
            title.Text = "Room Occupancy";
            title.Font = new Font("Georgia", 20, FontStyle.Italic);
            title.ForeColor = Color.FromArgb(52, 78, 65);
            title.AutoSize = true;
            title.Location = new Point(30, 20);

            // ---------- Summary ----------
            Label lblSummary = new Label();
            lblSummary.AutoSize = true;
            lblSummary.ForeColor = Color.FromArgb(52, 78, 65);
            lblSummary.Location = new Point(30, 75);

            // ---------- Room List ----------
            ListView lvRooms = new ListView();
            lvRooms.View = View.Details;
            lvRooms.FullRowSelect = true;
            lvRooms.GridLines = true;
            lvRooms.HideSelection = false;
            lvRooms.Location = new Point(30, 115);
            lvRooms.Size = new Size(900, 280);

            lvRooms.Columns.Add("Room", 120);
            lvRooms.Columns.Add("Capacity", 110);
            lvRooms.Columns.Add("Occupied", 110);
            lvRooms.Columns.Add("Available", 110);
            lvRooms.Columns.Add("Status", 120);
            lvRooms.Columns.Add("Monthly Rate", 150);

            // ---------- Tenants in the selected room ----------
            Label lblTenants = new Label();
            lblTenants.Text = "Tenants in selected room";
            lblTenants.AutoSize = true;
            lblTenants.Location = new Point(30, 415);

            ListBox lstTenants = new ListBox();
            lstTenants.Location = new Point(30, 450);
            lstTenants.Size = new Size(900, 160);

            LoadRooms(lvRooms, lblSummary);

            // When a room is clicked, show who lives in it
            lvRooms.SelectedIndexChanged += (s, e) =>
            {
                if (lvRooms.SelectedItems.Count == 0)
                    return;

                int roomId = (int)lvRooms.SelectedItems[0].Tag;
                LoadTenants(lstTenants, roomId);
            };

            // ---------- Add everything to the content panel ----------
            contentPanel.Controls.Add(title);
            contentPanel.Controls.Add(lblSummary);
            contentPanel.Controls.Add(lvRooms);
            contentPanel.Controls.Add(lblTenants);
            contentPanel.Controls.Add(lstTenants);
        }

        static void LoadRooms(ListView list, Label summary)
        {
            list.Items.Clear();

            int totalRooms = 0;
            int totalBeds = 0;
            int totalOccupied = 0;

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
                            int capacity = Convert.ToInt32(reader["capacity"]);
                            int occupied = Convert.ToInt32(reader["occupied"]);
                            int available = capacity - occupied;

                            string status = occupied == 0 ? "Vacant"
                                          : available <= 0 ? "Full"
                                          : "Available";

                            ListViewItem item = new ListViewItem("Room " + reader["room_number"]);
                            item.SubItems.Add(capacity.ToString());
                            item.SubItems.Add(occupied.ToString());
                            item.SubItems.Add(available.ToString());
                            item.SubItems.Add(status);
                            item.SubItems.Add(Convert.ToDecimal(reader["monthly_rate"]).ToString("N2"));
                            item.Tag = Convert.ToInt32(reader["room_id"]);

                            // Color the row by status
                            if (status == "Full")
                                item.BackColor = Color.FromArgb(240, 205, 200);
                            else if (status == "Vacant")
                                item.BackColor = Color.FromArgb(215, 235, 215);

                            list.Items.Add(item);

                            totalRooms++;
                            totalBeds += capacity;
                            totalOccupied += occupied;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }

            summary.Text = "Rooms: " + totalRooms +
                           "   |   Total beds: " + totalBeds +
                           "   |   Occupied: " + totalOccupied +
                           "   |   Available: " + (totalBeds - totalOccupied);
        }

        static void LoadTenants(ListBox list, int roomId)
        {
            list.Items.Clear();

            try
            {
                using (MySqlConnection conn = Database.GetConnection())
                {
                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand(
                        "SELECT full_name, contact_number, move_in_date, monthly_rent " +
                        "FROM tenants WHERE room_id = @id AND is_active = 1 ORDER BY full_name", conn);
                    cmd.Parameters.AddWithValue("@id", roomId);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Items.Add(
                                reader["full_name"] +
                                "  |  " + reader["contact_number"] +
                                "  |  since " + Convert.ToDateTime(reader["move_in_date"]).ToString("MMM dd, yyyy") +
                                "  |  " + Convert.ToDecimal(reader["monthly_rent"]).ToString("N2"));
                        }
                    }
                }

                if (list.Items.Count == 0)
                    list.Items.Add("No tenants in this room.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
    }
}