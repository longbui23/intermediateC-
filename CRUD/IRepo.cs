using System;
using System.Collections.Generic;
using System.Security.Cryptography;

public interface IRepo<T>
{
    void Add(T item);
    void Remove(T item);
    void Save();
    IEnumerable<T> GetAll();
    T GetById(int id);
}