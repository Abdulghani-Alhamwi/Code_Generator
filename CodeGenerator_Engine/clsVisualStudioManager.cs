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

        public static bool CreateSolution(string SolutionName, string OutputDirectory, enSolutionExtension? SolutionExtension)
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
                return RunDotNetCommand($"new sln -n \"{SolutionName}\" --format {SolutionExtension}", SolutionPath);
            }
            else
                return false;
        }

        private static bool CreateClassLibrary(string ClassLibraryName, enDotNetVersion DotNetVersion
         , string OutputDirectory)
        {
            if (!string.IsNullOrEmpty(ClassLibraryName.Trim()) && !string.IsNullOrEmpty(OutputDirectory.Trim()))
            {
                string? TargetedDotNetVersion = ConvertToTragetMoniker(DotNetVersion);

                if (TargetedDotNetVersion == null)
                    return false;

                return RunDotNetCommand($"new classlib -n \"{ClassLibraryName}\" -f {TargetedDotNetVersion} -o \"{ClassLibraryName}\"", OutputDirectory);
            }
            else
                return false;
        }

        private static bool LinkClassLibraryWithSolution(string ClassLibraryName, enDotNetVersion DotNetVersion, string OutputDirectory, enSolutionExtension? SolutionExtension)
        {
            sbyte SolutionNameLength = (sbyte)ClassLibraryName.IndexOf('_');

            if (SolutionNameLength == -1)
                SolutionNameLength = (sbyte)ClassLibraryName.IndexOf("Data");

            if (SolutionNameLength == -1)
                SolutionNameLength = (sbyte)ClassLibraryName.IndexOf("Business");

            if (SolutionNameLength == -1)
                SolutionNameLength = (sbyte)ClassLibraryName.Length;

            string SolutionName = ClassLibraryName.Substring(0, SolutionNameLength);

            string SolutionPath = Path.Combine(OutputDirectory, SolutionName);

            if (!Directory.Exists(SolutionPath))
            {
                if (DotNetVersion == enDotNetVersion.Net10_0)
                    SolutionExtension = enSolutionExtension.slnx;

                if (!CreateSolution(SolutionName, OutputDirectory, SolutionExtension))
                {
                    return false;
                }
            }

            string ClassLibraryProjectPath = Path.Combine(OutputDirectory, ClassLibraryName, $"{ClassLibraryName}.csproj");

            return RunDotNetCommand($"sln \"{SolutionPath}\" add \"{ClassLibraryProjectPath}\"", SolutionPath);
        }

        public static bool GenerateClassLibraryProject(string ClassLibraryName, enDotNetVersion DotNetVersion
            , string OutputDirectory, enSolutionExtension? SolutionExtension = null)
        {
            if (CreateClassLibrary(ClassLibraryName, DotNetVersion, OutputDirectory))
            {
                return LinkClassLibraryWithSolution(ClassLibraryName, DotNetVersion, OutputDirectory, SolutionExtension);
            }

            else
                return false;
        }

        public static bool AddNewClassInsideProject(string NewClassName, string ProjectDirectory)
        {
            if (string.IsNullOrEmpty(NewClassName.Trim()) ||
                string.IsNullOrEmpty(ProjectDirectory.Trim()))
            {
                return false;
            }

            if (!Directory.Exists(ProjectDirectory))
                return false;

            return RunDotNetCommand($"new class -n \"{NewClassName.Trim()}\"", ProjectDirectory);
        }

        public static bool RunDotNetCommand(string Arguments, string WorkingDirectory)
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

            NewProcess.WaitForExit();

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
    }
}
