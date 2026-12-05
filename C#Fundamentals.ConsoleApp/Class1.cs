using System.Text;
using static C_Fundamentals.ConsoleApp.Program1;

namespace C_Fundamentals.ConsoleApp
{
    internal class Program1
    {
        static void Main(string[] args)
        {
            int[] nums = { 1, 1, 0, 1, 1, 1 };
            Program1 program = new Program1();
            int result = program.FindMaxConsecutiveOnes(nums);
            Console.WriteLine(result);
        }
        public int FindMaxConsecutiveOnes(int[] nums)
        {
            int maxCount = 1;
            int current = 0;

            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[current] == nums[maxCount])
                {
                    maxCount++;
                }
                current++;
            }
            return maxCount;
        }
    }
}
