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

		builder.Services.AddTransientPopup<ListPickComboPopup, PopupViewModel>();
		builder.Services.AddTransientPopup<ButtonsPopup, ButtonsPopupViewModel>();
        builder.Services.AddTransientPopup<WarningPopup, WarningPopupViewModel>();

        return builder.Build();
	}
}
