using System;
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
        private const string PhotoPrefix = "MenuPhotos/";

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
                    AddNameColumns(connection);
                    AddStartingPhotos(connection);
                    return;
                }

                bool exists = Count(connection,
                    "SELECT COUNT(*) FROM information_schema.SCHEMATA WHERE SCHEMA_NAME = @Name") > 0;
                try
                {
                    Execute(connection, ReadScript().Replace(ScriptDatabaseName, Quote(databaseName)));
                    AddStartingPhotos(connection);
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

        /// <summary>
        /// Databases made before users had separate name parts only have FullName. This adds
        /// FirstName, MiddleName and LastName, and fills them from FullName: the first word
        /// becomes the first name and the rest the last name. The admin can correct them later.
        /// </summary>
        private void AddNameColumns(MySqlConnection connection)
        {
            if (Count(connection, "SELECT COUNT(*) FROM information_schema.COLUMNS "
                + "WHERE TABLE_SCHEMA = @Name AND TABLE_NAME = 'Users' AND COLUMN_NAME = 'FirstName'") > 0)
            {
                return;
            }

            string table = Quote(databaseName) + ".Users";
            Execute(connection, "ALTER TABLE " + table
                + " ADD COLUMN FirstName VARCHAR(50) NOT NULL DEFAULT '' AFTER UserId,"
                + " ADD COLUMN MiddleName VARCHAR(50) NULL AFTER FirstName,"
                + " ADD COLUMN LastName VARCHAR(50) NOT NULL DEFAULT '' AFTER MiddleName,"
                + " MODIFY COLUMN FullName VARCHAR(160) NOT NULL");
            Execute(connection, "UPDATE " + table + " SET"
                + " FirstName = LEFT(SUBSTRING_INDEX(TRIM(FullName), ' ', 1), 50),"
                + " LastName = IF(LOCATE(' ', TRIM(FullName)) = 0, '',"
                + "     LEFT(TRIM(SUBSTRING(TRIM(FullName), LOCATE(' ', TRIM(FullName)) + 1)), 50))");
        }

        /// <summary>
        /// Gives the starting menu items their pictures from Database\Photos. The file name is the
        /// name of the item. Nothing happens when the menu already has a picture.
        /// </summary>
        private void AddStartingPhotos(MySqlConnection connection)
        {
            string table = Quote(databaseName) + ".MenuItems";
            if (Count(connection, "SELECT COUNT(*) FROM " + table + " WHERE Photo IS NOT NULL") > 0)
            {
                return;
            }

            Assembly assembly = Assembly.GetExecutingAssembly();
            foreach (string resource in assembly.GetManifestResourceNames())
            {
                if (!resource.StartsWith(PhotoPrefix, StringComparison.Ordinal))
                {
                    continue;
                }
                using (Stream stream = assembly.GetManifestResourceStream(resource))
                using (var photo = new MemoryStream())
                using (var command = new MySqlCommand(
                    "UPDATE " + table + " SET Photo = @Photo WHERE Name = @ItemName", connection))
                {
                    stream.CopyTo(photo);
                    command.Parameters.AddWithValue("@Photo", photo.ToArray());
                    command.Parameters.AddWithValue("@ItemName",
                        Path.GetFileNameWithoutExtension(resource.Substring(PhotoPrefix.Length)));
                    command.ExecuteNonQuery();
                }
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
