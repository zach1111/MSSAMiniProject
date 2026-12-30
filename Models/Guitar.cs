/// <summary>
/// Represents a guitar and the strings configured for its tuning.
/// </summary>
class Guitar
{
    public string Tuning { get; }

    private static readonly (string Note, int Octave)[] StandardTuning =
    {
        ("E", 4),
        ("B", 3),
        ("G", 3),
        ("D", 3),
        ("A", 2),
        ("E", 2)
    };

    public IReadOnlyList<GuitarString> Strings { get; }

    public Guitar(string tuning = "Standard")
    {
        (string Note, int Octave)[] tuningNotes;

        switch (tuning)
        {
            case "Standard":
                tuningNotes = StandardTuning;
                break;
            default:
                throw new ArgumentException($"Unsupported tuning: {tuning}", nameof(tuning));
        }

        Tuning = tuning;
        Strings = tuningNotes
            .Select(note => new GuitarString(note.Note, note.Octave))
            .ToArray();
    }
}
