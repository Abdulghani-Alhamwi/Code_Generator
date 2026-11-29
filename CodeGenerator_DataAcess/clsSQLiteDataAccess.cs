using System;
using System.Data;
using Microsoft.Data.Sqlite;

namespace CodeGenerator_DataAccess
{
    public class clsSQLiteDataAccess
    {
        public static DataTable? GetAllDatabases()
        {
            DataTable? dtDatabases = null;

            using (SqliteConnection connection = new SqliteConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "PRAGMA database_list";

                using (SqliteCommand Command = new SqliteCommand(query, connection))
                {
                    try
                    {
                        connection.Open();

                        using (SqliteDataReader reader = Command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dtDatabases = new DataTable();
                                dtDatabases.Load(reader);
                            }
                        }
                    }
                    catch
                    {
                        dtDatabases = null;
                    }
                }
            }

            return dtDatabases;
        }

        public static DataTable? GetAllTablesNames()
        {
            DataTable? dtTablesNames = null;

            using (SqliteConnection connection = new SqliteConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT name FROM sqlite_master WHERE type = 'table'
                                 AND name NOT LIKE 'sqlite_%' ORDER BY name";

                using (SqliteCommand Command = new SqliteCommand(query, connection))
                {
                    try
                    {
                        connection.Open();

                        using (SqliteDataReader reader = Command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dtTablesNames = new DataTable();
                                dtTablesNames.Load(reader);
                            }
                        }
                    }
                    catch
                    {
                        dtTablesNames = null;
                    }
                }
            }

            return dtTablesNames;
        }

        public static DataTable? GetAllTableFieldsInfo(string TableName)
        {
            DataTable? dtTableFieldsInfo = null;

            using (SqliteConnection connection = new SqliteConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT name AS COLUMN_NAME, type AS DATA_TYPE, CASE WHEN ""notnull"" = 0 THEN 'YES' ELSE 'NO'
                                 END AS IS_NULLABLE FROM pragma_table_info(@TableName) ORDER BY cid";

                using (SqliteCommand Command = new SqliteCommand(query, connection))
                {
                    Command.Parameters.AddWithValue("@TableName", TableName);
                    try
                    {
                        connection.Open();

                        using (SqliteDataReader reader = Command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dtTableFieldsInfo = new DataTable();
                                dtTableFieldsInfo.Load(reader);
                            }
                        }
                    }
                    catch
                    {
                        dtTableFieldsInfo = null;
                    }
                }
            }

            return dtTableFieldsInfo;
        }
    }
}
