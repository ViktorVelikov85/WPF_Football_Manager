using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;
using WPF_Football_Manager.Models;

namespace WPF_Football_Manager.DAL
{
    public class LeaguesRepository
    {
        public DataTable GetAll()
        {
            const string sql = "SELECT id, name, season FROM leagues ORDER BY season DESC, name ASC";
            return Db.GetTable(sql);
        }

        public void Add(League league)
        {
            const string sql = "INSERT INTO leagues (name, season) VALUES (@name, @season)";
            Db.Execute(sql, BuildParameters(league));
        }

        public void Update(League league)
        {
            const string sql = "UPDATE leagues SET name = @name, season = @season WHERE id = @id";
            var parameters = new List<MySqlParameter>(BuildParameters(league))
            {
                new MySqlParameter("@id", league.Id)
            };
            Db.Execute(sql, parameters.ToArray());
        }

        public void Delete(int id)
        {
            Db.Execute("DELETE FROM leagues WHERE id = @id", new[] { new MySqlParameter("@id", id) });
        }

        private static MySqlParameter[] BuildParameters(League league)
        {
            return new[]
            {
                new MySqlParameter("@name", league.Name),
                new MySqlParameter("@season", league.Season)
            };
        }
    }
}
