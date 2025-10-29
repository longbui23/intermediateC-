using System;
using System.Collections.Generic;

public class Stack<T>
{
    public List<T> container;

    public Stack()
    {
        container = new List<T>();
    }

    public int Count()
    {
        return container.Count;
    }

    public T Pop()
    {
        int last_ind = container.Count - 1;
        T el = container[last_ind];
        container.RemoveAt(last_ind);
        return el;
    }

    public void Push(T el)
    {
        container.Add(el);
    }
}