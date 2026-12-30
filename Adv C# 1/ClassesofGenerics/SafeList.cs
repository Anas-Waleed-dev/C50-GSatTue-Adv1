using System;
using System.Collections.Generic;
using System.Text;

namespace Adv_C__1.ClassesofGenerics
{
    public class SafeList<T>
    {
        private  List<T> _items = new List<T>();

        public void Add(T item) => _items.Add(item);

        public T Get(int index)
        {
            if (index < 0 || index >= _items.Count)
                return default!; 

            return _items[index];
        }
    }
}
