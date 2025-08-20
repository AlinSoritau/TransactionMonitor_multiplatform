using CommunityToolkit.Maui;
using TransactionMonitorMP.UI.ExtensionModels;
using TransactionMonitorMP.UI.ViewModels;

namespace TransactionMonitorMP;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
            .UseMauiCommunityToolkit()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddTransientPopup<ButtonsPopup, ButtonsPopupViewModel>();
        builder.Services.AddTransientPopup<WarningPopup, WarningPopupViewModel>();
        builder.Services.AddTransientPopup<ErrorPopup, ErrorPopupViewModel>();

        return builder.Build();
	}
}
