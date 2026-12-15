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
    }
}