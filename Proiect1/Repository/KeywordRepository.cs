using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Proiect1.Repository
{
    public sealed class KeywordRepository
    {
        // Singleton sigur pentru mai multe fire: Lazy<T>
        private static readonly Lazy<KeywordRepository> _instance =
            new(() => new KeywordRepository("Data Source=keywords.db"));

        public static KeywordRepository Instance => _instance.Value;

        private readonly string _connectionString;

        private KeywordRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Creează tabela dacă nu există
        public async Task InitializeAsync()
        {
            using var con = new SqliteConnection(_connectionString);
            await con.OpenAsync();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Keywords (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Keyword TEXT NOT NULL UNIQUE COLLATE NOCASE
                );";
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<List<string>> GetAllAsync()
        {
            using var con = new SqliteConnection(_connectionString);
            await con.OpenAsync();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT Keyword FROM Keywords ORDER BY Keyword";
            using var reader = await cmd.ExecuteReaderAsync();
            var keywords = new List<string>();
            while (await reader.ReadAsync())
            {
                keywords.Add(reader.GetString(0));
            }
            return keywords;
        }

        // Returnează true dacă s-a adăugat, false dacă există deja
        public async Task<bool> AddAsync(string keyword)
        {
            using var con = new SqliteConnection(_connectionString);
            await con.OpenAsync();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "INSERT INTO Keywords (Keyword) VALUES (@keyword)";
            cmd.Parameters.AddWithValue("@keyword", keyword);

            try
            {
                await cmd.ExecuteNonQueryAsync();
                return true;
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                return false;
            }
        }

        public async Task<bool> DeleteAsync(string keyword)
        {
            using var con = new SqliteConnection(_connectionString);
            await con.OpenAsync();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "DELETE FROM Keywords WHERE Keyword = @keyword";
            cmd.Parameters.AddWithValue("@keyword", keyword);
            return await cmd.ExecuteNonQueryAsync() == 1;
        }
    }
}
