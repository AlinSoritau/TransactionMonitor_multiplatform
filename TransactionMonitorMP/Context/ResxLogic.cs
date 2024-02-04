using System.Resources;

namespace TransactionMonitorMP.Context
{
    internal static class ResxLogic
    {
        internal static List<string> GetStringsFromResxFile(ResourceManager resxFile, params string[] stringNames)
        {
            var valuesList = new List<string>();
            foreach (string stringName in stringNames)
            {
                valuesList.Add(GetStringFromResxFile(resxFile, stringName));
            }

            return valuesList;
        }

        internal static string GetStringFromResxFile(ResourceManager resxFile, string stringName)
        {
            return (string)resxFile.GetObject(stringName);
        }
    }
}
