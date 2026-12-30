# Guitar Fretboard Trainer
	- Fretboard learning/quiz 
	- C#/.NET Console App
	- Custom Data Types: Guitar, String, Quiz

## Solution Structure
```b
- Dependencies
- Models
	-> Guitar.cs
	-> GuitarString.cs
	-> Quiz.cs
	-> Question.cs
- Components
	-> QuizEngine.cs
	-> AudioPlayer.cs
	-> ConsoleUI.cs
- Assets
	-> Audio Samples
- README.md
- Program.cs
```

## Workflow
```b
- User selects quiz option
- For mini project - constructs a guitar w/ strings in standard tuning
- User selects a string
- Quiz instantiates, randomly generates a note and asks for its location on fretboard
- User provides answer, immediate feedback given & note is sounded
- Repeat cycle X times until quiz finished
- Quiz provides feedback afterward

- Stretch goals: Spectre.Console UI, record quiz data for later use, GUI (MAUI), AI analysis of historic data, "Freeplay"
```

### Planned Development: 10 hours

