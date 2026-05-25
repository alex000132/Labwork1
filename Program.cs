using System.Diagnostics;

int LinearSearch(int[] array, int target)
{
    for (int i = 0; i < array.Length; i++)
    {
        if (array[i] == target)
        {
            return i;
        }
    }
    return -1;
}

int BinarySearch(int[] array, int target)
{
    int left = 0, right = array.Length - 1;
    while (left <= right)
    {
        int middle = left + (right - left) / 2;
        if (array[middle] == target)
            return middle;

        if (array[middle] < target)
            left = middle + 1;
        else
            right = middle - 1;
    }
    return -1;
}

int[] numbers = [97, 45, 32, 23, 83, 23, 15];
Debug.Assert(LinearSearch(numbers, 97) == 0);
Debug.Assert(LinearSearch(numbers, 15) == 6);
Debug.Assert(LinearSearch(numbers, 23) == 3);
Debug.Assert(LinearSearch(numbers, 66) == -1);
Console.WriteLine(LinearSearch(numbers, 45));

Array.Sort(numbers);
Debug.Assert(BinarySearch(numbers, 97) == 6);
Debug.Assert(BinarySearch(numbers, 15) == 0);
Debug.Assert(BinarySearch(numbers, 23) == 1);
Debug.Assert(BinarySearch(numbers, 66) == -1);
Console.WriteLine(BinarySearch(numbers, 45));

