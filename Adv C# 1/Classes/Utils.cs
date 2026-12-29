using System;
using System.Collections.Generic;
using System.Text;

namespace Adv_C__1.Classes
{
    public static class Utils
    {
        public static void Swap<T>(ref T a,ref T b)
        {
            (a, b) = (b, a);
        }
    }
}
