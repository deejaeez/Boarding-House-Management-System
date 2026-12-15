
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace BoardingHouseGUI
{
    // Room Model
    public class Room
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public int Capacity { get; set; }
        public decimal Rate { get; set; }
        public int Occupied { get; set; }
    }

    // Room Repository
    public class RoomRepository
    {
        public List<Room> GetAll()
        {
            List<Room> rooms = new List<Room>();

            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string sql =
                    "SELECT r.room_id, r.room_number, r.capacity, r.monthly_rate, " +
                    "(SELECT COUNT(*) FROM tenants t " +
                    "WHERE t.room_id = r.room_id AND t.is_active = 1) AS occupied " +
                    "FROM rooms r ORDER BY r.room_number";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Room room = new Room();

                    room.Id = Convert.ToInt32(reader["room_id"]);
                    room.Number = reader["room_number"].ToString();
                    room.Capacity = Convert.ToInt32(reader["capacity"]);
                    room.Rate = Convert.ToDecimal(reader["monthly_rate"]);
                    room.Occupied = Convert.ToInt32(reader["occupied"]);

                    rooms.Add(room);
                }
            }

            return rooms;
        }

        public bool Add(Room room)
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string checkSql =
                    "SELECT COUNT(*) FROM rooms WHERE room_number = @number";

                MySqlCommand check = new MySqlCommand(checkSql, conn);
                check.Parameters.AddWithValue("@number", room.Number);

                if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                {
                    return false;
                }

                string sql =
                    "INSERT INTO rooms (room_number, capacity, monthly_rate) " +
                    "VALUES (@number, @capacity, @rate)";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@number", room.Number);
                cmd.Parameters.AddWithValue("@capacity", room.Capacity);
                cmd.Parameters.AddWithValue("@rate", room.Rate);

                cmd.ExecuteNonQuery();
            }

            return true;
        }

        public bool HasTenantRecords(int roomId)
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string sql =
                    "SELECT COUNT(*) FROM tenants WHERE room_id = @id";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", roomId);

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public bool Delete(int roomId)
        {
            if (HasTenantRecords(roomId))
            {
                return false;
            }

            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string sql = "DELETE FROM rooms WHERE room_id = @id";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", roomId);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
