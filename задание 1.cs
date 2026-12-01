using System;

class Program
{
    static void Main()
    {
        int[] original = { 9, 3, 7, 1, 8, 2, 5, 10, 4, 6 };

        Console.WriteLine("Исходный массив:  " + string.Join(", ", original));

        // Bubble sort — сортируем копию, чтобы исходник не менялся
        int[] bubbleResult = BubbleSort((int[])original.Clone());
        Console.WriteLine("Bubble sort:      " + string.Join(", ", bubbleResult));

        int[] mergeResult = MergeSort((int[])original.Clone());
        Console.WriteLine("Merge sort:       " + string.Join(", ", mergeResult));

        int[] quickResult = QuickSort((int[])original.Clone());
        Console.WriteLine("Quick sort:       " + string.Join(", ", quickResult));
    }

    // ==================== 1. Bubble sort ====================
    // Многократно проходим по массиву и меняем местами соседние
    // элементы, если они стоят не по порядку. Крупные элементы
    // "всплывают" в конец.
    static int[] BubbleSort(int[] arr)
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            bool swapped = false; // если за проход не было обменов — массив уже отсортирован

            for (int j = 0; j < arr.Length - 1 - i; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]); // swap
                    swapped = true;
                }
            }

            if (!swapped) break;
        }
        return arr;
    }

    // ==================== 2. Merge sort ====================
    // Делим массив пополам рекурсивно, пока не останутся куски
    // из одного элемента, затем сливаем (merge) два отсортированных
    // куска в один.
    static int[] MergeSort(int[] arr)
    {
        if (arr.Length <= 1) return arr;

        int mid = arr.Length / 2;
        int[] left = new int[mid];
        int[] right = new int[arr.Length - mid];

        Array.Copy(arr, 0, left, 0, mid);
        Array.Copy(arr, mid, right, 0, arr.Length - mid);

        return Merge(MergeSort(left), MergeSort(right));
    }

    static int[] Merge(int[] left, int[] right)
    {
        int[] result = new int[left.Length + right.Length];
        int i = 0, j = 0, k = 0;

        while (i < left.Length && j < right.Length)
        {
            if (left[i] <= right[j])
                result[k++] = left[i++];
            else
                result[k++] = right[j++];
        }

        // Дописываем остатки (один из массивов уже пуст)
        while (i < left.Length) result[k++] = left[i++];
        while (j < right.Length) result[k++] = right[j++];

        return result;
    }

    // ==================== 3. Quick sort ====================
    // Выбираем опорный элемент (pivot), расставляем меньшие слева,
    // большие справа, затем рекурсивно сортируем обе части.
    static int[] QuickSort(int[] arr) => QuickSort(arr, 0, arr.Length - 1);

    static int[] QuickSort(int[] arr, int low, int high)
    {
        if (low < high)
        {
            int pivotIndex = Partition(arr, low, high);
            QuickSort(arr, low, pivotIndex - 1);   // левая часть
            QuickSort(arr, pivotIndex + 1, high);  // правая часть
        }
        return arr;
    }

    static int Partition(int[] arr, int low, int high)
    {
        int pivot = arr[high]; // опорный — последний элемент
        int i = low - 1;

        for (int j = low; j < high; j++)
        {
            if (arr[j] <= pivot)
            {
                i++;
                (arr[i], arr[j]) = (arr[j], arr[i]);
            }
        }

        (arr[i + 1], arr[high]) = (arr[high], arr[i + 1]);
        return i + 1;
    }
}
