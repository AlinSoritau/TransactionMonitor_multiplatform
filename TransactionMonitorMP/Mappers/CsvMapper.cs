using Serilog;

namespace TransactionMonitorMP.Mappers
{
    internal static class CsvMapper
    {
        /// <summary>
        /// Reads all string values from a CSV formatted string.
        /// </summary>
        /// <param name="csvString"></param>
        /// <returns>A list KeyValuePairs containing the header with its values.</returns>
        internal static List<Dictionary<string, string>> ReadValuesFromCsvString(string csvString, string lineSeparator)
        {
            if (string.IsNullOrEmpty(csvString))
            {
                Log.Logger.Warning("The current CSV string is empty. Skipping value read.");
                return null;
            }

            var valuesList = new List<Dictionary<string, string>>();
            var rows = csvString.Split(lineSeparator);
            var headers = RemoveQuotesAndReplaceCommas(ReplaceCommaSeparators(rows[0])).Split('~');

            for (int i = 1; i < rows.Length; i++)
            {
                var headersAndValues = new Dictionary<string, string>();
                var rowValues = RemoveQuotesAndReplaceCommas(ReplaceCommaSeparators(rows[i])).Split('~');
                {
                    for (int j = 0; j < rowValues.Length; j++)
                    {
                        headersAndValues.Add(headers[j], rowValues[j]);
                    }
                }

                valuesList.Add(headersAndValues);
            }

            return valuesList;
        }

        /// <summary>
        /// Replaces quotes in cells (this is done by Excel when saving as CSV, when cells contian ',').
        /// </summary>
        /// <param name="rowString">The string value for the row, directly from CSV format.</param>
        /// <returns>The row string with commas replaced with '~'</returns>
        private static string ReplaceCommaSeparators(string rowString)
        {
            var replacedStringSeparators = rowString.Replace(",\"", "<#");
            return replacedStringSeparators.Replace("\"", ">");
        }

        /// <summary>
        /// Replaces commas separators with '~', to be able to process the cell values that contain commas.
        /// </summary>
        /// <param name="rowWithReplacedQuotes">The row string with replaced quotes.</param>
        /// <returns>The final value of the row string to be processed, with ',' replaced with '~' between cell values.
        /// Commas in the cell values should remain the same.</returns>
        private static string RemoveQuotesAndReplaceCommas(string rowWithReplacedQuotes)
        {
            var resultedStrings = rowWithReplacedQuotes.Split('<', '>');

            for (int i = 0; i < resultedStrings.Length; i++)
            {
                if (resultedStrings[i].StartsWith("#"))
                {
                    resultedStrings[i] = resultedStrings[i].Replace("#", "~");
                    continue;
                }
                resultedStrings[i] = resultedStrings[i].Replace(',', '~');
            }

            return string.Join("", resultedStrings);
        }
    }
}
