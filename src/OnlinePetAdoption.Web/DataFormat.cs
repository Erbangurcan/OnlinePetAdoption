namespace OnlinePetAdoption.Web.Adoptions;

// K-27: the format of the stored data. Must match data-format-version.txt,
// which the rollback selector reads.
public static class DataFormat
{
    public const int Current = 6;

    // Written next to applications.json.
    public const string MarkerFileName = "data-format.txt";
}

// The stored data was written by a release with a newer or unknown format.
public sealed class IncompatibleDataFormatException(string message)
    : IOException(message);
