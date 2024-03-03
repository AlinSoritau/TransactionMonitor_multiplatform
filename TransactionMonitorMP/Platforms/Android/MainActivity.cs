using Android;
using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.App;
using AndroidX.Core.Content;

namespace TransactionMonitorMP;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        if ((int)Build.VERSION.SdkInt >= 23)
        {
            var read = ContextCompat.CheckSelfPermission(this, Manifest.Permission.ReadExternalStorage);
            var write = ContextCompat.CheckSelfPermission(this,Manifest.Permission.WriteExternalStorage);

            // Check if permissions are granted
            if (read != Permission.Granted && write != Permission.Granted)
            {
                // Request permissions
                ActivityCompat.RequestPermissions(this, [Manifest.Permission.ReadExternalStorage, Manifest.Permission.WriteExternalStorage], 1);
            }
        }
    }
}
