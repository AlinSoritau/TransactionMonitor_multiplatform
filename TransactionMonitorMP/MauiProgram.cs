using Serilog;
using TransactionMonitorMP.Context;

namespace TransactionMonitorMP;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});
		new ProgramSettings();

        Log.Logger = new LoggerConfiguration().WriteTo.File(Path.Combine(ProgramSettings.LogsPath, "TransactionMonitorMP.log")).MinimumLevel.Information().CreateLogger();
		Log.Logger.Information("Starting TransactionMonitorMP application.");

        // Create default folder for account storage
        Directory.CreateDirectory(ProgramSettings.AccountStorageLocation);

        AccountsContext.Initialize();

		return builder.Build();
	}
}
