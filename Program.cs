using System;

static int[] productExceptSelf(int[] arr)
{
    int n = arr.Length;
    int[] prefProduct = new int[n];
    int[] suffProduct = new int[n];
    int[] res = new int[n];

 //  Loop 
    prefProduct[0] = 1;
    for (int i = 1; i < n; i++)
        prefProduct[i] = arr[i - 1] * prefProduct[i - 1];
    //pref product = [1, 1, 2, 6]



    // Seperate Loop
    suffProduct[n - 1] = 1;
    for (int j = n - 2; j >= 0; j--)
        suffProduct[j] = arr[j + 1] * suffProduct[j + 1];
    // suff product = [24, 12, 4, 1]
    




    //Final Loop
    // prefProduct[] and suffProduct[]
    for (int i = 0; i < n; i++)
        res[i] = prefProduct[i] * suffProduct[i];
    //res = [24, 12, 8, 6]
    return res;
}



    int[] arr = { 1, 2, 3, 4};
Console.WriteLine($"{arr.Length}");
    int[] res = productExceptSelf(arr);

    Console.WriteLine(string.Join(" ", res));
