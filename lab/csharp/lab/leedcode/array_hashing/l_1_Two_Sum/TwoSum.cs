using System;
using System.Collections.Generic;
using System.Text;

namespace Lab.leedcode.array_hashing.l_1_Two_Sum
{
    public class TwoSumSolution
    {
        public static void Run()
        {
            int[] nums = { 2, 7, 11, 15 };
            int target = 9;
            int[] result = TwoSum(nums, target);
            Console.WriteLine($"[{result[0]}, {result[1]}]"); // Output: [0, 1]
        }

        public static int[] TwoSumHint1(int[] nums, int target)
        {
            for (int i = 0; i < nums.Length; i++)
            {
                for (int j = i + 1; j < nums.Length; j++)
                {
                    if (nums[i] + nums[j] == target)
                    {
                        return new int[] { i, j };
                    }
                }
            }

            return new int[] { -1, -1 };
        }

        public static int[] TwoSum(int[] nums, int target)
        {
            Dictionary<int, int> hashMap = new Dictionary<int, int>();

            for (int i = 0; i < nums.Length; i++)
            {
                int complement = target - nums[i];

                if (hashMap.ContainsKey(complement))
                {
                    return new int[] { hashMap[complement], i };
                }

                hashMap[nums[i]] = i;
            }

            return new int[] { -1, -1 };
        }
    }
}
