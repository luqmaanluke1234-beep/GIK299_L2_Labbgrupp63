
using System;

class Program
{
    static void Main(string[] args)
    {
        // Skapar ett objekt som ansvarar för temperaturanalyserna.
        TemperatureAnalysis analysis = new TemperatureAnalysis();

        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("=== Disas temperaturanalys ===");
            Console.WriteLine("1. Visa alla temperaturer");
            Console.WriteLine("2. Visa medeltemperatur");
            Console.WriteLine("3. Visa högsta temperatur");
            Console.WriteLine("4. Visa lägsta temperatur");
            Console.WriteLine("5. Visa mediantemperatur");
            Console.WriteLine("6. Sortera temperaturer");
            Console.WriteLine("7. Filtrera temperaturer");
            Console.WriteLine("8. Sök efter en dag");
            Console.WriteLine("9. Visa vanligaste temperaturen");
            Console.WriteLine("0. Avsluta");

            Console.Write("Välj alternativ: ");
            string choice = Console.ReadLine();

            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    analysis.ShowTemperatures();
                    break;

                case "2":
                    Console.WriteLine($"Medeltemperatur: {analysis.CalculateAverage():F2} °C");
                    break;

                case "3":
                    analysis.ShowHighest();
                    break;

                case "4":
                    analysis.ShowLowest();
                    break;

                case "5":
                    Console.WriteLine($"Mediantemperatur: {analysis.CalculateMedian():F2} °C");
                    break;

                case "6":
                    Console.WriteLine("1. Stigande ordning");
                    Console.WriteLine("2. Fallande ordning");
                    Console.Write("Välj alternativ: ");

                    string sortChoice = Console.ReadLine();

                    if (sortChoice == "1")
                    {
                        analysis.SortTemperatures(true);
                    }
                    else if (sortChoice == "2")
                    {
                        analysis.SortTemperatures(false);
                    }
                    else
                    {
                        Console.WriteLine("Ogiltigt alternativ.");
                    }

                    break;

                case "7":
                    Console.Write("Ange temperaturgräns: ");

                    double threshold;

                    while (!double.TryParse(Console.ReadLine(), out threshold))
                    {
                        Console.Write("Ogiltig temperatur. Försök igen: ");
                    }

                    analysis.FilterTemperatures(threshold);
                    break;

                case "8":
                    Console.Write("Ange en dag i maj (1-31): ");

                    int day;

                    // Kontrollerar att användaren anger en giltig dag.
                    while (!int.TryParse(Console.ReadLine(), out day)
                           || day < 1 || day > 31)
                    {
                        Console.Write("Ogiltig dag. Ange en dag mellan 1 och 31: ");
                    }

                    analysis.ShowDay(day);
                    break;

                case "9":
                    analysis.ShowMostCommon();
                    break;

                case "0":
                    running = false;
                    Console.WriteLine("Programmet avslutas.");
                    break;

                default:
                    Console.WriteLine("Ogiltigt alternativ.");
                    break;
            }

            if (running)
            {
                Console.WriteLine();
                Console.WriteLine("Tryck Enter för att fortsätta.");
                Console.ReadLine();
            }
        }
    }
}
