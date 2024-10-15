using System.Resources;
using TransactionMonitorMP.Resources.Locale;

namespace TransactionMonitorMP.Context
{
    internal static class ResxLogic
    {
        internal static List<string> GetStringsFromResxFile(params string[] stringNames)
        {
            var valuesList = new List<string>();
            foreach (string stringName in stringNames)
            {
                valuesList.Add(GetStringFromResxFile(stringName));
            }

            return valuesList;
        }

        internal static string GetStringFromResxFile(string stringName)
        {
            ResourceManager _resourceManager = new("TransactionMonitorMP.Resources.Locale.Localization", typeof(Localization).Assembly);

            return (string)_resourceManager.GetObject(stringName);
        }
    }
}
