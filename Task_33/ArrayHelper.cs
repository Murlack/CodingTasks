using System;
using System.Collections.Generic;
using System.Text;

namespace Task_33
{
    public static class ArrayHelper
    {
        public static int FindElement<T>(T[] array, T target)
        {
            int index = 0;

            foreach (var item in array)
            {
                if (object.Equals(target, item))
                {
                    return index;
                }

                index++;
            }

            return -1;
        }
    }
}
