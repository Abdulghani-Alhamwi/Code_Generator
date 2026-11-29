using CodeGenerator_Business;
using CodeGenerator_DataAccess;
using System.Data;

namespace CodeGenerator_Engine
{
    public class clsCodeGenerationManager
    {
        public enum enDatabaseEngine { SQLServer = 0, SQLite = 1};

        public enDatabaseEngine DatabaseEngine { get; set; }
        public FileInfo DataAccessLayerPathInfo { get; set; }
        public FileInfo BusinessLayerPathInfo { get; set; }
        public clsVisualStudioManager.enDotNetVersion Version { get; set; }

        public clsCodeGenerationManager(string DataAccessLayerDirectoryPath, string BusinessLayerDirectoryPath, clsVisualStudioManager.enDotNetVersion ProjectsVersion
            , enDatabaseEngine DatabaseEngine, string DatabaseName)
        {
            DataAccessLayerPathInfo = new FileInfo(DataAccessLayerDirectoryPath);
            BusinessLayerPathInfo = new FileInfo(BusinessLayerDirectoryPath);
            Version = ProjectsVersion;

            this.DatabaseEngine = DatabaseEngine;

            clsDataAccessSettings.ConnectionString?.Replace("master", DatabaseName);
        }

        public static void SetConnectionString(string Server, string Database, string UserID, string Password)
        {
            clsDataAccessSettings.ConnectionString = $"Server = {Server};Database = {Database};User ID = {UserID};Password = {Password};TrustServerCertificate=True;";
        }

        public bool GenerateDataAccessLayer()
        {
            if (!clsVisualStudioManager.GenerateClassLibraryProject(DataAccessLayerPathInfo.Name, Version, DataAccessLayerPathInfo.DirectoryName ?? ""))
                return false; 

            if (!clsVisualStudioManager.DeleteClassFromProject("Class1", DataAccessLayerPathInfo.FullName))
                return false;

            if (!_AddClassesInsideDataAccess())
                return false;

            return true;
        }

        private bool _AddClassesInsideDataAccess()
        {
            DataTable? Tables;

            switch (DatabaseEngine)
            {
                case enDatabaseEngine.SQLServer:

                    Tables = clsSQLServerDataAccess.GetAllTablesNames();
                    if (Tables != null)
                    {
                        foreach (DataRow row in Tables.Rows)
                        {
                            if (!clsVisualStudioManager.AddNewClassInsideProject(row["name"].ToString(), DataAccessLayerPathInfo.FullName))
                                return false;
                        }
                        return true;
                    }

                    else
                        return false;

                case enDatabaseEngine.SQLite:

                    Tables = clsSQLiteDataAccess.GetAllTablesNames();
                    if (Tables != null)
                    {
                        foreach (DataRow row in Tables.Rows)
                        {
                            if (!clsVisualStudioManager.AddNewClassInsideProject(row["name"].ToString(), DataAccessLayerPathInfo.FullName))
                                return false;
                        }
                        return true;
                    }

                    else
                        return false;
            }

            return false;
        }

        private bool _AddClassesInsideBusinessLayer()
        {
            DataTable? Tables;

            switch (DatabaseEngine)
            {
                case enDatabaseEngine.SQLServer:

                    Tables = clsSQLServerDataAccess.GetAllTablesNames();
                    if (Tables != null)
                    {
                        foreach (DataRow row in Tables.Rows)
                        {
                            if (!clsVisualStudioManager.AddNewClassInsideProject(row["name"].ToString(), BusinessLayerPathInfo.FullName))
                                return false;
                        }
                        return true;
                    }

                    else
                        return false;

                case enDatabaseEngine.SQLite:

                    Tables = clsSQLiteDataAccess.GetAllTablesNames();
                    if (Tables != null)
                    {
                        foreach (DataRow row in Tables.Rows)
                        {
                            if (!clsVisualStudioManager.AddNewClassInsideProject(row["name"].ToString(), BusinessLayerPathInfo.FullName))
                                return false;
                        }
                        return true;
                    }

                    else
                        return false;
            }

            return false;
        }

        public bool GenerateBusinessLayer()
        {
            if (!clsVisualStudioManager.GenerateClassLibraryProject(BusinessLayerPathInfo.Name, Version , BusinessLayerPathInfo.DirectoryName ?? ""))
                return false;

            if (!clsVisualStudioManager.DeleteClassFromProject("Class1", BusinessLayerPathInfo.FullName))
                return false;

            if (!_AddClassesInsideBusinessLayer())
                return false;

            return true;
        }
    }
}
