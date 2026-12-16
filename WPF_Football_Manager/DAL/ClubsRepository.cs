using MySql.Data.MySqlClient;
using System.Data;

namespace WPF_Football_Manager.DAL
{
    public class ClubsRepository
    {
        public DataTable GetAll() => Db.GetTable("SELECT * FROM clubs ORDER BY name");

        public void Add(string name, string city, string stadium, string year)
        {
            const string sql = "INSERT INTO clubs (name, city, stadium, founded_year) VALUES (@name, @city, @stadium, @year)";
            Db.Execute(sql, new[]
            {
                new MySqlParameter("@name", name),
                new MySqlParameter("@city", city),
                new MySqlParameter("@stadium", stadium),
                new MySqlParameter("@year", year)
            });
        }

        public void Update(int id, string name, string city, string stadium, string year)
        {
            const string sql = "UPDATE clubs SET name = @name, city = @city, stadium = @stadium, founded_year = @year WHERE id = @id";
            Db.Execute(sql, new[]
            {
                new MySqlParameter("@id", id),
                new MySqlParameter("@name", name),
                new MySqlParameter("@city", city),
                new MySqlParameter("@stadium", stadium),
                new MySqlParameter("@year", year)
            });
        }

        /// <summary>
        /// Изтрива клуба каскадно в транзакция: първо зависимите мачове и играчи, след това самия клуб.
        /// </summary>
        public void Delete(int id)
        {
            Db.ExecuteInTransaction((conn, tx) =>
            {
                ExecuteNonQuery(conn, tx, "DELETE FROM matches WHERE home_team_id = @id OR away_team_id = @id", id);
                ExecuteNonQuery(conn, tx, "DELETE FROM players WHERE club_id = @id", id);
                ExecuteNonQuery(conn, tx, "DELETE FROM clubs WHERE id = @id", id);
            });
        }

        private static void ExecuteNonQuery(MySqlConnection conn, MySqlTransaction tx, string sql, int id)
        {
            using var cmd = new MySqlCommand(sql, conn, tx);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
