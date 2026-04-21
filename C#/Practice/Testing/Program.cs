using System;
using System.Reflection.Metadata;

namespace Testing
{
    class Program
    {

        static void Main(string[] args)
        {
            //************************************************* Power of 2
            //First();
            //************************************************* Sum of 2
            Second();
        }
        public static void First()
        {
            Console.Write("Input: ");
            string? input = Console.ReadLine();
            int num = Convert.ToInt32(input);
            bool result = isPowerOfTwo(num);
            if (result)
            {
                Console.WriteLine("""
                Ouput: {0}
                """, result);
                return;
            }
            Console.WriteLine("Output: " + result);
        }
        public static bool isPowerOfTwo(int n)
        {
            return n > 0 && (n & (n - 1)) == 0;
        }
        public static void Second()
        {
            int[] num = [2, 7, 11, 15];
            int target = 9;
            int[] ans = TwoSum(num, target);
            Console.WriteLine(ans);
        }
        public static int[] TwoSum(int[] nums, int target)
        {
            foreach (int num in nums)
            {
                if (target == (nums[0] + num))
                {
                    int[] ans = new int[2];
                    ans[0] = 0;
                    ans[1] = 1;
                    return [];
                }
            }
            return [0];
        }
    }
}