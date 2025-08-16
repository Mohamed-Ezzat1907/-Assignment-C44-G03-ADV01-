using AssignmentAdvanced.Q01;
using AssignmentAdvanced.Q02;
using AssignmentAdvanced.Q03;
using AssignmentAdvanced.Q04;

namespace AssignmentAdvanced
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01 

            //var range = new Range<int>(5, 15);

            //Console.WriteLine($"Is 10 within the range? {range.InRange(10)}");
            //Console.WriteLine($"Is 20 within the range? {range.InRange(20)}");
            //Console.WriteLine($"The length of the range is: {range.Length()}");

            //Console.WriteLine();

            #endregion

            #region Q02

            //int[] numbers = { 1, 2, 3, 4, 5 };
            //ReverseHelper.ReverseArray(numbers);
            //Console.WriteLine(string.Join(" ", numbers));

            #endregion

            #region Q03

            //int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10,11 ,12 ,13 ,14 };

            //int[] evens = EvenNumbersHelper.GetEvenNumbers(numbers);

            //for (int i = 0; i < evens.Length; i++)
            //{
            //    Console.Write($"{evens[i]}, ");
            //}

            #endregion

            #region Q04

            //FixedSizeList<int> arr = new FixedSizeList<int>(3);

            //arr.Add(10);
            //arr.Add(20);
            //arr.Add(30);

            //if (!arr.Add(40))
            //    Console.WriteLine($"Couldn't add 40 because the list is full.");

            //if (arr.Get(1, out int val))
            //    Console.WriteLine($"Element at index 1: {val}");

            //if (!arr.Get(5,out int val01))
            //    Console.WriteLine($"Index 5 is invalid.");

            #endregion

        }
    }
}
