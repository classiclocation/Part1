using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 1, 7, 10, 14, 20, 21, 30 };

        Func<int[], int> count = array =>
        {
            int result = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] % 7 == 0)
                {
                    result++;
                }
            }

            return result;
        };

        Console.WriteLine("Count: " + count(numbers));
    }
}
