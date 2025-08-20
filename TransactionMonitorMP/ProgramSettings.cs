using Newtonsoft.Json;
using Serilog;
using Serilog.Core;
using System.Text;
using TransactionMonitorMP.Enums;

namespace TransactionMonitorMP
{
    internal class ProgramSettings
    {
        [JsonIgnore]
        private static readonly string DefaultAppDataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AppData");

        [JsonIgnore]
        private static readonly string DefaultAccountStorageLocation = Path.Combine(DefaultAppDataFolder, "Accounts");

        [JsonIgnore]
        private static readonly string DefaultLogsPath = Path.Combine(DefaultAppDataFolder, "Logs", "TransactionMonitor.txt");
        
        [JsonProperty("appDataFolder")]
        internal static string AppDataFolder { get; private set; }

        [JsonProperty("accountStorageLocation")]
        internal static string AccountStorageLocation { get; private set; }

        [JsonProperty("logsPath")]
        internal static string LogsPath { get; private set; }

        [JsonProperty("loggingLevel")]
        internal static LoggingLevel LoggingLevel { get; set; }

        private ProgramSettings()
        {
            #if ANDROID
                var filesDir = Android.App.Application.Context.GetExternalFilesDir("AppData");
                AppDataFolder = filesDir.AbsolutePath;
                AccountStorageLocation = Path.Combine(filesDir.AbsolutePath, "Accounts");
                LogsPath = Path.Combine(filesDir.AbsolutePath,"Logs", "TransactionMonitor.txt");
            
            #else
                AppDataFolder = DefaultAppDataFolder;
                AccountStorageLocation = DefaultAccountStorageLocation;
                LogsPath = DefaultLogsPath;
            #endif
        }

        internal ProgramSettings(Logger initialLogger, string rootFolder)
        {
            initialLogger.Information("Configuring first time settings.");
            if (string.IsNullOrEmpty(rootFolder))
            {
                initialLogger.Information("No app storage specified. Using default values for folder settings.");
                new ProgramSettings();
            }
            else
            {
                initialLogger.Information($"Selected app storage folder is {rootFolder}");
                new ProgramSettings(rootFolder);
            }
        }

        private ProgramSettings(string rootFolder, LoggingLevel? loggingLevel = null)
        {
            AppDataFolder = rootFolder;
            AccountStorageLocation = Path.Combine(rootFolder, "Accounts");
            LogsPath = Path.Combine(rootFolder, "Logs", "TransactionMonitor.txt");
            LoggingLevel = loggingLevel ?? LoggingLevel.Warning;
        }

        internal static ProgramSettings GetCurrentSettings()
        {
            return new ProgramSettings(AppDataFolder, LoggingLevel);
        }

        internal static void ChangeSettings(string appDataFolder = null, LoggingLevel? loggingLevel = null)
        {
            if (!string.IsNullOrEmpty(appDataFolder))
            {
                AppDataFolder = appDataFolder;
                AccountStorageLocation = Path.Combine(appDataFolder, "Accounts");
                LogsPath = Path.Combine(appDataFolder, "Logs", "TransactionMonitor.txt");
            }
            LoggingLevel = loggingLevel ?? LoggingLevel.Warning;
        }

        internal static void WriteSettingsJson(string settingsFilePath, ProgramSettings programSettings, string loggerPath)
        {
            var initialLogger = new LoggerConfiguration().WriteTo.File(loggerPath).MinimumLevel.Information().CreateLogger();
            initialLogger.Debug("Writing settings to settings.json");

            try
            {
                // Create file
                initialLogger.Debug($"Creating settings.json file in {settingsFilePath}");
                var settingsFile = File.Create(settingsFilePath);
                initialLogger.Information("Successfully created settings file.");

                // Serialize settings as JSON
                initialLogger.Debug("Serializing current settings");
                var settingsToWrite = JsonConvert.SerializeObject(programSettings);
                initialLogger.Information("Successfully serialized settings file");

                // Write settings to file
                initialLogger.Debug("Writing serialized settings to settings.json");
                byte[] bytes = Encoding.UTF8.GetBytes(settingsToWrite);
                settingsFile.Write(bytes);
                settingsFile.Close();
                settingsFile.Dispose();

                initialLogger.Information("Successfully written serialized settings to settings.json");
            }
            catch (Exception e)
            {
                initialLogger.Error($"Failed to create setting.json\n{e}\n{e.StackTrace}");
            }

            initialLogger.Dispose();
        }

        internal static ProgramSettings ReadProgramSettings(string settingsJson, string loggerPath)
        {
            var initialLogger = new LoggerConfiguration().WriteTo.File(loggerPath).MinimumLevel.Information().CreateLogger();
            try
            {
                initialLogger.Information("Parsing settings.json");
                initialLogger.Dispose();
                return JsonConvert.DeserializeObject<ProgramSettings>(settingsJson);
            }
            catch (Exception ex)
            {
                initialLogger.Error($"Could not parse settings.json\n{ex.Message}\n{ex.StackTrace}");
                initialLogger.Dispose();
                throw;
            }
        }
    }
}
