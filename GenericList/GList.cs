using System;
using System.Collections.Generic;

public class GList<T>
{
    public List<T> glist;

    public GList()
    {
        glist = new List<T>();
    }

    public void Add(T el)
    {
        glist.Add(el);
    }

    public T Remove(int index)
    {
        if (index >= glist.Count)
        {
            return default(T);
        }
        T el = glist[index];
        glist.RemoveAt(index);
        return el;
    }

    public bool Contains(T el)
    {
        foreach (var obj in glist)
        {
            if (obj.Equals(el))
                return true;
        }
        return false;
    }

    public void Clear()
    {
        glist.Clear();
    }

    public void InsertAt(T el, int ind)
    {
        if (ind >= 0 && ind < glist.Count)
        {
            glist[ind] = el;
        }
    }

    public void DeleteAt(int ind)
    {
        if (ind >= 0 && ind < glist.Count)
        {
            glist.RemoveAt(ind);
        }
    }

    public T Find(int index)
    {
        if (index >= 0 && index < glist.Count)
        {
            return glist[index];
        }
        return default(T);
    }
}