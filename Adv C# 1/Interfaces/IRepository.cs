using System;
using System.Collections.Generic;
using System.Text;

namespace Adv_C__1.Interfaces
{
    public interface IRepository<T>
    {
        void Add(T item);
        T Get(int id);
        List<T> GetAll();
        void Remove(T item);

    }
}
