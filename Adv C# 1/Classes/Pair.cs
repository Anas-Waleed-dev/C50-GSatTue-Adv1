using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Adv_C__1.Classes
{
    public class Pair<Tkey,TValue>
    {
        public Pair(Tkey key, TValue value)
        {
           this.Key = key;
           this.Value = value;
        }

        public Tkey Key { get; set; }
        public TValue Value { get; set; }

        public override string ToString()
        {
            return $"Key: {Key} , Value: {Value}";
        }
    }
}
