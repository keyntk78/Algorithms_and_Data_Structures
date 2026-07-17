using System;
using System.Collections.Generic;
using System.Text;

namespace Lab.leedcode.array_hashing.l_238_Product_of_Array_Except_Self
{
    public class Solution_Product_of_Array_Except_Self
    {
        public static void Run()
        {
            int[] nums = { 1, 2, 3, 4 };
            int[] result = ProductExceptSelf(nums);
            Console.WriteLine($"[{string.Join(", ", result)}]"); // Output: [24, 12, 8, 6]
        }

        public static int[] ProductExceptSelf(int[] nums)
        {
            if (nums == null || nums.Length == 0)
            {
                return Array.Empty<int>();
            }

            int n = nums.Length;

            int[] prefixs = new int[n];
            int[] suffixs = new int[n];
            int[] result = new int[n];

            // Tích các phần tử bên trái
            prefixs[0] = 1;

            for (int i = 1; i < n; i++)
            {
                prefixs[i] = prefixs[i - 1] * nums[i - 1];
            }

            // Tích các phần tử bên phải
            suffixs[n - 1] = 1;

            for (int i = n - 2; i >= 0; i--)
            {
                suffixs[i] = suffixs[i + 1] * nums[i + 1];
            }

            // Tích bên trái × tích bên phải
            for (int i = 0; i < n; i++)
            {
                result[i] = prefixs[i] * suffixs[i];
            }

            return result;

        }
    }
}
