using System;

class Program
{
    static void Main()
    {
        GList<int> numbers = new GList<int>();
        numbers.Add(10);
        numbers.Add(20);
        numbers.Add(30);

        Console.WriteLine("List after adding elements:");
        for (int i = 0; i < numbers.glist.Count; i++)
        {
            Console.WriteLine(numbers.glist[i]);
        }

        // Remove element at index 1
        int removed = numbers.Remove(1);
        Console.WriteLine($"\nRemoved element: {removed}");

        // Check Contains
        Console.WriteLine("\nContains 20? " + numbers.Contains(20));
        Console.WriteLine("Contains 30? " + numbers.Contains(30));

        // Insert at index 1
        numbers.InsertAt(50, 1);
        Console.WriteLine("\nList after InsertAt:");
        for (int i = 0; i < numbers.glist.Count; i++)
        {
            Console.WriteLine(numbers.glist[i]);
        }

        // DeleteAt index 0
        numbers.DeleteAt(0);
        Console.WriteLine("\nList after DeleteAt:");
        for (int i = 0; i < numbers.glist.Count; i++)
        {
            Console.WriteLine(numbers.glist[i]);
        }

        // Find element at index 0
        int found = numbers.Find(0);
        Console.WriteLine("\nElement at index 0: " + found);

        // Clear list
        numbers.Clear();
        Console.WriteLine("\nList cleared. Count: " + numbers.glist.Count);
    }
}
