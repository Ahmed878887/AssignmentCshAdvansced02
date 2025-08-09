using System;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 
            // Q1: The Bubble Sort algorithm has a time complexity of O(n^2) in its worst and average cases, which makes it inefficient for large datasets. How we can optimize the Bubble Sort algorithm 
            // And implement the code of this optimized bubble sort algorithm

               public static void OptimizedBubbleSort<T>(T[] array) where T : IComparable<T>
        {
            int n = array.Length;
            bool swapped;

            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;

                // The last i elements are already sorted
                for (int j = 0; j < n - i - 1; j++)
                {
                    // Compare adjacent elements
                    if (array[j].CompareTo(array[j + 1]) > 0)
                    {
                        // Swap if they are in wrong order
                        (array[j], array[j + 1]) = (array[j + 1], array[j]);
                        swapped = true;
                    }
                }

                // If no swaps occurred, array is sorted
                if (!swapped) break;
            }
        }
        #endregion
        #region Part2
        //  create a generic Range<T> class that represents a range of values from a minimum value to a maximum value.The range should support
        //  basic operations such as checking if a value is within the range and determining the length of the range.
        //Requirements
        //

        class Program
        {
            static void Main()
            {
                // Using the generic Range<T> with integers
                var intRange = new Range<int>(5, 10);
                Console.WriteLine($"Range: {intRange}");
                Console.WriteLine($"Is 7 in range? {intRange.IsInRange(7)}");  // True
                Console.WriteLine($"Is 12 in range? {intRange.IsInRange(12)}"); // False
                Console.WriteLine($"Length: {intRange.Length()}"); // 5

                // Using with doubles
                var doubleRange = new Range<double>(1.5, 3.5);
                Console.WriteLine($"\nRange: {doubleRange}");
                Console.WriteLine($"Is 2.0 in range? {doubleRange.IsInRange(2.0)}"); // True
                Console.WriteLine($"Length: {doubleRange.Length()}"); // 2.0

                // Using with DateTime
                var today = DateTime.Today;
                var nextWeek = today.AddDays(7);
                var dateRange = new Range<DateTime>(today, nextWeek);
                Console.WriteLine($"\nRange: {dateRange}");
                Console.WriteLine($"Is tomorrow in range? {dateRange.IsInRange(today.AddDays(1))}"); // True
                Console.WriteLine($"Length: {dateRange.Length()}"); // TimeSpan of 7 days

                // Using the numeric-only version
                var numericRange = new NumericRange<decimal>(10.5m, 20.5m);
                Console.WriteLine($"\nNumeric Range: {numericRange}");
                Console.WriteLine($"Length: {numericRange.Length()}"); // 10.0
            }
        }
        #endregion



    }


}   


