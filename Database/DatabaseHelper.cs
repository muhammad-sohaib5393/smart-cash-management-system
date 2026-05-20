using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;
using SmartCashManagementSystem.Models;

namespace SmartCashManagementSystem.Database
{
    public static class DatabaseHelper
    {
        private static string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app.db");
        private static string connectionString = $"Data Source={dbPath}";

        public static void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                // Check if old Users table exists and has the old MobileNumber column.
                // If yes, we drop the tables to perform a clean database reset.
                bool tableNeedsReset = false;
                try
                {
                    var checkCmd = connection.CreateCommand();
                    checkCmd.CommandText = "SELECT MobileNumber FROM Users LIMIT 1;";
                    using (var reader = checkCmd.ExecuteReader()) { }
                    tableNeedsReset = true;
                }
                catch
                {
                    // Table doesn't exist yet or doesn't have the old MobileNumber column
                }

                if (tableNeedsReset)
                {
                    try
                    {
                        var dropTxCmd = connection.CreateCommand();
                        dropTxCmd.CommandText = "DROP TABLE IF EXISTS Transactions;";
                        dropTxCmd.ExecuteNonQuery();

                        var dropUsersCmd = connection.CreateCommand();
                        dropUsersCmd.CommandText = "DROP TABLE IF EXISTS Users;";
                        dropUsersCmd.ExecuteNonQuery();
                    }
                    catch { }
                }

                // Create Users table WITHOUT the UNIQUE constraint on Username
                var createUsersTableCmd = connection.CreateCommand();
                createUsersTableCmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL DEFAULT '',
                        Username TEXT NOT NULL,
                        Password TEXT NOT NULL,
                        Savings DECIMAL NOT NULL DEFAULT 0,
                        Expenses DECIMAL NOT NULL DEFAULT 0
                    );
                ";
                createUsersTableCmd.ExecuteNonQuery();

                // Create Transactions table
                var createTransactionsTableCmd = connection.CreateCommand();
                createTransactionsTableCmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Transactions (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserId INTEGER NOT NULL,
                        Type TEXT NOT NULL,
                        Amount DECIMAL NOT NULL,
                        Description TEXT NOT NULL,
                        Timestamp DATETIME NOT NULL,
                        FOREIGN KEY(UserId) REFERENCES Users(Id)
                    );
                ";
                createTransactionsTableCmd.ExecuteNonQuery();
            }
        }

        public static bool RegisterUser(string name, string username, string password)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    var cmd = connection.CreateCommand();
                    cmd.CommandText = "INSERT INTO Users (Name, Username, Password, Savings, Expenses) VALUES (@name, @username, @pwd, 0, 0)";
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@pwd", password);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (SqliteException)
            {
                return false;
            }
        }

        public static User? Login(string username, string password)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = "SELECT Id, Name, Username, Password, Savings, Expenses FROM Users WHERE Username = @username AND Password = @pwd";
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@pwd", password);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Username = reader.GetString(2),
                            Password = reader.GetString(3),
                            Savings = reader.GetDecimal(4),
                            Expenses = reader.GetDecimal(5)
                        };
                    }
                }
            }
            return null;
        }

        public static User? GetUserByUsername(string username)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = "SELECT Id, Name, Username, Password, Savings, Expenses FROM Users WHERE Username = @username";
                cmd.Parameters.AddWithValue("@username", username);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Username = reader.GetString(2),
                            Password = reader.GetString(3),
                            Savings = reader.GetDecimal(4),
                            Expenses = reader.GetDecimal(5)
                        };
                    }
                }
            }
            return null;
        }

        public static User? GetUserById(int id)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = "SELECT Id, Name, Username, Password, Savings, Expenses FROM Users WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", id);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Username = reader.GetString(2),
                            Password = reader.GetString(3),
                            Savings = reader.GetDecimal(4),
                            Expenses = reader.GetDecimal(5)
                        };
                    }
                }
            }
            return null;
        }

        public static void AddTransaction(int userId, string type, decimal amount, string description)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                using (var dbTx = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Insert into Transactions table
                        var insertCmd = connection.CreateCommand();
                        insertCmd.CommandText = "INSERT INTO Transactions (UserId, Type, Amount, Description, Timestamp) VALUES (@userId, @type, @amount, @desc, @timestamp)";
                        insertCmd.Parameters.AddWithValue("@userId", userId);
                        insertCmd.Parameters.AddWithValue("@type", type);
                        insertCmd.Parameters.AddWithValue("@amount", amount);
                        insertCmd.Parameters.AddWithValue("@desc", description);
                        insertCmd.Parameters.AddWithValue("@timestamp", DateTime.Now);
                        insertCmd.ExecuteNonQuery();

                        // 2. Update user's aggregate Savings or Expenses
                        var updateCmd = connection.CreateCommand();
                        if (type == "Saving")
                        {
                            updateCmd.CommandText = "UPDATE Users SET Savings = Savings + @amount WHERE Id = @userId";
                        }
                        else
                        {
                            updateCmd.CommandText = "UPDATE Users SET Expenses = Expenses + @amount WHERE Id = @userId";
                        }
                        updateCmd.Parameters.AddWithValue("@amount", amount);
                        updateCmd.Parameters.AddWithValue("@userId", userId);
                        updateCmd.ExecuteNonQuery();

                        dbTx.Commit();
                    }
                    catch
                    {
                        dbTx.Rollback();
                        throw;
                    }
                }
            }
        }

        public static List<Transaction> GetTransactions(int userId)
        {
            var list = new List<Transaction>();
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = "SELECT Id, UserId, Type, Amount, Description, Timestamp FROM Transactions WHERE UserId = @userId ORDER BY Timestamp DESC";
                cmd.Parameters.AddWithValue("@userId", userId);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Transaction
                        {
                            Id = reader.GetInt32(0),
                            UserId = reader.GetInt32(1),
                            Type = reader.GetString(2),
                            Amount = reader.GetDecimal(3),
                            Description = reader.GetString(4),
                            Timestamp = reader.GetDateTime(5)
                        });
                    }
                }
            }
            return list;
        }
    }
}
