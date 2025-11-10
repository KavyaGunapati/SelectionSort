class SelectionSort
{
    static void Selectionsort(int[] arr)
    {
        int n = arr.Length;
        for(int i = 0; i < n - 1; i++)
        {
            int minIndex = i;
            for (int j = i + 1; j < n; j++)
            {
                if (arr[j] < arr[minIndex])
                {
                    minIndex = j;
                }
            }
            if (arr[i] > arr[minIndex])
            {
                int temp = arr[i];
                arr[i] = arr[minIndex];
                arr[minIndex] = temp;
            }
        }
    
    }
    static void Main(string[] args)
    {
        Console.WriteLine("Enter no of elements:");
        int n = int.Parse(Console.ReadLine());
        int[] arr = new int[n];
        for (int i = 0; i < n; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
        }
        Console.WriteLine("Array before sorting:");
        foreach (int a in arr)
        {
            Console.Write(a + " ");
        }
        Selectionsort(arr);
        Console.WriteLine("Array After sorting:");
        foreach(int a in arr)
        {
            Console.Write(a + " ");
        }
    }
}

