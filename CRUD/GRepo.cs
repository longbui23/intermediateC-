using System;
using System.Collections.Generic;

public class GRepo<T>: IRepo<T> where T: Entity
{
    private readonly List<T> items = new List<T>();

     public void Add(T item)
    {
        items.Add(item);
    }

    public void Remove(T item)
    {
        items.Remove(item);
    }

    public void Save()
    {
        Console.WriteLine("Change saved!");
    }

    public IEnumerable<T> GetAll()
    {
        return items;
    }

    public T GetById(int id)
    {
        return items[id];
    }
}