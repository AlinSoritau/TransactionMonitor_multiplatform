namespace TransactionMonitorMP
{
    internal class ProgramSettings
    {
        internal static readonly string AppDataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AppData");

        internal static readonly string AccountStorage = Path.Combine(AppDataFolder, "Accounts");

        internal static readonly string LogsPath = Path.Combine(AppDataFolder, "Logs");
    }
}
