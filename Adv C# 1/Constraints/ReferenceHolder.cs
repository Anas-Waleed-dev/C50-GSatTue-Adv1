using System;
using System.Collections.Generic;
using System.Text;

namespace Adv_C__1.Constraints
{
    public class ReferenceHolder<T> where T:class 
    {
        public ReferenceHolder(T item)
        {
            Item = item;
        }

        public T Item { get; set; }
    }
}
