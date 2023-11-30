using Newtonsoft.Json;

namespace TransactionMonitorMP
{
    internal class ProgramSettings
    {
        [JsonIgnore]
        private static readonly string DefaultAppDataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AppData");

        [JsonIgnore]
        private static readonly string DefaultAccountStorageLocation = Path.Combine(DefaultAppDataFolder, "Accounts");

        [JsonIgnore]
        private static readonly string DefaultLogsPath = Path.Combine(DefaultAppDataFolder, "Logs");

        internal static string AppDataFolder { get; private set; }

        internal static string AccountStorageLocation { get; private set; }

        internal static string LogsPath { get; private set; }

        public ProgramSettings()
        {
            AppDataFolder = DefaultAppDataFolder;
            AccountStorageLocation = DefaultAccountStorageLocation;
            LogsPath = DefaultLogsPath;
        }
    }
}
