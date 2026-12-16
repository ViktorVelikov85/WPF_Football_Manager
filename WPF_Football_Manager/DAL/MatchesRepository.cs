using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using WPF_Football_Manager.Models;

namespace WPF_Football_Manager.DAL
{
    public class MatchesRepository
    {
        public DataTable GetMatchesByLeague(int leagueId)
        {
            const string sql = @"
                SELECT m.id, m.round_no,
                       m.home_team_id, m.away_team_id,
                       h.name AS home_team,
                       a.name AS away_team,
                       m.home_score, m.away_score,
                       m.match_date, m.is_played
                FROM matches m
                JOIN clubs h ON m.home_team_id = h.id
                JOIN clubs a ON m.away_team_id = a.id
                WHERE m.league_id = @leagueId
                ORDER BY m.round_no ASC, m.id ASC";

            return Db.GetTable(sql, new[] { new MySqlParameter("@leagueId", leagueId) });
        }

        public void DeleteByLeague(int leagueId)
        {
            Db.Execute("DELETE FROM matches WHERE league_id = @leagueId", new[] { new MySqlParameter("@leagueId", leagueId) });
        }

        /// <summary>
        /// Записва целия генериран график на мачовете в една транзакция за по-добра производителност и консистентност.
        /// </summary>
        public void SaveMatches(List<Match> matches)
        {
            const string sql = @"
                INSERT INTO matches (league_id, round_no, home_team_id, away_team_id, match_date)
                VALUES (@leagueId, @roundNo, @homeId, @awayId, @mDate)";

            Db.ExecuteInTransaction((conn, tx) =>
            {
                foreach (Match match in matches)
                {
                    using var cmd = new MySqlCommand(sql, conn, tx);
                    cmd.Parameters.AddWithValue("@leagueId", match.LeagueId);
                    cmd.Parameters.AddWithValue("@roundNo", match.RoundNo);
                    cmd.Parameters.AddWithValue("@homeId", match.HomeTeamId);
                    cmd.Parameters.AddWithValue("@awayId", match.AwayTeamId);
                    cmd.Parameters.AddWithValue("@mDate", (object?)match.MatchDate ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            });
        }

        public void Update(Match match)
        {
            const string sql = @"
                UPDATE matches
                SET home_score = @hScore,
                    away_score = @aScore,
                    is_played = @isPlayed,
                    match_date = @mDate
                WHERE id = @id";

            Db.Execute(sql, new[]
            {
                new MySqlParameter("@hScore", (object?)match.HomeScore ?? DBNull.Value),
                new MySqlParameter("@aScore", (object?)match.AwayScore ?? DBNull.Value),
                new MySqlParameter("@isPlayed", match.IsPlayed),
                new MySqlParameter("@mDate", (object?)match.MatchDate ?? DBNull.Value),
                new MySqlParameter("@id", match.Id)
            });
        }
    }
}
