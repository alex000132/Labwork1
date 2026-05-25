using System.Diagnostics;

void SelectionSort(int[] array)
{
    for (int i = 0; i < array.Length - 1; i++)
    {
        int minIndex = i;
        for (int j = i + 1; j < array.Length; j++)
        {
            if (array[j] < array[minIndex])
            {
                minIndex = j;
            }
        }
        if (minIndex != i)
        {
            (array[i], array[minIndex]) = (array[minIndex], array[i]);
        }
        Debug.WriteLine($"Проход {i + 1}: {string.Join("\t", array)}");
    }
    Debug.WriteLine("\n");
}
void BubbleSort(int[] array)
{
    for (int i = 1; i < array.Length; i++)
    {
        for (int j = array.Length - 1; j<=i; j--)
        {
            if(array[j] > array[j+1])
            {
                int temp=array[j];
                array[j]=array[j+1];
                array[j+1]=temp;
            }
        }
        Debug.WriteLine($"Проход {i + 1}: {string.Join("\t", array)}");
    }
}

int[] arr1 = [7, 0, -4, 3, 1, -2, 5];
int[] arr2 = [1, 2, 4, 6, 8];
int[] arr3 = [9, 7, 4, 3, 2, 1];
int[] arr4 = [9, 1, 3, 5, 7, 8];
int[] arr5 = [2, 3, 4, 5, 6, 7, 8, 9, 1];

//SelectionSort(arr1);
//SelectionSort(arr2);
//SelectionSort(arr3);
//SelectionSort(arr4);
//SelectionSort(arr5);

BubbleSort(arr1);

