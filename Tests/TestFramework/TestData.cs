using GTASaveData;
using System;
using System.IO;

namespace TestFramework
{
    public static class TestData
    {
        public static string GetTestDataPath(Game game, FileLayout fileFormat, string fileName)
        {
            return GetTestDataPath(game, fileFormat.Id, fileName);
        }

        public static string GetTestDataPath(Game game, string subDirectory, string fileName)
        {
            string basePath = FindRepositoryRoot(AppDomain.CurrentDomain.BaseDirectory);
            string filePath = Path.GetFullPath(Path.Combine(basePath, "Tests", "TestData", game.ToString(), subDirectory, fileName));
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(filePath);
            }

            return filePath;
        }

        private static string FindRepositoryRoot(string startPath)
        {
            for (DirectoryInfo dir = new DirectoryInfo(startPath); dir != null; dir = dir.Parent)
            {
                if (Directory.Exists(Path.Combine(dir.FullName, "Tests", "TestData")))
                {
                    return dir.FullName;
                }
            }

            throw new DirectoryNotFoundException("Could not locate the 'Tests/TestData' directory relative to the test assembly.");
        }
    }
}
