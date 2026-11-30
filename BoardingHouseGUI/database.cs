using MySql.Data.MySqlClient;

namespace BoardingHouseGUI
{
    static class Database
    {
        public const string ConnectionString =
            "server=localhost;port=3306;database=boardinghouse;uid=bhuser;pwd=bh1234;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}