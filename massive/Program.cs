using System;

class Program
{
    static void Main()
    {
        Random rand = new Random();

        Console.WriteLine("ЗАДАНИЕ 1:");
        int[] arr1 = new int[10];

        for (int i = 0; i < arr1.Length; i++)
        {
            arr1[i] = rand.Next(7, 15);
        }

        Console.WriteLine("Исходный массив:");
        Console.WriteLine(string.Join(" ", arr1));

        for (int i = 0; i < arr1.Length; i++)
        {
            if (arr1[i] > 10)
            {
                arr1[i] = arr1[i] - 10;
            }
        }

        Console.WriteLine("Массив после изменений:");
        Console.WriteLine(string.Join(" ", arr1));
        Console.WriteLine();


        Console.WriteLine("ЗАДАНИЕ 2:");
        int size = 10;
        int[] arr2 = new int[size];
        int[] arr3 = new int[size];
        int[] arr4 = new int[size];

        for (int i = 0; i < size; i++)
        {
            arr2[i] = rand.Next(10, 31);
            arr3[i] = rand.Next(10, 31);
            arr4[i] = arr2[i] + arr3[i];
        }

        Console.WriteLine("Первый массив: ");
        Console.WriteLine(string.Join(" ", arr2));

        Console.WriteLine("Второй массив: ");
        Console.WriteLine(string.Join(" ", arr3));

        Console.WriteLine("Третий массив (суммы): ");
        Console.WriteLine(string.Join(" ", arr4));

        double average = 0;
        int min = arr4[0], max = arr4[0];

        for (int i = 0; i < size; i++)
        {
            average += arr4[i];
            if (arr4[i] < min) min = arr4[i];
            if (arr4[i] > max) max = arr4[i];
        }
        average /= size;

        Console.WriteLine($"Среднее арифметическое: {average:F2}");
        Console.WriteLine($"Минимальное значение: {min}");
        Console.WriteLine($"Максимальное значение: {max}");
        Console.WriteLine();


        Console.WriteLine("ЗАДАНИЕ 3:");
        int[] arr5 = new int[10];

        for (int i = 0; i < arr5.Length; i++)
        {
            arr5[i] = rand.Next(0, 51);
        }

        Console.WriteLine("Исходный массив:");
        Console.WriteLine(string.Join(" ", arr5));

        Array.Sort(arr5);
        Array.Reverse(arr5);

        Console.WriteLine("Отсортированный по убыванию:");
        Console.WriteLine(string.Join(" ", arr5));
    }
}