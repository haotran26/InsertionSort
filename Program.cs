using System;
using System.Diagnostics;
using System.Linq;
using System.Text;

class Program
{
    //  Thuật toán Insertion Sort
    static void InsertionSort(int[] arr)
    {
        int n = arr.Length;
        for (int i = 1; i < n; i++)
        {
            int key = arr[i];
            int j = i - 1;

            // Dịch chuyển phần tử lớn hơn key sang phải
            while (j >= 0 && arr[j] > key)
            {
                arr[j + 1] = arr[j];
                j--;
            }

            // Chèn key vào đúng vị trí
            arr[j + 1] = key;
        }
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        // Tạo mảng ngẫu nhiên (Average Case)
        Random rnd = new Random();
        int[] arr = Enumerable.Range(1, 10000)  // tạo mảng 1→10000
                              .OrderBy(x => rnd.Next()) // trộn ngẫu nhiên
                              .ToArray();

        Console.WriteLine("Một phần mảng trước khi sắp xếp:");
        Console.WriteLine(string.Join(", ", arr.Take(30)) + " ...");

        // Đo thời gian sắp xếp
        Stopwatch sw = Stopwatch.StartNew();
        InsertionSort(arr);
        sw.Stop();

        Console.WriteLine("\nMột phần mảng sau khi sắp xếp:");
        Console.WriteLine(string.Join(", ", arr.Take(30)) + " ...");

        Console.WriteLine($"\nThời gian thực hiện: {sw.ElapsedMilliseconds} ms");
    }
}
