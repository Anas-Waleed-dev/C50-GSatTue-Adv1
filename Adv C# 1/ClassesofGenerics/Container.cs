using System;
using System.Collections.Generic;
using System.Text;

namespace Adv_C__1.Classes
{
    public class Container<T>
    {
        private List<T> items = new List<T>();
        public void Add(T item)
        {
            items.Add(item);
        }
       
        public T Get(int index)
        {
            if (index < 0)
            {
                Console.WriteLine("The index is less than zero.");
            }
             
            return items[index];
        }

    }
}
