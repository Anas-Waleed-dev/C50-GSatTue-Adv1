using System;
using System.Collections.Generic;
using System.Text;

namespace Adv_C__1.Constraints
{
    public class Factory<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }
}
