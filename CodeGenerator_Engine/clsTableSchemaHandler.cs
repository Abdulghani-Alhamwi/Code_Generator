using System.Diagnostics;

namespace CodeGenerator_Engine
{
    public class clsTableSchemaHandler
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

        public static bool CreateSolution(string SolutionName
            , enSolutionExtension SolutionExtension, string OutputDirectory)
        {
            if (!string.IsNullOrEmpty(SolutionName.Trim()) && !string.IsNullOrEmpty(OutputDirectory.Trim()))
            {
                    return RunDotNetCommand($"new sln -n \"{SolutionName}\" --format {SolutionExtension}", OutputDirectory);
            }
            else
                return false;
        }

        public static bool CreateClassLibraryProject(string ClassLibraryName, enDotNetVersion DotNetVersion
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

        public static bool CreateClassLibraryProject(string ClassLibraryName, string ExistedSolutionPath, enDotNetVersion DotNetVersion
            , string OutputDirectory)
        {
            if (CreateClassLibraryProject(ClassLibraryName, DotNetVersion, OutputDirectory))
            {
                string ClassLibraryProjectPath = Path.Combine(OutputDirectory, ClassLibraryName, $"{ClassLibraryName}.csproj");

                return RunDotNetCommand($"sln \"{ExistedSolutionPath}\" add \"{ClassLibraryProjectPath}\"", OutputDirectory);
            }

            else
                return false;
        }

        public static bool RunDotNetCommand(string Arguments,string WorkingDirectory)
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

            if (NewProcess.ExitCode != 0)
                return false;

            return true;
        }
    }
}
