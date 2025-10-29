using System;

public class Program
{
    public static void Main()
    {
        Stack<int> t = new Stack<int>();

        t.Push(12);
        t.Push(20);
        t.Push(30);
        t.Push(12);
        Console.WriteLine(t.Count());


        t.Pop();
        Console.WriteLine(t.Count());

                Stack<string> e = new Stack<string>();

        e.Push("a");
        e.Push("b");
        e.Push("c");
        e.Push("d");
        Console.WriteLine(t.Count());


        t.Pop();
        Console.WriteLine(t.Count());
    }
}
