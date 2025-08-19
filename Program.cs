namespace Assignment_7._2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] integers;
            if (args.Length > 0)
            {
                integers = new int[args.Length];
                for (int i = 0; i < integers.Length; i++)
                {
                    int.TryParse(args[i], out integers[i]);
                }
            }
            else
            {
                integers = [2, 11, 4, 12, 6, 13, 8, 14];
            }

            Print(integers);

            ShellSort(integers);

            Print(integers);
        }

        static void Print(int[] arr)
        {
            Console.Write("[ ");
            foreach (var item in arr)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine("]");
        }

        static void ShellSort(int[] arr)
        {
            int n = arr.Length;
            int interval = 2;

            for (int gap = n / interval; gap > 0; gap /= interval)
            {
                for (int i = 0; i < n - gap; i++)
                {
                    for (int j = i + gap; j - gap >= 0 && arr[j] < arr[j - gap]; j -= gap)
                    {
                        (arr[j], arr[j - gap]) = (arr[j - gap], arr[j]);
                    }
                }
            }
        }
    }
}
