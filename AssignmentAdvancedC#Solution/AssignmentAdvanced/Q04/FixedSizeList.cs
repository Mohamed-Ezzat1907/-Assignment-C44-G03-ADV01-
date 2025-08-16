using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentAdvanced.Q04
{
    internal class FixedSizeList<T>
    {
        #region Properties

        private T[] items;
        private int count;
        public int Capacity { get; }

        #endregion

        #region Constructor

        public FixedSizeList(int capacity)
        {
            if (capacity <= 0)
            {
                Console.WriteLine("Capacity must be greater than zero.");
                capacity = 1; 
            }

            Capacity = capacity;
            items = new T[capacity];
            count = 0;
        }

        #endregion

        #region Methods

        public bool Add(T item)
        {
            if (count >= Capacity)
            {
                Console.WriteLine("List is full. Cannot add more elements.");
                return false;
            }

            items[count] = item;
            count++;
            return true;
        }

        public bool Get(int index, out T value)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Invalid index.");
                value = default(T);
                return false;
            }

            value = items[index];
            return true;
        }

        #endregion
    }
}
