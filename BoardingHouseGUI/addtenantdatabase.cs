
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace BoardingHouseGUI
{
    // Tenant Model
    public class Tenant
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Contact { get; set; }
        public int RoomId { get; set; }
        public string RoomNumber { get; set; }
        public decimal Rent { get; set; }
        public DateTime MoveIn { get; set; }
    }

    // Tenant Repository
    public class TenantRepository
    {
        // Get rooms that still have available beds
        public List<Room> GetAvailableRooms()
        {
            List<Room> rooms = new List<Room>();

            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string sql =
                    "SELECT r.room_id, r.room_number, r.monthly_rate, r.capacity, " +
                    "(SELECT COUNT(*) FROM tenants t " +
                    "WHERE t.room_id = r.room_id AND t.is_active = 1) AS occupied " +
                    "FROM rooms r " +
                    "WHERE r.capacity > (SELECT COUNT(*) FROM tenants t " +
                    "WHERE t.room_id = r.room_id AND t.is_active = 1) " +
                    "ORDER BY r.room_number";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Room room = new Room();

                        room.Id = Convert.ToInt32(reader["room_id"]);
                        room.Number = reader["room_number"].ToString();
                        room.Rate = Convert.ToDecimal(reader["monthly_rate"]);
                        room.Capacity = Convert.ToInt32(reader["capacity"]);
                        room.Occupied = Convert.ToInt32(reader["occupied"]);

                        rooms.Add(room);
                    }
                }
            }

            return rooms;
        }

        // Get all active tenants
        public List<Tenant> GetActive()
        {
            List<Tenant> tenants = new List<Tenant>();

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
                        Tenant tenant = new Tenant();

                        tenant.Id = Convert.ToInt32(reader["tenant_id"]);
                        tenant.Name = reader["full_name"].ToString();
                        tenant.Contact = reader["contact_number"].ToString();
                        tenant.RoomNumber = reader["room_number"].ToString();
                        tenant.Rent = Convert.ToDecimal(reader["monthly_rent"]);
                        tenant.MoveIn = Convert.ToDateTime(reader["move_in_date"]);

                        tenants.Add(tenant);
                    }
                }
            }

            return tenants;
        }

        // Add a tenant
        public void Add(Tenant tenant)
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string sql =
                    "INSERT INTO tenants " +
                    "(full_name, contact_number, room_id, move_in_date, monthly_rent) " +
                    "VALUES (@name, @contact, @room, @date, @rent)";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@name", tenant.Name);
                cmd.Parameters.AddWithValue("@contact", tenant.Contact);
                cmd.Parameters.AddWithValue("@room", tenant.RoomId);
                cmd.Parameters.AddWithValue("@date", tenant.MoveIn.Date);
                cmd.Parameters.AddWithValue("@rent", tenant.Rent);

                cmd.ExecuteNonQuery();
            }
        }

        // Deactivate a tenant instead of permanently deleting the record
        public void Deactivate(int tenantId)
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string sql =
                    "UPDATE tenants SET is_active = 0 WHERE tenant_id = @id";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", tenantId);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
