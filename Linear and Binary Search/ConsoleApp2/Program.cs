// Linear Search




//using System;

//class Program
//{
//    static void Main()
//    {
//        int[] arr = { 1, 2, 3, 4, 5 };
//        int target = 6;
//        bool found = false;

//        int index = 0;
//        foreach (int value in arr)
//        {
//            if (value == target)
//            {
//                Console.WriteLine($"Element {target} found at index {index}");
//                found = true;
//                break;
//            }
//            index++;
//        }

//        if (!found)
//        {
//            Console.WriteLine("Element not Found");
//        }
//    }
//}


//Binary Search//

using System;

//class Program
//{
//    static void Main()
//    {
//        int[] array = { 10, 20, 30, 40, 50 };
//        int target = 30;
//        bool found = false;
//        int left = 0;
//        int right = array.Length - 1;

//        while (left <= right)
//        {
//            int mid = (left + right) / 2;
//            if (array[mid] == target)
//            {
//                Console.WriteLine($"Element {target} found at Index {mid}");
//                found = true;
//                break;
//            }
//            else if (array[mid] > target)
//            {
//                right = mid - 1;
//            }
//            else
//            {
//                left = mid + 1;
//            }
//        }
//        if (!found)
//        {
//            Console.WriteLine("Element not Found");
//        }

//    }
//}
