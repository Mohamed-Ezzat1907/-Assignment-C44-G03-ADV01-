using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentAdvanced.Q02
{
    public static class ReverseHelper
    {
        public static void ReverseArray<T>(T[] array)
        {
            if (array == null || array.Length <= 1)
                return;

            int left = 0;
            int right = array.Length - 1;

            while (left < right)
            {

                T temp = array[left];
                array[left] = array[right];
                array[right] = temp;

                left++;
                right--;
            }
        }
    }
}
