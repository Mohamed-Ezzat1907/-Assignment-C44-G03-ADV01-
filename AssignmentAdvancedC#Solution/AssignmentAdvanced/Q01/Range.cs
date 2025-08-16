using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentAdvanced.Q01
{
    internal class Range<T> where T : IComparable<T>
    {
        #region Properties

        public T Min { get; }
        public T Max { get; }

        #endregion

        #region Constructor

        public Range(T min, T max)
        {
            if (min.CompareTo(max) > 0)
            {
                Console.WriteLine("The minimum value cannot be greater than the maximum value");
            }

            Min = min;
            Max = max;

        }

        #endregion

        #region Methods
        public bool InRange(T value)
        {
            return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
        }

        public double Length()
        {
            double minValue = Convert.ToDouble(Min);
            double maxValue = Convert.ToDouble(Max);
            return maxValue - minValue;
        }

        #endregion
    }
}
