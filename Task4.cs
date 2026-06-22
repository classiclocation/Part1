using System;

class Program
{
    static void Main()
    {
        int[] numbers = { -5, 2, 0, 7, -3, 10 };

        Func<int[], int> count = array =>
        {
            int result = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] > 0)
                {
                    result++;
                }
            }

            return result;
        };

        Console.WriteLine("Count: " + count(numbers));
    }
}
