using System;
using System.Collections.Generic;
using System.Text;

namespace Adv_C__1.Classes
{
    public static class MathHelper
    {
        public static T FindMax<T>(T a, T b) where T: IComparable<T>
        {
            return a.CompareTo(b) >=0 ? a : b;
        } 
    }
}
