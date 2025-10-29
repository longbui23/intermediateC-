using System;

class Program
{
    static void Main()
    {
        IRepo<User> repo = new GRepo<User>();

        repo.Add(new User { Id = 1, Name = "Alice" });
        repo.Add(new User { Id = 2, Name = "Bob" });

        Console.WriteLine("All users:");
        foreach (var user in repo.GetAll())
        {
            Console.WriteLine($"{user.Id} - {user.Name}");
        }

        var u = repo.GetById(2);
        Console.WriteLine($"\nUser with Id 2: {u.Name}");

        repo.Remove(u);
        repo.Save();

        Console.WriteLine("\nAll users after removal:");
        foreach (var user in repo.GetAll())
        {
            Console.WriteLine($"{user.Id} - {user.Name}");
        }
    }
}