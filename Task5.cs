using System;

class Program
{
    static void Main()
    {
        int[] numbers = { -5, 2, -3, -5, 7, -8, -3 };

        Action<int[]> show = array =>
        {
            for (int i = 0; i < array.Length; i++)
            {
                bool unique = true;

                for (int j = 0; j < i; j++)
                {
                    if (array[i] == array[j])
                    {
                        unique = false;
                    }
                }

                if (array[i] < 0 && unique)
                {
                    Console.Write(array[i] + " ");
                }
            }
        };

        Console.Write("Unique negative: ");
        show(numbers);
    }
}
