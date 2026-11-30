using FSWeatherMonitor.Core.Constants;
using FSWeatherMonitor.Data.Models;
using System.Globalization;

namespace FSWeatherMonitor.Data;

public class CSVDataImporter(FSWeatherMonitorDbContext _db)
{
    public (List<string>, List<string>) ImportFromFileCSV(string filePath)
    {
        List<string> errors = [];
        List<string> results = [];

        string[] rawLines;
        try
        {
            rawLines = File.ReadAllLines(filePath);
        }
        catch (FileNotFoundException ex)
        {
            errors.Add($"Error - File not found: {ex.FileName}");
            rawLines = [];
        }
        var badData = new List<string>();
        var validDataPoints = new List<WeatherDataPoint>();
        var seenInFile = new HashSet<(string, DateTime)>();
        var duplicates = new List<string>();

        var existingDataPoints = _db.WeatherDataPoints
            .Select(d => new { d.StationName, d.Timestamp })
            .ToHashSet();

        for (int i = 1; i < rawLines.Length; i++)
        {
            var rowNumber = i + 1;
            if (rawLines[i].Contains(','))
            {
                errors.Add($"Error - Line {rowNumber}: Invalid decimal point");
                badData.Add(rawLines[i]);
                continue;
            }

            var parts = rawLines[i].Split('\t');

            if (parts.Length < 4)
            {
                errors.Add($"Error - Line {rowNumber}: Missing data");
                badData.Add(rawLines[i]);
                continue;
            }

            string StationName = parts[0].Trim();
            string timestampString = parts[1].Trim();
            string temperatureString = parts[2].Trim();
            string humidityString = parts[3].Trim();

            if (string.IsNullOrWhiteSpace(StationName))
            {
                errors.Add($"Error - Line {rowNumber}: Missing station name");
                badData.Add(rawLines[i]);
                continue;
            }

            if (string.IsNullOrWhiteSpace(timestampString)
                || DateTime.TryParse(timestampString, out DateTime Timestamp) is false)
            {
                errors.Add($"Error - Line {rowNumber}: Missing or erroneous timestamp");
                badData.Add(rawLines[i]);
                continue;
            }

            if (existingDataPoints.Contains(new { StationName, Timestamp })
                || seenInFile.Add((StationName, Timestamp)) is false)
            {
                errors.Add($"Duplicate - Line {rowNumber}: Already in dataset");
                duplicates.Add(rawLines[i]);
                continue;
            }

            if (string.IsNullOrWhiteSpace(temperatureString)
                || decimal.TryParse(temperatureString, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal Temperature) is false)
            {
                errors.Add($"Error - Line {rowNumber}: Missing or erroneous temperature reading");
                badData.Add(rawLines[i]);
                continue;
            }

            if (Temperature < -60.0M || Temperature > 100.0M)
            {
                errors.Add($"Error - Line {rowNumber}: Unreasonable temperature reading");
                badData.Add(rawLines[i]);
                continue;
            }

            if (string.IsNullOrWhiteSpace(humidityString)
                || decimal.TryParse(humidityString, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal Humidity) is false)
            {
                errors.Add($"Error - Line {rowNumber}: Missing or erroneous humidity reading");
                badData.Add(rawLines[i]);
                continue;
            }

            if (Humidity < 0.0M || Humidity > 100.0M)
            {
                errors.Add($"Error - Line {rowNumber}: Unreasonable humidity reading");
                badData.Add(rawLines[i]);
                continue;
            }

            validDataPoints.Add(new WeatherDataPoint()
            {
                StationName = StationName,
                Timestamp = Timestamp,
                Temperature = Temperature,
                Humidity = Humidity,
                DataSource = DataSourceNames.CsvFile
            });
        }

        _db.WeatherDataPoints.AddRange(validDataPoints);
        _db.SaveChanges();

        results.Add($"Number of valid rows imported: {validDataPoints.Count}");
        results.Add($"Number of invalid rows: {badData.Count}");
        results.Add($"Number of duplicate rows not imported: {duplicates.Count}");

        File.WriteAllLines("bad_data.log", badData);
        File.WriteAllLines("errors.log", errors);

        return (results, errors);
    }
}
