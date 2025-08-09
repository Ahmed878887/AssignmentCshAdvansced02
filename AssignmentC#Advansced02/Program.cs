namespace AssignmentC_Advansced02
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
        #region Q2
        // Q2: create a generic Range<T> class that represents a range of values from a minimum value to a maximum value. The range should support basic operations such as checking if a value is within the range and determining the length of the range.
       // Requirements:






           
        }

}
    }
}
