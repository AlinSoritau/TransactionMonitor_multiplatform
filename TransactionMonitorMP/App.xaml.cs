using Serilog;
using TransactionMonitorMP.Context;
using TransactionMonitorMP.Pages;

namespace TransactionMonitorMP;

public partial class App : Application
{
    private readonly string settingsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");
    private readonly string initialLogLocation = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TransactionMontiorStartupLog.log");

    public App()
	{
        InitializeComponent();
        var initialLogger = new LoggerConfiguration().WriteTo.File(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TransactionMontiorStartupLog.log")).MinimumLevel.Debug().CreateLogger();
        {
            var settingsExist = File.Exists(settingsPath);

            // First time setup if settings.json does not exist
            if (!settingsExist)
            {
                initialLogger.Information("settings.json was not found. Starting FirstTimeSetup");
                MainPage = new FirstTimeSetupPage(initialLogLocation);
            }
            else
            {
                initialLogger.Information("settings.json was found. Starting application in normal mode.");
                initialLogger.Debug("Reading program settings");
                var settingsJson = File.ReadAllText(settingsPath);
                ProgramSettings.ReadProgramSettings(settingsJson, initialLogLocation);

                initialLogger.Information("Starting main page. Logging will now be done in the location specified in settings.json");
                SetMainPage();
            }
        }

        initialLogger.Dispose();
    }

    public void SetMainPage()
    {
        // Initializing logger
        // TODO fix permission issue when creating directory
        Log.Logger = new LoggerConfiguration().WriteTo.File(ProgramSettings.LogsPath).MinimumLevel.Information().CreateLogger();
        Log.Logger.Information("Starting TransactionMonitorMP application.");

        // Create default folder for account storage
        Log.Logger.Debug("Creating Account storage location.");
        // TODO fix permission issue when creating directory
        Directory.CreateDirectory(ProgramSettings.AccountStorageLocation);
        Log.Logger.Debug("Account storage location created.");

        AccountsContext.Initialize();
        MainPage = new AppShell();
    }

    internal string GetInitialLogLocation()
    {
        return initialLogLocation;
    }

    internal string GetSettingsPath()
    {
        return settingsPath;
    }
}
