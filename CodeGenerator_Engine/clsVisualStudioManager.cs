using System;
using System.Diagnostics;

namespace CodeGenerator_Business
{
    public class clsVisualStudioManager
    {
        public enum enSolutionExtension
        {
            sln,
            slnx
        }

        public enum enDotNetVersion
        {
            Net6_0,
            Net7_0,
            Net8_0,
            Net9_0,
            Net10_0,

            NetFramework4_6_2,
            NetFramework4_7_2,
            NetFramework4_8,
            NetFramework4_8_1
        }

        public static string? ConvertToTragetMoniker(enDotNetVersion Version) => Version switch
        {
            enDotNetVersion.Net6_0 => "net6.0",
            enDotNetVersion.Net7_0 => "net7.0",
            enDotNetVersion.Net8_0 => "net8.0",
            enDotNetVersion.Net9_0 => "net9.0",
            enDotNetVersion.Net10_0 => "net10.0",
            enDotNetVersion.NetFramework4_6_2 => "net462",
            enDotNetVersion.NetFramework4_7_2 => "net472",
            enDotNetVersion.NetFramework4_8 => "net48",
            enDotNetVersion.NetFramework4_8_1 => "net481",
            _ => null
        };

        public static async Task<bool> CreateSolution(string SolutionName, string OutputDirectory, enSolutionExtension? SolutionExtension)
        {
            string strSolutionExetntion;

            if (SolutionExtension != null)
                strSolutionExetntion = (SolutionExtension == enSolutionExtension.sln) ? "sln" : "slnx";
            else
                strSolutionExetntion = "sln";

            string SolutionPath = Path.Combine(OutputDirectory, SolutionName);

            Directory.CreateDirectory(SolutionPath);

            if (!string.IsNullOrEmpty(SolutionName.Trim()) && !string.IsNullOrEmpty(OutputDirectory.Trim()))
            {
                return await RunDotNetCommand($"new sln -n \"{SolutionName}\" --format {SolutionExtension}", SolutionPath);
            }
            else
                return false;
        }

        private static async Task<bool> CreateClassLibrary(string ClassLibraryName, enDotNetVersion DotNetVersion
         , string OutputDirectory)
        {
            if (!string.IsNullOrEmpty(ClassLibraryName.Trim()) && !string.IsNullOrEmpty(OutputDirectory.Trim()))
            {
                string? TargetedDotNetVersion = ConvertToTragetMoniker(DotNetVersion);

                if (TargetedDotNetVersion == null)
                    return false;

                return await RunDotNetCommand($"new classlib -n \"{ClassLibraryName}\" -f {TargetedDotNetVersion} -o \"{ClassLibraryName}\"", OutputDirectory);
            }
            else
                return false;
        }

        public static string GetAppropriateSolutionName(string ProjectName)
        {
            sbyte SolutionNameLength = (sbyte)ProjectName.IndexOf('_');

            if (SolutionNameLength == -1)
                SolutionNameLength = (sbyte)ProjectName.IndexOf("Data");

            if (SolutionNameLength == -1)
                SolutionNameLength = (sbyte)ProjectName.IndexOf("Business");

            if (SolutionNameLength == -1)
                SolutionNameLength = (sbyte)ProjectName.Length;

            string SolutionName = ProjectName.Substring(0, SolutionNameLength);

            return SolutionName;
        }

        private static async Task<bool> LinkClassLibraryWithSolution(string ClassLibraryName, enDotNetVersion DotNetVersion, string OutputDirectory, enSolutionExtension? SolutionExtension)
        {
            string SolutionName = GetAppropriateSolutionName(ClassLibraryName);
            string SolutionPath = Path.Combine(OutputDirectory, SolutionName);

            if (!Directory.Exists(SolutionPath))
            {
                if (DotNetVersion == enDotNetVersion.Net10_0)
                    SolutionExtension = enSolutionExtension.slnx;

                if (!await CreateSolution(SolutionName, OutputDirectory, SolutionExtension))
                {
                    return false;
                }
            }

            string ClassLibraryProjectPath = Path.Combine(OutputDirectory, ClassLibraryName, $"{ClassLibraryName}.csproj");

            return await RunDotNetCommand($"sln \"{SolutionPath}\" add \"{ClassLibraryProjectPath}\"", SolutionPath);
        }

        public static async Task<bool> GenerateClassLibraryProject(string ClassLibraryName, enDotNetVersion DotNetVersion
            , string OutputDirectory, enSolutionExtension? SolutionExtension = null)
        {
            if (await CreateClassLibrary(ClassLibraryName, DotNetVersion, OutputDirectory))
            {
                return await LinkClassLibraryWithSolution(ClassLibraryName, DotNetVersion, OutputDirectory, SolutionExtension);
            }

            else
                return false;
        }

        public static async Task<bool> AddNewClassInsideProject(string NewClassName, string ProjectDirectory)
        {
            if (string.IsNullOrEmpty(NewClassName.Trim()) ||
                string.IsNullOrEmpty(ProjectDirectory.Trim()))
            {
                return false;
            }

            if (!Directory.Exists(ProjectDirectory))
                return false;

            return await RunDotNetCommand($"new class -n \"{NewClassName.Trim()}\"", ProjectDirectory);
        }

        public static async Task<bool> RunDotNetCommand(string Arguments, string WorkingDirectory)
        {
            ProcessStartInfo StartInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = Arguments,
                WorkingDirectory = WorkingDirectory,
                
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden
            };

            StartInfo.WorkingDirectory = WorkingDirectory;

            Process? NewProcess = Process.Start(StartInfo);

            if (NewProcess == null)
                return false;

            await NewProcess.WaitForExitAsync();

            return (NewProcess.ExitCode == 0);
        }

        public static bool DeleteClassFromProject(string ClassName, string DirectoryPath)
        {
            bool IsDeleted;
            if (string.IsNullOrEmpty(ClassName.Trim()) || string.IsNullOrEmpty(DirectoryPath.Trim()))
                return false;

            string ClassPath = Path.Combine(DirectoryPath, ClassName + ".cs");

            if (!File.Exists(ClassPath))
                return false;

            try
            {
                File.Delete(ClassPath);
                IsDeleted = true;
            }

            catch
            {
                IsDeleted = false;
            }

            return IsDeleted;
        }

        public static bool GenerateCodeInProjectClass(string ClassPath, string CodeText)
        {
            bool IsGenerated;
            if (string.IsNullOrEmpty(ClassPath.Trim()))
                return false;

            try
            {
                File.WriteAllText(ClassPath, CodeText);
                IsGenerated = true;
            }

            catch
            {
                IsGenerated = false;
            }

            return IsGenerated;
        }

        public static async Task<bool> InstallPackage(string ProjectDirectory, string PackageName)
        {
            if (string.IsNullOrWhiteSpace(ProjectDirectory.Trim()) || string.IsNullOrWhiteSpace(PackageName.Trim()))
                return false;

            if (!Directory.Exists(ProjectDirectory))
                return false;

            string ProjectFile = Directory.GetFiles(ProjectDirectory, "*.csproj").FirstOrDefault() ?? "";

            if (string.IsNullOrEmpty(ProjectFile))
                return false;

            return await RunDotNetCommand($"add \"{ProjectFile}\" package {PackageName}", ProjectDirectory);
        }

        /// <summary>
        /// This method runs a project but the project directory must contain a .csproj file
        /// </summary>
        /// <param name="ProjectDirectory"></param>
        /// <param name="NoBuild"></param>
        /// <returns></returns>
        public static async Task<bool> RunProject(string ProjectDirectory, bool NoBuild = false)
        {
            if (string.IsNullOrWhiteSpace(ProjectDirectory.Trim()) || !Directory.Exists(ProjectDirectory))
                return false;

            string Arguments = NoBuild ? "run --no-build" : "run";
            return await RunDotNetCommand(Arguments, ProjectDirectory);
        }

        public static async Task<bool> RunSolution(string SolutionPath)
        {
            if (string.IsNullOrWhiteSpace(SolutionPath.Trim()) || !File.Exists(SolutionPath))
                return false;

            ProcessStartInfo StartInfo = new ProcessStartInfo
            {
                FileName = SolutionPath,
                UseShellExecute = true
            };

            Process? process = Process.Start(StartInfo);

            if (process == null)
                return false;

            await process.WaitForExitAsync();

            return (process.ExitCode == 0);
        }

    }
}
