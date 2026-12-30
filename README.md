# Guitar Fretboard Trainer

A C# console application for practicing the notes on a guitar fretboard. The app models a guitar in standard tuning and quizzes the user on notes at different string and fret positions.

## Features

- Standard six-string guitar tuning.
- Choose one string to practice or quiz across all six strings.
- Choose the number of questions (1–100), or press Enter for the default of 10.
- Randomly receive either of two question types: identify a note at a string and fret, or find a string and fret for a given note.
- For note-to-position questions, any valid string and fret with the requested note is accepted.
- Receive feedback after each answer and a final score with a question-by-question results table.
- On a correct answer, the app attempts to play a tone.

## Requirements

- .NET 10 SDK
- Windows (the project targets `net10.0-windows` due to current use of Console.Beep())

## Run

From the project directory, run:

```powershell
dotnet run
```

## How to use

1. Choose `1` to start a string quiz or `2` to exit.
2. Choose a string from `1` to `6`, or enter `0` to include all strings. An invalid selection defaults to all strings.
3. Enter a question count from `1` to `100`, or press Enter for 10 questions.
4. Answer the randomly selected question type:
   - **Position to note:** Enter the note at the given string and fret (for example, `C#` or `A`). Note matching is case-insensitive.
   - **Note to position:** Enter a string and fret as `string,fret` (for example, `2,5`). Any position with the requested note is accepted.
5. Review your score and the results table when the quiz ends.

The quiz randomly selects between asking for the note at a position and asking for a position that produces a given note.

## Project structure

```text
.
├── Models/
│   ├── Guitar.cs
│   └── GuitarString.cs
├── Program.cs
└── FretboardProject.csproj
```

- `Models/Guitar.cs` defines a guitar and stores its standard-tuned strings.
- `Models/GuitarString.cs` defines a guitar string, storing fret/note pairs and checks note guesses.
- `Program.cs` runs the console menu and quiz.
