using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course23_SelectionSort
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Initial array
            int[] arr = { 64, 34, 25, 12, 22, 11, 90 };

            Console.WriteLine("\nOriginal Array");
            foreach (int i in arr)
            {
                Console.Write(i + " ");
            }

            // Sort array in ascending order
            SelectionSortAsc(arr);

            Console.WriteLine("\n\nSorted Array Asc");
            foreach (int i in arr)
            {
                Console.Write(i + " ");
            }

            // Sort array in descending order
            SelectionSortDesc(arr);

            Console.WriteLine("\n\nSorted Array Desc");
            foreach (int i in arr)
            {
                Console.Write(i + " ");
            }

            Console.ReadKey();
        }

        // Selection Sort - Ascending Order
        public static void SelectionSortAsc(int[] arr)
        {
            // Loop through the array
            for (int i = 0; i < arr.Length - 1; i++)
            {
                // Assume current index has the minimum value
                int MinIndex = i;

                // Find the minimum element in the remaining array
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[MinIndex])
                        MinIndex = j;
                }

                // Swap the found minimum with the current element
                (arr[MinIndex], arr[i]) = (arr[i], arr[MinIndex]);
            }
        }

        // Selection Sort - Descending Order
        public static void SelectionSortDesc(int[] arr)
        {
            // Loop through the array
            for (int i = 0; i < arr.Length - 1; i++)
            {
                // Assume current index has the maximum value
                int MaxIndex = i;

                // Find the maximum element in the remaining array
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] > arr[MaxIndex])
                    {
                        MaxIndex = j;
                    }
                }

                // Swap the found maximum with the current element
                (arr[i], arr[MaxIndex]) = (arr[MaxIndex], arr[i]);
            }
        }
    }
}
