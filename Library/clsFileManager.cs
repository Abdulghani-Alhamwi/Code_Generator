using System;
using System.IO;

namespace Library
{
    public class clsFileManager
    {
        public static bool CreateDirectoryIfNotExists(string CreationPath)
        {
            if (!File.Exists(CreationPath))
            {
                try
                {
                    Directory.CreateDirectory(CreationPath);
                }

                catch (Exception e)
                {
                    return false;
                }
            }

            return true;

        }


    }
}
