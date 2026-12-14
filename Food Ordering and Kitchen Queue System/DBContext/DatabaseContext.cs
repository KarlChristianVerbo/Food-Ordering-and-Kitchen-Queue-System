using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using Food_Ordering_and_Kitchen_Queue_System.Interfaces;
using MySqlConnector;

namespace Food_Ordering_and_Kitchen_Queue_System.DBContext
{
    /// <summary>Opens the MySQL connection and runs the commands of the managers.</summary>
    public class DatabaseContext : IDatabase
    {
        // XAMPP turns strict mode off, and then MySQL silently cuts text that is too long.
        private const string StrictMode =
            "SET SESSION sql_mode = 'STRICT_ALL_TABLES,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION'";

        private readonly string connectionString;

        public DatabaseContext(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public List<T> Query<T>(string sql, Func<IDataRecord, T> map, object parameters = null)
        {
            using (MySqlConnection connection = OpenConnection())
            {
                return new DbSession(connection, null).Query(sql, map, parameters);
            }
        }

        public T Scalar<T>(string sql, object parameters = null)
        {
            using (MySqlConnection connection = OpenConnection())
            {
                return new DbSession(connection, null).Scalar<T>(sql, parameters);
            }
        }

        public int Execute(string sql, object parameters = null)
        {
            using (MySqlConnection connection = OpenConnection())
            {
                return new DbSession(connection, null).Execute(sql, parameters);
            }
        }

        public void InTransaction(Action<IDbSession> work)
        {
            using (MySqlConnection connection = OpenConnection())
            using (MySqlTransaction transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                // Leaving without Commit undoes everything.
                work(new DbSession(connection, transaction));
                transaction.Commit();
            }
        }

        private MySqlConnection OpenConnection()
        {
            var connection = new MySqlConnection(connectionString);
            try
            {
                connection.Open();
                using (var command = new MySqlCommand(StrictMode, connection))
                {
                    command.ExecuteNonQuery();
                }
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        private class DbSession : IDbSession
        {
            private readonly MySqlConnection connection;
            private readonly MySqlTransaction transaction;

            public DbSession(MySqlConnection connection, MySqlTransaction transaction)
            {
                this.connection = connection;
                this.transaction = transaction;
            }

            public List<T> Query<T>(string sql, Func<IDataRecord, T> map, object parameters = null)
            {
                var rows = new List<T>();
                using (MySqlCommand command = CreateCommand(sql, parameters))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rows.Add(map(reader));
                    }
                }
                return rows;
            }

            public T Scalar<T>(string sql, object parameters = null)
            {
                using (MySqlCommand command = CreateCommand(sql, parameters))
                {
                    object value = command.ExecuteScalar();
                    return value == null || value == DBNull.Value
                        ? default(T)
                        : (T)Convert.ChangeType(value, typeof(T));
                }
            }

            public int Execute(string sql, object parameters = null)
            {
                using (MySqlCommand command = CreateCommand(sql, parameters))
                {
                    return command.ExecuteNonQuery();
                }
            }

            private MySqlCommand CreateCommand(string sql, object parameters)
            {
                var command = new MySqlCommand(sql, connection, transaction);
                if (parameters != null)
                {
                    foreach (PropertyInfo property in parameters.GetType().GetProperties())
                    {
                        command.Parameters.Add(CreateParameter(property.Name, property.GetValue(parameters)));
                    }
                }
                return command;
            }

            private static MySqlParameter CreateParameter(string name, object value)
            {
                if (value is Enum)
                {
                    value = value.ToString();
                }
                return new MySqlParameter("@" + name, value ?? DBNull.Value);
            }
        }
    }
}
