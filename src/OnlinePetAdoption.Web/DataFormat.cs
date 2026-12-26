using System.Globalization;

namespace OnlinePetAdoption.Web.Adoptions;

// K-27: the format of the stored data. Must match data-format-version.txt,
// which the rollback selector reads.
public static class DataFormat
{
    public const int Current = 6;

    // Written next to applications.json.
    public const string MarkerFileName = "data-format.txt";

    // A missing marker means data from before K-27 or no data yet. Releases
    // before K-27 ignore the marker, so they still read older data as before.
    public static void EnsureReadable(string markerPath)
    {
        if (!File.Exists(markerPath))
        {
            return;
        }

        var text = File.ReadAllText(markerPath).Trim();
        if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var stored))
        {
            throw new IncompatibleDataFormatException(
                $"{MarkerFileName} does not contain a data format number. " +
                "Restore the backup made before the last deployment.");
        }

        if (stored > Current)
        {
            throw new IncompatibleDataFormatException(
                $"The stored data uses format {stored}, but this release reads format {Current} or older. " +
                "Start a release that reads this format, or restore the backup made before it was deployed.");
        }
    }

    public static void Record(string markerPath)
    {
        var temporaryPath = $"{markerPath}.{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllText(temporaryPath, $"{Current}\n");
            File.Move(temporaryPath, markerPath, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }
}

// The stored data was written by a release with a newer or unknown format.
public sealed class IncompatibleDataFormatException(string message)
    : IOException(message);
