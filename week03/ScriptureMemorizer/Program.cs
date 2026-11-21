using System;

class Program
{
    static void Main(string[] args)
    {
        // Extra feature: The user can choose between multiple scriptures.
        List<Scripture> scriptures = new List<Scripture>();

        Reference reference1 = new Reference("John", 3, 16);
        Scripture scripture1 = new Scripture(
            reference1,
            "For God so loved the world that he gave his only begotten Son that whosoever believeth in him should not perish but have everlasting life"
        );

        Reference reference2 = new Reference("Proverbs", 3, 5, 6);
        Scripture scripture2 = new Scripture(
            reference2,
            "Trust in the Lord with all thine heart and lean not unto thine own understanding in all thy ways acknowledge him and he shall direct thy paths"
        );

        scriptures.Add(scripture1);
        scriptures.Add(scripture2);

        Console.WriteLine("SCRIPTURE MEMORIZER");
        Console.WriteLine("Choose a scripture:");
        Console.WriteLine("1. John 3:16");
        Console.WriteLine("2. Proverbs 3:5-6");
        Console.Write("Enter your choice: ");

        string choice = Console.ReadLine();

        Scripture selectedScripture;

        if (choice == "2")
        {
            selectedScripture = scripture2;
        }
        else
        {
            selectedScripture = scripture1;
        }

        while (!selectedScripture.IsCompletelyHidden())
        {
            Console.Clear();

            Console.WriteLine(selectedScripture.GetDisplayText());

            Console.WriteLine();
            Console.Write("Press Enter to hide words or type 'quit' to exit: ");

            string input = Console.ReadLine();

            if (input != null && input.ToLower() == "quit")
            {
                break;
            }

            selectedScripture.HideRandomWords(3);
        }

        Console.Clear();
        Console.WriteLine(selectedScripture.GetDisplayText());
        Console.WriteLine();
        Console.WriteLine("Practice complete! Keep memorizing.");
    }
}
