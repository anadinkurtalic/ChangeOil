namespace ChangeOil.Common.Services.Configuration
{
    /// <summary>
    /// Loads variables from the <c>.env</c> file in the repository root into the process environment.
    /// This way WebAPI and Worker use the same configuration source as Docker when run locally (dotnet run / Visual Studio).
    /// Inside a container there is no .env file, so the values come from docker-compose.yml.
    /// Variables that are already set in the environment are not overwritten.
    /// </summary>
    public static class EnvFileLoader
    {
        public static void Load(string fileName = ".env")
        {
            var path = FindFile(fileName);
            if (path == null)
            {
                return;
            }

            foreach (var rawLine in File.ReadAllLines(path))
            {
                var line = rawLine.Trim();
                if (line.Length == 0 || line.StartsWith('#'))
                {
                    continue;
                }

                var separatorIndex = line.IndexOf('=');
                if (separatorIndex <= 0)
                {
                    continue;
                }

                var key = line[..separatorIndex].Trim();
                var value = line[(separatorIndex + 1)..].Trim().Trim('"', '\'');

                if (Environment.GetEnvironmentVariable(key) is null)
                {
                    Environment.SetEnvironmentVariable(key, value);
                }
            }
        }

        // Look for the file from the working directory and the application directory up to the drive root.
        private static string? FindFile(string fileName)
        {
            foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
            {
                var directory = new DirectoryInfo(start);
                while (directory != null)
                {
                    var candidate = Path.Combine(directory.FullName, fileName);
                    if (File.Exists(candidate))
                    {
                        return candidate;
                    }

                    directory = directory.Parent;
                }
            }

            return null;
        }
    }
}
