using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace WPF_Football_Manager.DAL
{
    public class TransfersRepository
    {
        /// <summary>
        /// Записва трансфера в историята и сменя клубната принадлежност на играча в една транзакция.
        /// </summary>
        public void AddTransfer(int playerId, int? fromClubId, int toClubId, DateTime date, decimal fee)
        {
            const string sqlInsertTransfer = @"
                INSERT INTO transfers (PlayerId, FromClubId, ToClubId, TransferDate, Fee)
                VALUES (@pId, @fId, @tId, @date, @fee)";

            const string sqlUpdatePlayerClub = "UPDATE players SET club_id = @tId WHERE id = @pId";

            Db.ExecuteInTransaction((conn, tx) =>
            {
                using (var insertCmd = new MySqlCommand(sqlInsertTransfer, conn, tx))
                {
                    insertCmd.Parameters.AddWithValue("@pId", playerId);
                    insertCmd.Parameters.AddWithValue("@fId", (object?)fromClubId ?? DBNull.Value);
                    insertCmd.Parameters.AddWithValue("@tId", toClubId);
                    insertCmd.Parameters.AddWithValue("@date", date);
                    insertCmd.Parameters.AddWithValue("@fee", fee);
                    insertCmd.ExecuteNonQuery();
                }

                using (var updateCmd = new MySqlCommand(sqlUpdatePlayerClub, conn, tx))
                {
                    updateCmd.Parameters.AddWithValue("@tId", toClubId);
                    updateCmd.Parameters.AddWithValue("@pId", playerId);
                    updateCmd.ExecuteNonQuery();
                }
            });
        }

        public DataTable GetTransfers(string searchTerm = "")
        {
            // LEFT JOIN за стария клуб, защото свободните агенти имат NULL стойност в FromClubId
            string sql = @"
                SELECT p.full_name AS player_name,
                       COALESCE(c1.name, 'Свободен агент') AS old_club_name,
                       c2.name AS new_club_name,
                       t.TransferDate AS transfer_date,
                       t.Fee AS transfer_fee
                FROM transfers t
                JOIN players p ON t.PlayerId = p.id
                LEFT JOIN clubs c1 ON t.FromClubId = c1.id
                JOIN clubs c2 ON t.ToClubId = c2.id";

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                sql += " WHERE p.full_name LIKE @search ORDER BY t.TransferDate DESC";
                return Db.GetTable(sql, new[] { new MySqlParameter("@search", $"%{searchTerm}%") });
            }

            sql += " ORDER BY t.TransferDate DESC";
            return Db.GetTable(sql);
        }
    }
}
