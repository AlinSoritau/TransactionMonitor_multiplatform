namespace TransactionMonitorMP;

public partial class SecondAcitvity : ContentPage
{
	public SecondAcitvity()
	{
		InitializeComponent();
	}

    private void BackMain_Clicked(object sender, EventArgs e)
    {
		Navigation.PushAsync(new MainPage());
    }

    private async void ReadXlsx_Clicked(object sender, EventArgs e)
    {
        var _appFilesRoot = FileSystem.Current.AppDataDirectory;
        var _path = "Data/Samples";
        Directory.GetDirectories(_appFilesRoot);
        try
        {
            using var _fileStream = await FileSystem.Current.OpenAppPackageFileAsync($"{_path}/Money-Lover-Report-2023-03-09.xlsx");
            using var _reader = new StreamReader(_fileStream);
            {
                var data = _reader.ReadToEnd();
            }
            _fileStream.Close();
            _reader.Close();
        }
        catch (Exception ex)
        {
            ErrorLabel.Text = ex.Message.ToString();
            ErrorLabel.IsVisible = true;
        }
    }
}