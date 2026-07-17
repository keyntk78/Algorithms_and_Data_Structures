using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Lab.leedcode.array_hashing.l_347_Top_K_Frequent_Elements
{
    public class Solution_Top_K_Frequent_Elements
    {
        public static void Run()
        {
            int[] nums = { 1, 1, 1, 2, 2, 3 };
            int k = 2;
            int[] result = TopKFrequent(nums, k);
            Console.WriteLine($"[{string.Join(", ", result)}]");
        }

        public static int[] TopKFrequent(int[] nums, int k)
        {
            // Tạo một hashmap để lưu trữ tần suất xuất hiện của từng phần tử trong mảng nums
            Dictionary<int, int> frequencyMap = new Dictionary<int, int>();

            // Đếm tần suất xuất hiện của từng phần tử trong mảng nums
            foreach (int num in nums)
            {
                if (!frequencyMap.ContainsKey(num))
                {
                    frequencyMap[num] = 0;
                }
                frequencyMap[num]++;
            }
            // Sắp xếp các phần tử theo tần suất giảm dần và lấy k phần tử đầu tiên
            var sorted = frequencyMap.OrderByDescending(x => x.Value).Take(k);
            return sorted.Select(x => x.Key).ToArray();
        }
    }
}
