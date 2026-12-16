using MySql.Data.MySqlClient;
using System.Collections.Generic;
using System.Data;
using WPF_Football_Manager.Models;

namespace WPF_Football_Manager.DAL
{
    public class PlayersRepository
    {
        /// <summary>
        /// Изгражда динамична параметризирана заявка според активните филтри (клуб, позиция, търсене по име).
        /// </summary>
        public DataTable GetFiltered(int? clubId, string position, string searchTerm)
        {
            string sql = @"
                SELECT p.id, p.full_name, c.name AS club_name, p.club_id,
                       p.position, p.shirt_number, p.birth_date, p.status
                FROM players p
                JOIN clubs c ON p.club_id = c.id
                WHERE 1 = 1";

            var parameters = new List<MySqlParameter>();

            if (clubId.HasValue && clubId.Value > 0)
            {
                sql += " AND p.club_id = @clubId";
                parameters.Add(new MySqlParameter("@clubId", clubId.Value));
            }

            if (!string.IsNullOrEmpty(position) && position != "Всички")
            {
                sql += " AND p.position = @pos";
                parameters.Add(new MySqlParameter("@pos", position));
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                sql += " AND p.full_name LIKE @search";
                parameters.Add(new MySqlParameter("@search", $"%{searchTerm}%"));
            }

            sql += " ORDER BY p.full_name ASC";
            return Db.GetTable(sql, parameters.ToArray());
        }

        public void Add(Player player)
        {
            const string sql = @"
                INSERT INTO players (club_id, full_name, birth_date, position, shirt_number, status)
                VALUES (@clubId, @fullName, @birthDate, @position, @shirtNumber, @status)";

            Db.Execute(sql, BuildParameters(player));
        }

        public void Update(Player player)
        {
            const string sql = @"
                UPDATE players
                SET club_id = @clubId,
                    full_name = @fullName,
                    birth_date = @birthDate,
                    position = @position,
                    shirt_number = @shirtNumber,
                    status = @status
                WHERE id = @id";

            var parameters = new List<MySqlParameter>(BuildParameters(player))
            {
                new MySqlParameter("@id", player.Id)
            };
            Db.Execute(sql, parameters.ToArray());
        }

        public void Delete(int id)
        {
            Db.Execute("DELETE FROM players WHERE id = @id", new[] { new MySqlParameter("@id", id) });
        }

        private static MySqlParameter[] BuildParameters(Player player)
        {
            return new[]
            {
                new MySqlParameter("@clubId", player.ClubId),
                new MySqlParameter("@fullName", player.FullName),
                new MySqlParameter("@birthDate", player.BirthDate.ToString("yyyy-MM-dd")),
                new MySqlParameter("@position", player.Position),
                new MySqlParameter("@shirtNumber", player.ShirtNumber),
                new MySqlParameter("@status", player.Status)
            };
        }

        public DataTable GetTopScorers()
        {
            const string sql = @"
                SELECT p.full_name, c.name AS club_name, COUNT(g.id) AS goals_count
                FROM match_goals g
                JOIN players p ON g.player_id = p.id
                JOIN clubs c ON p.club_id = c.id
                GROUP BY p.id, p.full_name, c.name
                ORDER BY goals_count DESC
                LIMIT 3";

            return Db.GetTable(sql);
        }

        public DataTable GetTopPlayersByCards()
        {
            const string sql = @"
                SELECT full_name, club_name, yellow_cards, red_cards
                FROM (
                    SELECT p.full_name,
                           cl.name AS club_name,
                           SUM(CASE WHEN c.card_type = 'Жълт картон' THEN 1 ELSE 0 END) AS yellow_cards,
                           SUM(CASE WHEN c.card_type = 'Червен картон' THEN 1 ELSE 0 END) AS red_cards
                    FROM match_cards c
                    JOIN players p ON p.id = c.player_id
                    JOIN clubs cl ON p.club_id = cl.id
                    GROUP BY p.id, p.full_name, cl.name
                ) AS card_summary
                WHERE (yellow_cards + red_cards) > 0
                ORDER BY (yellow_cards + red_cards) DESC
                LIMIT 5";

            return Db.GetTable(sql);
        }

        public DataTable GetTopPlayersByFouls()
        {
            const string sql = @"
                SELECT p.full_name, c.name AS club_name, COUNT(*) AS fouls_count
                FROM match_fouls f
                JOIN players p ON f.player_id = p.id
                JOIN clubs c ON p.club_id = c.id
                GROUP BY p.id, p.full_name, c.name
                ORDER BY fouls_count DESC
                LIMIT 3";

            return Db.GetTable(sql);
        }
    }
}
