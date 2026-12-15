
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace BoardingHouseGUI
{
    class MoveOutTenant
    {
        public int Id;
        public string Name;
        public string Room;
        public decimal Rent;
        public DateTime MoveIn;

        public override string ToString()
        {
            return Name + "  (Room " + Room + ")";
        }
    }

    class MoveOutRecord
    {
        public string Name;
        public string Room;
        public DateTime? MoveOutDate;
    }

    class MoveOutRepository
    {
        public List<MoveOutTenant> GetActiveTenants()
        {
            List<MoveOutTenant> tenants = new List<MoveOutTenant>();

            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string sql =
                    "SELECT t.tenant_id, t.full_name, t.monthly_rent, " +
                    "t.move_in_date, r.room_number " +
                    "FROM tenants t JOIN rooms r ON r.room_id = t.room_id " +
                    "WHERE t.is_active = 1 ORDER BY t.full_name";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        MoveOutTenant tenant = new MoveOutTenant();

                        tenant.Id = Convert.ToInt32(reader["tenant_id"]);
                        tenant.Name = reader["full_name"].ToString();
                        tenant.Room = reader["room_number"].ToString();
                        tenant.Rent = Convert.ToDecimal(reader["monthly_rent"]);
                        tenant.MoveIn = Convert.ToDateTime(reader["move_in_date"]);

                        tenants.Add(tenant);
                    }
                }
            }

            return tenants;
        }

        public List<MoveOutRecord> GetRecentMoveOuts()
        {
            List<MoveOutRecord> records = new List<MoveOutRecord>();

            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string sql =
                    "SELECT t.full_name, r.room_number, t.move_out_date " +
                    "FROM tenants t JOIN rooms r ON r.room_id = t.room_id " +
                    "WHERE t.is_active = 0 " +
                    "ORDER BY t.move_out_date DESC LIMIT 50";

                MySqlCommand cmd = new MySqlCommand(sql, conn);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        MoveOutRecord record = new MoveOutRecord();

                        record.Name = reader["full_name"].ToString();
                        record.Room = reader["room_number"].ToString();

                        record.MoveOutDate = reader["move_out_date"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(reader["move_out_date"]);

                        records.Add(record);
                    }
                }
            }

            return records;
        }

        public decimal GetUnpaidBalance(MoveOutTenant tenant, DateTime moveOutDate)
        {
            int months = (moveOutDate.Year - tenant.MoveIn.Year) * 12
                       + moveOutDate.Month - tenant.MoveIn.Month + 1;

            if (months < 0)
                months = 0;

            decimal owed = months * tenant.Rent;
            decimal paid = 0;

            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string sql =
                    "SELECT COALESCE(SUM(amount), 0) " +
                    "FROM payments WHERE tenant_id = @id";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", tenant.Id);

                paid = Convert.ToDecimal(cmd.ExecuteScalar());
            }

            return owed - paid;
        }

        public void MoveOut(int tenantId, DateTime moveOutDate)
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string sql =
                    "UPDATE tenants SET is_active = 0, move_out_date = @date " +
                    "WHERE tenant_id = @id";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@date", moveOutDate.Date);
                cmd.Parameters.AddWithValue("@id", tenantId);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
