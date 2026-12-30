using Adv_C__1.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace Adv_C__1.Constraints
{
    public class Document : IPrintable
    {
        public string Title { get; set; }
        public void Print() => Console.WriteLine($"Printing : {Title}");

    }
}
