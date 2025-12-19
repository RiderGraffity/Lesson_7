using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_7
{
    internal class Vector : IMath, ISort
    {
        public int[] array { get; set; }

        int IMath.Max()
        {
            int max = array[0];

            foreach (var item in array)
            {
                if (item > max)
                {
                    max = item;
                }
            }

            return max;
        }

        int IMath.Min()
        {
            int min = array[0];

            foreach (var item in array)
            {
                if (item < min)
                {
                    min = item;
                }
            }

            return min;
        }

        float IMath.Avg()
        {
            float avg = 0;
            foreach (var item in array)
            {
                avg += item;
            }

            return avg / array.Length;

        }
        bool IMath.Search(int valueToSearch)
        {
            foreach (var item in array)
            {
                if (item == valueToSearch)
                {
                    return true;
                }
            }
            return false;
        }


        public Vector(params int[] x)
        {
            array = new int[x.Length];
            Array.Copy(x, array, array.Length);
        }


        public int this[int index]
        {
            get
            {
                if (index >= 0 && index < array.Length)
                {
                    return array[index];
                }
                throw new IndexOutOfRangeException();
            }
            set
            {
                array[index] = value;
            }
        }

        public override string ToString()
        {
            string result = string.Empty;
            foreach (int x in array)
            {
                result += $"{x.ToString()}, ";
            }
            return result;
        }


        public void SortAsc()
        {
            Array.Sort(array);
        }

        public void SortDesc()
        {
            Array.Sort(array);
            Array.Reverse(array);
        }

        public void SortByParam(bool isAsc)
        {
            if (isAsc)
            {
                SortAsc();
            }
            else
            {
                SortDesc();
            }
        }
    }
}

 