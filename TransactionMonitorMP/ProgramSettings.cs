namespace TransactionMonitorMP
{
    internal class ProgramSettings
    {
        protected static readonly string AppDataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AppData");

        protected static readonly string AccountStorage = Path.Combine(AppDataFolder, "Accounts");
    }
}
