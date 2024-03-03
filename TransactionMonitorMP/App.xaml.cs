using Serilog;
using TransactionMonitorMP.Context;
using TransactionMonitorMP.UI.Pages;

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

    //TODO fix this piece of shit - no permission to create files/folders
    public async void SetMainPage()
    {
        try
        {
            // Initializing logger
            InitializeLogger();
            Log.Information("Starting TransactionMonitorMP application.");

            // Create default folder for account storage
            Log.Debug("Creating Account storage location.");
            // TODO fix permission issue when creating directory on external storage - implement check that platform is Android
            var permissionGranted = await Permissions.CheckStatusAsync<Permissions.StorageWrite>();
            Directory.CreateDirectory(ProgramSettings.AccountStorageLocation);
            Log.Debug("Account storage location created.");

            AccountsContext.Initialize();
            MainPage = new AppShell();
        }
        catch (Exception ex)
        {
            Log.Error($"Error when setting main page: {ex.Message}", ex.StackTrace);
            throw;
        }
    }

    internal string GetInitialLogLocation()
    {
        return initialLogLocation;
    }

    internal string GetSettingsPath()
    {
        return settingsPath;
    }

    private static void InitializeLogger()
    {
        switch (ProgramSettings.LoggingLevel)
        {
            case Enums.LoggingLevel.Debug:
                Log.Logger = new LoggerConfiguration().WriteTo.File(ProgramSettings.LogsPath).MinimumLevel.Debug().CreateLogger();
                break;
            case Enums.LoggingLevel.Warning:
                Log.Logger = new LoggerConfiguration().WriteTo.File(ProgramSettings.LogsPath).MinimumLevel.Information().CreateLogger();
                break;
            case Enums.LoggingLevel.Error:
                Log.Logger = new LoggerConfiguration().WriteTo.File(ProgramSettings.LogsPath).MinimumLevel.Error().CreateLogger();
                break;
            default:
                Log.Logger = new LoggerConfiguration().WriteTo.File(ProgramSettings.LogsPath).MinimumLevel.Warning().CreateLogger();
                break;

        }
    }
}
