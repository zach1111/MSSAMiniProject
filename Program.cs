// Summary: Provides the console menu and note-identification quiz for the guitar fretboard trainer.

Guitar guitar = new("Standard");
bool keepRunning = true;

while (keepRunning)
{
    Console.WriteLine("\nSelect task: 1. String quiz 2. Exit");
    string? userSelection = Console.ReadLine()?.Trim();

    switch (userSelection)
    {
        case "1":
            NoteQuiz(guitar);
            break;
        case "2":
            keepRunning = false;
            break;
        default:
            Console.WriteLine("Please enter 1 or 2.");
            break;
    }
}

Console.WriteLine("Goodbye!");

void NoteQuiz(Guitar quizGuitar)
{
    const int defaultQuestionCount = 10;
    const int maximumQuestionCount = 100;

    int? selectedStringIndex = null;
    Console.WriteLine("\nSelect string mode: 1-6 for a single string, or 0 for all strings:");
    string? stringSelection = Console.ReadLine()?.Trim();

    if (int.TryParse(stringSelection, out int stringNumber))
    {
        if (stringNumber == 0)
        {
            Console.WriteLine("Selected mode: all strings.");
        }
        else if (stringNumber >= 1 && stringNumber <= quizGuitar.Strings.Count)
        {
            selectedStringIndex = stringNumber - 1;
            Console.WriteLine($"Selected mode: string {stringNumber} only.");
        }
        else
        {
            Console.WriteLine("Invalid string number. Using all strings.");
        }
    }
    else
    {
        Console.WriteLine("Invalid string selection. Using all strings.");
    }

    Console.WriteLine($"\nSelect number of questions, or press Enter for the default ({defaultQuestionCount}):");
    string? userQuestions = Console.ReadLine();
    int questionCount = defaultQuestionCount;

    if (!string.IsNullOrWhiteSpace(userQuestions))
    {
        if (!int.TryParse(userQuestions, out int userInput) || userInput < 1 || userInput > maximumQuestionCount)
        {
            Console.WriteLine($"Please enter a whole number from 1 to {maximumQuestionCount}. Using {defaultQuestionCount}.");
        }
        else
        {
            questionCount = userInput;
        }
    }

    Random random = new();
    int correctAnswers = 0;
    List<(int StringNumber, int Fret, string QuestionType, string Guess, string CorrectAnswer, bool IsCorrect)> quizResults = new();

    for (int currentQuestion = 1; currentQuestion <= questionCount; currentQuestion++)
    {
        int stringIndex = selectedStringIndex
            ?? random.Next(quizGuitar.Strings.Count);
        GuitarString selectedString = quizGuitar.Strings[stringIndex];
        int fret = random.Next(selectedString.FretCount);
        string answer = selectedString.GetNote(fret);
        bool askForNote = random.Next(2) == 0;
        string questionType = askForNote ? "Position to note" : "Note to position";
        string correctAnswer = askForNote ? answer : $"{stringIndex + 1},{fret}";

        Console.WriteLine($"\nQuestion {currentQuestion} of {questionCount}");
        if (askForNote)
        {
            Console.WriteLine($"What note is on string {stringIndex + 1}, fret {fret}?");
        }
        else
        {
            Console.WriteLine($"Which string and fret has the note {answer}? Enter as string,fret (for example 2,5).");
        }

        string? noteGuess = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(noteGuess))
        {
            Console.WriteLine($"Answer: {correctAnswer}");
            quizResults.Add((stringIndex + 1, fret, questionType, "(no answer)", correctAnswer, false));
            continue;
        }

        string guess = noteGuess.Trim();
        bool isCorrect = askForNote
            ? selectedString.CheckNote(fret, guess)
            : IsPositionAnswer(guess, quizGuitar, answer);

        if (isCorrect && !askForNote)
        {
            correctAnswer = guess;
        }

        if (isCorrect)
        {
            correctAnswers++;
            Console.WriteLine("Correct!");
            selectedString.PlayString(answer);
        }
        else
        {
            Console.WriteLine(askForNote
                ? $"Not quite. The answer is {correctAnswer}."
                : $"Not quite. One valid position is {correctAnswer}.");
        }

        quizResults.Add((stringIndex + 1, fret, questionType, guess, correctAnswer, isCorrect));
    }

    double accuracy = (double)correctAnswers / questionCount * 100;
    Console.WriteLine($"\nQuiz complete: {correctAnswers}/{questionCount} correct ({accuracy:F0}%).");
    Console.WriteLine("\nQuiz results:");
    Console.WriteLine("String | Fret | Question Type   | Guess       | Correct Answer | Result");
    Console.WriteLine("-------|------|-----------------|-------------|----------------|--------");

    foreach ((int resultStringNumber, int resultFret, string resultQuestionType, string resultGuess, string resultCorrectAnswer, bool resultIsCorrect) in quizResults)
    {
        Console.WriteLine($"{resultStringNumber,6} | {resultFret,4} | {resultQuestionType,-15} | {resultGuess,-11} | {resultCorrectAnswer,-14} | {(resultIsCorrect ? "Correct" : "Incorrect")}");
    }
}

bool IsPositionAnswer(string guess, Guitar guitar, string expectedNote)
{
    string[] parts = guess.Split(',', StringSplitOptions.TrimEntries);
    return parts.Length == 2
        && int.TryParse(parts[0], out int stringNumber)
        && int.TryParse(parts[1], out int fret)
        && stringNumber >= 1
        && stringNumber <= guitar.Strings.Count
        && guitar.Strings[stringNumber - 1].CheckNote(fret, expectedNote);
}
