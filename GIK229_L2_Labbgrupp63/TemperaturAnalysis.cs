using System;

class TemperatureAnalysis
{
    private int[] temperatures = new int[31];

    public TemperatureAnalysis()
    {
        Random random = new Random();

        // Slumpar temperaturer för att simulera vädret i maj.
        for (int i = 0; i < temperatures.Length; i++)
        {
            temperatures[i] = random.Next(5, 26);
        }
    }

    // Visar temperaturen för varje dag.
    public void ShowTemperatures()
    {
        for (int i = 0; i < temperatures.Length; i++)
        {
            Console.WriteLine($"{i + 1} maj: {temperatures[i]} °C");
        }
    }

    // Beräknar medeltemperaturen.
    public double CalculateAverage()
    {
        int sum = 0;

        for (int i = 0; i < temperatures.Length; i++)
        {
            sum += temperatures[i];
        }

        return (double)sum / temperatures.Length;
    }

    // Hittar högsta temperaturen.
    public void ShowHighest()
    {
        int highest = temperatures[0];

        for (int i = 0; i < temperatures.Length; i++)
        {
            if (temperatures[i] > highest)
            {
                highest = temperatures[i];
            }
        }

        // Visar alla dagar med högsta temperaturen.
        for (int i = 0; i < temperatures.Length; i++)
        {
            if (temperatures[i] == highest)
            {
                Console.WriteLine($"{i + 1} maj: {highest} °C");
            }
        }
    }

    // Hittar lägsta temperaturen.
    public void ShowLowest()
    {
        int lowest = temperatures[0];

        for (int i = 0; i < temperatures.Length; i++)
        {
            if (temperatures[i] < lowest)
            {
                lowest = temperatures[i];
            }
        }

        // Visar alla dagar med lägsta temperaturen.
        for (int i = 0; i < temperatures.Length; i++)
        {
            if (temperatures[i] == lowest)
            {
                Console.WriteLine($"{i + 1} maj: {lowest} °C");
            }
        }
    }// 5. Beräknar mediantemperaturen.
public double CalculateMedian()
{
    // Kopierar arrayen för att behålla originalordningen.
    int[] sorted = (int[])temperatures.Clone();

    Array.Sort(sorted);

    int middle = sorted.Length / 2;

    if (sorted.Length % 2 == 0)
    {
        return (sorted[middle - 1] + sorted[middle]) / 2.0;
    }

    return sorted[middle];
}

// 6. Sorterar temperaturerna.
public void SortTemperatures(bool ascending)
{
    int[] sorted = (int[])temperatures.Clone();
    int[] days = new int[temperatures.Length];

    // Sparar dagarna så att datumen följer med vid sortering.
    for (int i = 0; i < days.Length; i++)
    {
        days[i] = i + 1;
    }

    Array.Sort(sorted, days);

    if (!ascending)
    {
        Array.Reverse(sorted);
        Array.Reverse(days);
    }

    for (int i = 0; i < sorted.Length; i++)
    {
        Console.WriteLine($"{days[i]} maj: {sorted[i]} °C");
    }
}

// 7. Filtrerar temperaturer över ett angivet värde.
public void FilterTemperatures(double threshold)
{
    bool found = false;

    for (int i = 0; i < temperatures.Length; i++)
    {
        if (temperatures[i] > threshold)
        {
            Console.WriteLine($"{i + 1} maj: {temperatures[i]} °C");
            found = true;
        }
    }

    if (!found)
    {
        Console.WriteLine("Inga dagar över den angivna temperaturen.");
    }
}

// 8. Visar vald dag samt dagen före och efter.
public void ShowDay(int day)
{
    int index = day - 1;

    if (day > 1)
    {
        Console.WriteLine($"Dagen före: {day - 1} maj: {temperatures[index - 1]} °C");
    }
    else
    {
        Console.WriteLine("Det finns ingen föregående dag i maj.");
    }

    Console.WriteLine($"Vald dag: {day} maj: {temperatures[index]} °C");

    if (day < temperatures.Length)
    {
        Console.WriteLine($"Dagen efter: {day + 1} maj: {temperatures[index + 1]} °C");
    }
    else
    {
        Console.WriteLine("Det finns ingen efterföljande dag i maj.");
    }
}

// 9. Hittar den vanligaste temperaturen.
public void ShowMostCommon()
{
    int[] counts = new int[temperatures.Length];
    int highestCount = 0;

    // Räknar hur många gånger varje temperatur förekommer.
    for (int i = 0; i < temperatures.Length; i++)
    {
        for (int j = 0; j < temperatures.Length; j++)
        {
            if (temperatures[i] == temperatures[j])
            {
                counts[i]++;
            }
        }

        if (counts[i] > highestCount)
        {
            highestCount = counts[i];
        }
    }

    if (highestCount == 1)
    {
        Console.WriteLine("Ingen temperatur förekommer mer än en gång.");
        return;
    }

    Console.WriteLine("Vanligast förekommande temperatur:");

    for (int i = 0; i < temperatures.Length; i++)
    {
        if (counts[i] == highestCount)
        {
            bool alreadyShown = false;

            // Kontrollerar att temperaturen inte redan visats.
            for (int j = 0; j < i; j++)
            {
                if (temperatures[i] == temperatures[j])
                {
                    alreadyShown = true;
                    break;
                }
            }

            if (!alreadyShown)
            {
                Console.WriteLine($"{temperatures[i]} °C, {highestCount} gånger");
            }
        }
    }
}
}