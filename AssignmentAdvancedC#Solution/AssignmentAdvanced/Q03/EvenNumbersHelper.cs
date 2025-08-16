using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentAdvanced.Q03
{
    public static class EvenNumbersHelper
    {
        public static int[] GetEvenNumbers(int[] numbers)
        {
            
            int count = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] % 2 == 0)
                    count++;
            }

           
            int[] evenNumbers = new int[count];
            int index = 0;

            
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] % 2 == 0)
                {
                    evenNumbers[index] = numbers[i];
                    index++;
                }
            }

            return evenNumbers;
        }
    }
}
