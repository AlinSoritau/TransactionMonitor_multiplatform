using ExcelObjectMapper.Readers;
using TransactionMonitorMP.Models;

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
        var _path = "Data/Samples";
        try
        {
            using var _fileStream = await FileSystem.Current.OpenAppPackageFileAsync($"{_path}/SimpleExample.xlsx");
            using var _memoryStream = new MemoryStream();
            {
                _fileStream.CopyTo(_memoryStream);
                var bytes = _memoryStream.ToArray();

                _fileStream.Dispose();
                _memoryStream.Dispose();

                var _excelReader = new ExcelReader<Transaction>(bytes);
                var Sheet1 = GetMapper();
                try
                {
                    var transactions = _excelReader.ReadSheet(Sheet1);
                }
                catch (Exception ex)
                {
                    ErrorLabel.Text = ex.Message.ToString();
                    ErrorLabel.IsVisible = true;
                }
            }

        }
        catch (Exception ex)
        {
            ErrorLabel.Text = ex.Message.ToString();
            ErrorLabel.IsVisible = true;
        }
    }

    private Dictionary<string, string> GetMapper()
    {
        return new Dictionary<string, string>
        {
            { "Category", "Category" },
            { "Amount", "Amount" }
        };
    }
}