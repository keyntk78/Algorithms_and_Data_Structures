using System;
using System.Collections.Generic;
using System.Text;

namespace Lab.sort
{
    public class Labsort
    {
        public static void Run()
        {
            int[] nums = { 1, 2, 3, 4 };
            Console.WriteLine($"Original array: [{string.Join(", ", nums)}]");
            BubbleSort(nums);
            Console.WriteLine($"Sorted array: [{string.Join(", ", nums)}]");
        }

        public static void BubbleSort(int[] nums)
        {
            int n = nums.Length;
            // Duyệt qua tất cả các phần tử trong mảng
            for (int i = 0; i < nums.Length; i++)
            {
                // Biến swapped để kiểm tra xem có phần tử nào được hoán đổi trong lần lặp này hay không
                bool swapped = false;

                // Duyệt qua các phần tử chưa được sắp xếp
                // n - i - 1 vì sau mỗi lần lặp, phần tử lớn nhất sẽ được đưa về cuối mảng, nên không cần kiểm tra lại
                for (int j = 0; j < n - i - 1; j++)
                {
                    // Nếu phần tử hiện tại lớn hơn phần tử tiếp theo, hoán đổi chúng
                    if (nums[j] > nums[j + 1])
                    {
                        // Swap nums[j] and nums[j + 1]
                        int temp = nums[j];
                        nums[j] = nums[j + 1];
                        nums[j + 1] = temp;

                        // Đánh dấu swapped là true để cho biết rằng đã có phần tử được hoán đổi
                        swapped = true;
                    }
                }
                if (!swapped)
                {
                    break;
                }

                Console.WriteLine($"Sorted array: [{string.Join(", ", nums)}]");

            }
        }

        public static void InsertionSort(int[] nums)
        {
            int n = nums.Length;
            for (int i = 1; i < n; i++)
            {
                int key = nums[i];
                int j = i - 1;
                // Di chuyển các phần tử của nums[0..i-1], những phần tử lớn hơn key, sang một vị trí trước vị trí hiện tại
                while (j >= 0 && nums[j] > key)
                {
                    // Di chuyển phần tử nums[j] sang vị trí j + 1
                    nums[j + 1] = nums[j];
                    j--;
                }
                nums[j + 1] = key;
            }
        }

        public static void SelectionSort(int[] nums)
        {
            int n = nums.Length;
            for (int i = 0; i < n - 1; i++)
            {
                // Giả sử phần tử nhỏ nhất là phần tử đầu tiên của mảng chưa được sắp xếp
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    // Nếu tìm thấy phần tử nhỏ hơn, cập nhật minIndex
                    if (nums[j] < nums[minIndex])
                    {
                        minIndex = j;
                    }
                }
                // Hoán đổi phần tử nhỏ nhất với phần tử đầu tiên của mảng chưa được sắp xếp
                int temp = nums[minIndex];
                nums[minIndex] = nums[i];
                nums[i] = temp;
            }
        }

    }
}
