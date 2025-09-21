using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Choose quiz: US or RU");
        string quizChoice = Console.ReadLine();

        switch (quizChoice)
        {
            case "US":
                {
                    Random randomUS = new Random();
                    int randomNumberUS = randomUS.Next(1, 74);
                    Console.WriteLine($"Does the US have {randomNumberUS} states?");
                    Console.WriteLine("Enter your answer in a numeric form, i.e: 20:");
                    string userInput = Console.ReadLine();
                    if (int.TryParse(userInput, out int userAns))
                    {
                        switch (userAns)
                        {
                            case 50:
                                Console.WriteLine("Correct answer!");
                                break;
                            default:
                                Console.WriteLine("Mate, go pick up a book, goddamn.");
                                break;
                        }
                    }
                    break;
                }

            case "RU":
                {
                    Random randomRU = new Random();
                    int randomNumberRU = randomRU.Next(1, 32);
                    Console.WriteLine($"Does the Russian Federation have {randomNumberRU} neighboring countries?");
                    Console.WriteLine("Enter your answer in a numeric form, i.e: 20:");
                    string userInputRU = Console.ReadLine();
                    if (int.TryParse(userInputRU, out int userAnsRU))
                    {
                        switch (userAnsRU)
                        {
                            case 14:
                                Console.WriteLine("Correct answer!");
                                break;
                            default:
                                Console.WriteLine("You might be a caveman...");
                                break;
                        }
                    }
                    break;
                }
            default:
                Console.WriteLine("Invalid quiz choice.");
                break;
        }
            Console.ReadLine();
    }
         
}
