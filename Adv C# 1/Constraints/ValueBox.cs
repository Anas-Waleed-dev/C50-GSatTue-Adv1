using System;
using System.Collections.Generic;
using System.Text;

namespace Adv_C__1.Constraints
{
    public class ValueBox<T> where T : struct
    {
        public ValueBox(T value)
        {
            Value = value;
        }

        public T Value { get; set; }
    }
}
