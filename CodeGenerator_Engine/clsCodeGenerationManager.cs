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
        public string SolutionPath { get; set; }

        public clsVisualStudioManager.enDotNetVersion Version { get; set; }

        public clsCodeGenerationManager(string DataAccessLayerDirectoryPath, string BusinessLayerDirectoryPath, clsVisualStudioManager.enDotNetVersion ProjectsVersion
            , enDatabaseEngine DatabaseEngine, string DatabaseName)
        {
            DataAccessLayerPathInfo = new FileInfo(DataAccessLayerDirectoryPath);
            BusinessLayerPathInfo = new FileInfo(BusinessLayerDirectoryPath);
            Version = ProjectsVersion;

            string SolutionName = clsVisualStudioManager.GetAppropriateSolutionName(DataAccessLayerPathInfo.Name);
            string FilePath = DataAccessLayerPathInfo.FullName;
            SolutionPath = FilePath.Replace(DataAccessLayerPathInfo.Name, SolutionName) + "\\" +SolutionName + ".slnx";

            this.DatabaseEngine = DatabaseEngine;

            clsDataAccessSettings.ConnectionString?.Replace("master", DatabaseName);
        }

        public static void SetConnectionString(string Server, string Database, string UserID, string Password)
        {
            clsDataAccessSettings.ConnectionString = $"Server = {Server};Database = {Database};User ID = {UserID};Password = {Password};TrustServerCertificate=True;";
        }

        public async Task<bool> GenerateDataAccessLayer()
        {
            if (!await clsVisualStudioManager.GenerateClassLibraryProject(DataAccessLayerPathInfo.Name, Version, DataAccessLayerPathInfo.DirectoryName ?? ""))
                return false; 

            if (!clsVisualStudioManager.DeleteClassFromProject("Class1", DataAccessLayerPathInfo.FullName))
                return false;

            string PackageName = (DatabaseEngine == enDatabaseEngine.SQLServer) ? "Microsoft.Data.SqlClient" : "Microsoft.Data.Sqlite";

            await clsVisualStudioManager.InstallPackage(DataAccessLayerPathInfo.FullName, PackageName);    

            if (!await _AddClassesInDataAccessLayer())
                return false;


            return true;
        }

        private async Task<bool> _AddClassesInDataAccessLayer()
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
                            if (!await clsVisualStudioManager.AddNewClassInsideProject(row["name"].ToString(), DataAccessLayerPathInfo.FullName))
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
                            if (!await clsVisualStudioManager.AddNewClassInsideProject(row["name"].ToString(), DataAccessLayerPathInfo.FullName))
                                return false;
                        }
                        return true;
                    }

                    else
                        return false;
            }

            return false;
        }

        private async Task<bool> _AddClassesInBusinessLayer()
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
                            if (!await clsVisualStudioManager.AddNewClassInsideProject(row["name"].ToString(), BusinessLayerPathInfo.FullName))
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
                            if (!await clsVisualStudioManager.AddNewClassInsideProject(row["name"].ToString(), BusinessLayerPathInfo.FullName))
                                return false;
                        }
                        return true;
                    }

                    else
                        return false;
            }

            return false;
        }

        public async Task<bool> GenerateBusinessLayer()
        {
            if (!await clsVisualStudioManager.GenerateClassLibraryProject(BusinessLayerPathInfo.Name, Version , BusinessLayerPathInfo.DirectoryName ?? ""))
                return false;

            if (!clsVisualStudioManager.DeleteClassFromProject("Class1", BusinessLayerPathInfo.FullName))
                return false;

            if (!await _AddClassesInBusinessLayer())
                return false;

            return true;
        }

        public async void RunSolution()
        {
            await clsVisualStudioManager.RunSolution(SolutionPath);
        }
    }
}
