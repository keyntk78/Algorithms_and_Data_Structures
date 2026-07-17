namespace Lab.leedcode.array_hashing.l_217_Contains_Duplicate

{
    public class lab_217_contains_duplicate
    {
        public static void Run()
        {
            int[] nums = { 1, 2, 3, 1 };
            bool result = ContainsDuplicateHin2(nums);
            Console.WriteLine(result); // Output: true
        }

        public static bool ContainsDuplicateHin1(int[] nums)
        {
            for (int i = 0; i < nums.Length; i++)
            {
                for (int j = i + 1; j < nums.Length; j++)
                {
                    if (nums[i] == nums[j])
                    {
                        return true;
                    }
                }
            }
            return false;
        }

         public static bool ContainsDuplicateHin2(int[] nums)
        {
           nums.Sort();
            for (int i = 1; i < nums.Length; i++)
            {
                if (nums[i] == nums[i - 1])
                {
                    return true;
                }
            }
            return false;
        }

        public static bool ContainsDuplicate(int[] nums)
        {
          HashSet<int> seen = new HashSet<int>();
            foreach (int num in nums)
            {
                if (seen.Contains(num))
                {
                    return true;
                }
                seen.Add(num);
            }
            return false;
        }
    }
}
