/// <summary>
/// Represents a guitar string and the notes available at its frets.
/// </summary>
class GuitarString
{
    private readonly Dictionary<string, double> noteToFreq = new() //key = note    value = freq at octave 0
    {
        ["C"] = 16.35,
        ["C#"] = 17.32,
        ["D"] = 18.35,
        ["D#"] = 19.45,
        ["E"] = 20.60,
        ["F"] = 21.83,
        ["F#"] = 23.12,
        ["G"] = 24.50,
        ["G#"] = 25.96,
        ["A"] = 27.50,
        ["A#"] = 29.14,
        ["B"] = 30.87
    };

    private readonly string[] ChromaticNotesSharps = ["C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B"]; //12 entries

    private readonly string[] StringNotes = new string[20];

    private int StartingOctave { get; set; }

    public int FretCount => StringNotes.Length;

    public GuitarString(string UnfrettedNote, int Octave)
    {
        StartingOctave = Octave; //set octave
        //find where first note is in chromatic scale
        int indexOfUnfretted = Array.IndexOf(ChromaticNotesSharps, UnfrettedNote); //find index of unfretted note

        //assign notes to frets
        for (int i = 0; i < 20 ; i ++)
        {
            StringNotes[i] = ChromaticNotesSharps[(indexOfUnfretted+i)%12];
        }
    }
    
    public void PrintFrets() //print out the string's fret numbers w/ notes
    {
        Console.WriteLine("Fret\t|\tNote");        
        int i = 0;
        foreach (string note in StringNotes)
        {
            Console.WriteLine($"{i}\t|\t{note}");
            i++;
        }
    }

    public string GetNote(int fret)
    {
        if (fret < 0 || fret >= StringNotes.Length)
            throw new ArgumentOutOfRangeException(nameof(fret));

        return StringNotes[fret];
    }

    public bool CheckNote(int fret, string note)
    {
        if (fret < 0 || fret >= StringNotes.Length)
            return false;

        if (string.IsNullOrWhiteSpace(note))
            return false;

        return string.Equals(GetNote(fret), note.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    public void PlayString(string Note, int Octave)
    {
        int frequency = (int)Math.Round(noteToFreq[Note] * Math.Pow(2, Octave)); 
        Console.Beep(frequency, 1000);
    }

    public void PlayString(string Note) //default octave 4 overload
    {
        int frequency = (int)Math.Round(noteToFreq[Note] * Math.Pow(2, 4)); 
        Console.Beep(frequency, 1000);
    }
}