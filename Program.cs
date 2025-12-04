using System;
using System.Collections.Generic;

class Result
{
    public static int getInvalidServiceIDs(List<string> serviceID, List<string> status, List<int> timestamp)
    {
        Dictionary<string, List<int>> services = new Dictionary<string, List<int>>();
        int n = serviceID.Count;

        // group records by service id
        for (int i = 0; i < n; i++)
        {
            string currentService = serviceID[i];
            if (!services.ContainsKey(currentService))
            {
                services[currentService] = new List<int>();
            }
            services[currentService].Add(i);
        }

        int count = 0;

        foreach (var service in services)
        {
            List<int> ids = service.Value;

            // sort by time
            ids.Sort((x, y) => timestamp[x].CompareTo(timestamp[y]));

            bool isValid = true;

            // first must be DOWN
            if (status[ids[0]] != "DOWN")
            {
                isValid = false;
            }

            // last must be UP
            if (status[ids[ids.Count - 1]] != "UP")
            {
                isValid = false;
            }

            // check if they alternate
            for (int j = 0; j < ids.Count - 1; j++)
            {
                if (status[ids[j]] == status[ids[j + 1]])
                {
                    isValid = false;
                    break;
                }
            }

            if (!isValid)
            {
                count++;
            }
        }

        return count;
    }
}

class Solution
{
    public static void Main(string[] args)
    {
        // unos broja servisa
        Console.Write("Enter number of service entries: ");
        int serviceCount = int.Parse(Console.ReadLine());

        List<string> serviceID = new List<string>();
        List<string> status = new List<string>();
        List<int> timestamp = new List<int>();

        // unos podataka
        for (int i = 0; i < serviceCount; i++)
        {
            Console.Write($"Service ID #{i + 1}: ");
            serviceID.Add(Console.ReadLine());

            Console.Write($"Status #{i + 1} (UP/DOWN): ");
            status.Add(Console.ReadLine().ToUpper());

            Console.Write($"Timestamp #{i + 1}: ");
            timestamp.Add(int.Parse(Console.ReadLine()));
        }

        // računanje rezultata
        int result = Result.getInvalidServiceIDs(serviceID, status, timestamp);

        // ispis rezultata
        Console.WriteLine($"\nNumber of invalid services: {result}");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
