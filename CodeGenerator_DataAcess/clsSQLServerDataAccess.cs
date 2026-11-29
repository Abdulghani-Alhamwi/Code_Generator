using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace CodeGenerator_DataAccess
{
    public class clsSQLServerDataAccess
    {
        public static DataTable? GetAllDatabases()
        {
            DataTable? dtDatabases = null;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
            string query = @"SELECT database_id, name, state_desc FROM sys.databases
                             WHERE name NOT IN ('master', 'tempdb', 'model', 'msdb') ORDER BY name";

                using (SqlCommand Command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = Command.ExecuteReader())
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

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT name FROM sys.tables ORDER BY name;";

                using (SqlCommand Command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = Command.ExecuteReader())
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

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
                                 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @TableName
                                 ORDER BY ORDINAL_POSITION;";

                using (SqlCommand Command = new SqlCommand(query, connection))
                {
                    Command.Parameters.AddWithValue("@TableName", TableName);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = Command.ExecuteReader())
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
