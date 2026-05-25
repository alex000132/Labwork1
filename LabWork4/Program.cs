using System.Diagnostics;

int CoinChange(int sum, int[] coins)
{
    Array.Sort(coins);
    Array.Reverse(coins);
    if (sum <= 0)
    {
        Debug.WriteLine("Ошибка");
        return -1;
    }

    foreach (int coin in coins)
    {
        while (sum >= coin)
        {
            Debug.Write(coin + " ");
            sum -= coin;
        }
    }
    return 1;
}

void LocalMax(int[] array)
{
    for (int i = 0; i < array.Length; i++)
    {
        if (i==0|| array[i] > array[i - 1] && i==array.Length-1|| array[i] > array[i + 1])
            Debug.WriteLine(array[i]);
        break;
    }
}

CoinChange(6, [10, 5, 2, 1]);
Debug.WriteLine(" ");
CoinChange(6, [4, 3, 1]);
Debug.WriteLine(" ");
CoinChange(9, [10, 5, 2, 1]);
Debug.WriteLine(" ");
CoinChange(-9, [10, 5, 2, 1]);
Debug.WriteLine(" ");
CoinChange(0, [10, 5, 2, 1]);
Debug.WriteLine(" ");
CoinChange(1, [10, 5, 2, 1]);
Debug.WriteLine(" ");

//LocalMax([1, 3, 7, 5, 8]);
//Debug.WriteLine(" ");