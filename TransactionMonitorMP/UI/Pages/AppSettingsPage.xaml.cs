using TransactionMonitorMP.Enums;

namespace TransactionMonitorMP.UI.Pages;

public partial class AppSettingsPage : ContentPage
{
    private int? initialIndex;

    private ProgramSettings CurrentSettings;

	public AppSettingsPage()
	{
		InitializeComponent();
        picker_logLevel.ItemsSource = Enum.GetValues(typeof (LoggingLevel)).Cast<LoggingLevel>().ToList();
        CurrentSettings = ProgramSettings.GetCurrentSettings();
        initialIndex = (int)CurrentSettings.LoggingLevel;
        picker_logLevel.SelectedIndex = (int)initialIndex;
    }

    private void on_logLevelChanged(object sender, EventArgs e)
    {
        int currentIndex = picker_logLevel.SelectedIndex;

        if (currentIndex != initialIndex)
        {
            label_logLevelChangedWarn.IsVisible = true;
            CurrentSettings.LoggingLevel = (LoggingLevel)currentIndex;
        }
    }

    // TODO add logic to write edited settings
}