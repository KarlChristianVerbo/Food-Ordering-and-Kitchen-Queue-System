using System.IO;
using System.Reflection;
using MySqlConnector;

namespace Food_Ordering_and_Kitchen_Queue_System.DBContext
{
    /// <summary>Creates the database from Database\OrderNamoDB.sql when it does not exist yet.</summary>
    public class DatabaseInitializer
    {
        private const string ScriptResource = "OrderNamoDB.sql";
        private const string ScriptDatabaseName = "OrderNamoDB";

        private readonly string databaseName;
        private readonly string serverConnectionString;

        public DatabaseInitializer(string connectionString)
        {
            var builder = new MySqlConnectionStringBuilder(connectionString);
            databaseName = builder.Database;
            // Connect to the server only, because the database may not exist yet.
            builder.Database = string.Empty;
            serverConnectionString = builder.ConnectionString;
        }

        public void EnsureCreated()
        {
            using (var connection = new MySqlConnection(serverConnectionString))
            {
                connection.Open();
                if (Count(connection, "SELECT COUNT(*) FROM information_schema.TABLES "
                    + "WHERE TABLE_SCHEMA = @Name AND TABLE_NAME = 'ActivityRecords'") > 0)
                {
                    AddPhotoColumn(connection);
                    return;
                }

                bool exists = Count(connection,
                    "SELECT COUNT(*) FROM information_schema.SCHEMATA WHERE SCHEMA_NAME = @Name") > 0;
                try
                {
                    Execute(connection, ReadScript().Replace(ScriptDatabaseName, Quote(databaseName)));
                }
                catch
                {
                    // Do not leave a half-made database behind.
                    if (!exists)
                    {
                        Execute(connection, "DROP DATABASE IF EXISTS " + Quote(databaseName));
                    }
                    throw;
                }
            }
        }

        /// <summary>Databases that were made before the menu had pictures do not have this column yet.</summary>
        private void AddPhotoColumn(MySqlConnection connection)
        {
            if (Count(connection, "SELECT COUNT(*) FROM information_schema.COLUMNS "
                + "WHERE TABLE_SCHEMA = @Name AND TABLE_NAME = 'MenuItems' AND COLUMN_NAME = 'Photo'") == 0)
            {
                Execute(connection, "ALTER TABLE " + Quote(databaseName) + ".MenuItems ADD COLUMN Photo MEDIUMBLOB NULL");
            }
        }

        private long Count(MySqlConnection connection, string sql)
        {
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Name", databaseName);
                return (long)command.ExecuteScalar();
            }
        }

        private static void Execute(MySqlConnection connection, string sql)
        {
            using (var command = new MySqlCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }

        private static string Quote(string name)
        {
            return "`" + name.Replace("`", "``") + "`";
        }

        private static string ReadScript()
        {
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ScriptResource))
            using (var reader = new StreamReader(stream))
            {
                return reader.ReadToEnd();
            }
        }
    }
}
