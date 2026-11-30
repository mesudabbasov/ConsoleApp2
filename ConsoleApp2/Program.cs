class Program
{
    static string[] questions =
    {
        "Capital of Azerbaijan?",
        "Months in a year?",
        "Largest ocean?",
        "Water boils at (C)?",
        "Who created C#?",
        "7 x 8 = ?",
        "Largest planet?",
        "Author of Khamsa?",
        "Which is an integer type?",
        "Highest peak of Caucasus?"
    };

    static string[][] options =
    {
        new string[] { "Baku", "Ganja", "Nakhchivan" },
        new string[] { "12", "10", "11" },
        new string[] { "Pacific", "Atlantic", "Indian" },
        new string[] { "100", "90", "120" },
        new string[] { "Microsoft", "Google", "Apple" },
        new string[] { "56", "54", "64" },
        new string[] { "Jupiter", "Saturn", "Mars" },
        new string[] { "Nizami", "Fuzuli", "Nasimi" },
        new string[] { "int", "string", "bool" },
        new string[] { "Elbrus", "Shahdag", "Bazarduzu" }
    };

    static int[] Shuffle(Random random)
    {
        int[] order = { 0, 1, 2 };
        for (int i = 2; i > 0; i--)
        {
            int j = random.Next(0, i + 1);
            int temp = order[i];
            order[i] = order[j];
            order[j] = temp;
        }
        return order;
    }

    static int ReadChoice()
    {
        int choice;
        while (true)
        {
            Console.Write("Choose (1-3): ");
            if (int.TryParse(Console.ReadLine(), out choice) && choice >= 1 && choice <= 3)
            {
                return choice - 1;
            }
        }
    }

    static void Main(string[] args)
    {
        Random random = new Random();
        int score = 0;

        for (int q = 0; q < questions.Length; q++)
        {
            int[] order = Shuffle(random);
            string[] shuffled = new string[3];
            int correctIndex = 0;

            for (int i = 0; i < 3; i++)
            {
                shuffled[i] = options[q][order[i]];
                if (order[i] == 0)
                {
                    correctIndex = i;
                }
            }

            Console.WriteLine($"{q + 1}) {questions[q]}");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"   {i + 1}. {shuffled[i]}");
            }

            int chosen = ReadChoice();

            if (chosen == correctIndex)
            {
                score += 10;
                Console.ForegroundColor = ConsoleColor.Green;
            }
            else
            {
                score -= 10;
                Console.ForegroundColor = ConsoleColor.Red;
            }
            Console.WriteLine($"{q + 1}) {questions[q]} - {shuffled[chosen]}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }

        if (score < 0)
        {
            score = 0;
        }

        Console.WriteLine("Exam finished.");
        Console.WriteLine($"Your score: {score}");
    }
}