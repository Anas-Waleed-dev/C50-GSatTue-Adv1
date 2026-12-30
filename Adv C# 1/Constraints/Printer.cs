using Adv_C__1.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Adv_C__1.Constraints
{
    public class Printer<T> where T : IPrintable
    {
        public void PrintItem(T item)
        {
            item.Print();
        }
    }
}
