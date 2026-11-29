using CodeGenerator_DataAccess;
using System;
using System.Data;

namespace CodeGenerator_Business
{
    public class clsSQLServerManager
    {

        public static DataTable? GetAllDatabases()
        {
            return clsSQLServerDataAccess.GetAllDatabases();
        }

        public static DataTable? GetAllTablesNames()
        {
            return clsSQLServerDataAccess.GetAllTablesNames();
        }

        public static DataTable? GetAllTableFieldsInfo(string TableName)
        {
            return clsSQLServerDataAccess.GetAllTableFieldsInfo(TableName);
        }
    }
}
