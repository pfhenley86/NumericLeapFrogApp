int guessCount = 1;
int maxNumber = Random.Shared.Next(1, 50);
int currentValue;
int guessIncrement;
bool validGuess;

Console.WriteLine("Numeric LeapFrog - A number Guessing Game");
Console.WriteLine("Get close to the number without going over.");
Console.WriteLine("Each guess is added to the previous guess");
Console.WriteLine("When you are within three or you go over, the game is over.");
Console.WriteLine("Get close in as few guesses as possible without going over.");
Console.ReadLine();

Console.Write("Please enter the starting number: ");
string startingNumberText = Console.ReadLine() ?? "1";
int.TryParse(startingNumberText, out currentValue);

while (currentValue < maxNumber - 3)
{
    Console.WriteLine();
    Console.WriteLine(
        $"""
        You aren't there yet. Add another value to your 
        current guess of {currentValue}. You have made 
        {guessCount} {(guessCount == 1 ? "guess" : "guesses")}.
        """);
    Console.WriteLine();
    
    guessCount++;

    do
    {
        Console.Write("Please enter a valid number to add to your guess: ");
        string nextNumberText = Console.ReadLine() ?? "1";
        validGuess = int.TryParse(nextNumberText, out guessIncrement);
    } while (validGuess == false);
    
    currentValue += guessIncrement;
}

Console.WriteLine();

if (currentValue <= maxNumber)
{
    Console.WriteLine(
        $"""
        You win! The max number was {maxNumber} and you
        guessed {currentValue}. It only took you {guessCount} 
        guesses.
        """);
}
else
{
    Console.WriteLine(
        $"""
        Sorry, you lost. The max number was {maxNumber} and you
        guessed {currentValue}. It took you {guessCount}
        guesses before you went over.
        """);
}

Console.ReadLine();