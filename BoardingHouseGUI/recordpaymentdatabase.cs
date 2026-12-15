
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace BoardingHouseGUI
{
    class Payment
    {
        public int Id;
        public int TenantId;
        public string TenantName;
        public decimal Amount;
        public DateTime PaymentDate;
        public DateTime MonthCovered;
        public string Method;
    }

    class PaymentTenant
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

    class PaymentMonthStatus
    {
        public decimal Paid;
        public decimal CreditIn;
        public decimal Balance;
        public decimal CreditOut;
    }

    class PaymentRepository
    {
        public List<PaymentTenant> GetActiveTenants()
        {
            List<PaymentTenant> tenants = new List<PaymentTenant>();

            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "SELECT t.tenant_id, t.full_name, t.monthly_rent, " +
                    "t.move_in_date, r.room_number " +
                    "FROM tenants t JOIN rooms r ON r.room_id = t.room_id " +
                    "WHERE t.is_active = 1 ORDER BY t.full_name", conn);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        PaymentTenant tenant = new PaymentTenant();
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

        public PaymentMonthStatus GetMonthStatus(PaymentTenant tenant, DateTime month)
        {
            PaymentMonthStatus result = new PaymentMonthStatus();
            result.Balance = tenant.Rent;

            Dictionary<DateTime, decimal> paidByMonth =
                new Dictionary<DateTime, decimal>();

            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "SELECT month_covered, SUM(amount) AS total FROM payments " +
                    "WHERE tenant_id = @tenant AND month_covered <= @month " +
                    "GROUP BY month_covered", conn);

                cmd.Parameters.AddWithValue("@tenant", tenant.Id);
                cmd.Parameters.AddWithValue("@month", month);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime m = Convert.ToDateTime(reader["month_covered"]);
                        m = new DateTime(m.Year, m.Month, 1);

                        decimal already;
                        paidByMonth.TryGetValue(m, out already);
                        paidByMonth[m] = already + Convert.ToDecimal(reader["total"]);
                    }
                }
            }

            DateTime start = new DateTime(tenant.MoveIn.Year, tenant.MoveIn.Month, 1);

            foreach (DateTime m in paidByMonth.Keys)
            {
                if (m < start)
                    start = m;
            }

            if (start > month)
                start = month;

            decimal credit = 0;

            for (DateTime m = start; m <= month; m = m.AddMonths(1))
            {
                decimal paid;
                paidByMonth.TryGetValue(m, out paid);

                decimal available = credit + paid;

                if (m == month)
                {
                    result.Paid = paid;
                    result.CreditIn = credit;
                    result.Balance = Math.Max(0, tenant.Rent - available);
                    result.CreditOut = Math.Max(0, available - tenant.Rent);
                }

                credit = Math.Max(0, available - tenant.Rent);
            }

            return result;
        }

        public void Add(Payment payment)
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "INSERT INTO payments " +
                    "(tenant_id, amount, payment_date, month_covered, method) " +
                    "VALUES (@tenant, @amount, @date, @month, @method)", conn);

                cmd.Parameters.AddWithValue("@tenant", payment.TenantId);
                cmd.Parameters.AddWithValue("@amount", payment.Amount);
                cmd.Parameters.AddWithValue("@date", payment.PaymentDate.Date);
                cmd.Parameters.AddWithValue("@month", payment.MonthCovered);
                cmd.Parameters.AddWithValue("@method", payment.Method);

                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int paymentId)
        {
            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "DELETE FROM payments WHERE payment_id = @id", conn);

                cmd.Parameters.AddWithValue("@id", paymentId);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Payment> GetRecent()
        {
            List<Payment> payments = new List<Payment>();

            using (MySqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "SELECT p.payment_id, p.payment_date, t.full_name, " +
                    "p.amount, p.month_covered, p.method " +
                    "FROM payments p JOIN tenants t ON t.tenant_id = p.tenant_id " +
                    "ORDER BY p.payment_id DESC LIMIT 50", conn);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Payment payment = new Payment();
                        payment.Id = Convert.ToInt32(reader["payment_id"]);
                        payment.PaymentDate = Convert.ToDateTime(reader["payment_date"]);
                        payment.TenantName = reader["full_name"].ToString();
                        payment.Amount = Convert.ToDecimal(reader["amount"]);
                        payment.MonthCovered = Convert.ToDateTime(reader["month_covered"]);
                        payment.Method = reader["method"].ToString();

                        payments.Add(payment);
                    }
                }
            }

            return payments;
        }
    }
}
