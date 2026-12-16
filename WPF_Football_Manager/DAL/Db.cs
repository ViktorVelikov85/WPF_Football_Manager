using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace WPF_Football_Manager.DAL
{
    public static class Db
    {
        public static string connString = "server=localhost;database=wpf_football_manager;uid=root;pwd=;charset=utf8;";

        public static MySqlConnection GetConnection() => new MySqlConnection(connString);

        public static void Execute(string sql, MySqlParameter[]? parameters = null)
        {
            using MySqlConnection conn = GetConnection();
            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);
            if (parameters != null)
            {
                cmd.Parameters.AddRange(parameters);
            }

            cmd.ExecuteNonQuery();
        }

        public static DataTable GetTable(string sql, MySqlParameter[]? parameters = null)
        {
            var table = new DataTable();

            using MySqlConnection conn = GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            if (parameters != null)
            {
                cmd.Parameters.AddRange(parameters);
            }

            using var adapter = new MySqlDataAdapter(cmd);
            adapter.Fill(table);

            return table;
        }

        /// <summary>
        /// Изпълнява поредица от SQL команди в рамките на една атомарна транзакция.
        /// При възникване на грешка всички промени се отменят автоматично (Rollback).
        /// </summary>
        public static void ExecuteInTransaction(Action<MySqlConnection, MySqlTransaction> action)
        {
            using MySqlConnection conn = GetConnection();
            conn.Open();

            using MySqlTransaction transaction = conn.BeginTransaction();
            try
            {
                action(conn, transaction);
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
