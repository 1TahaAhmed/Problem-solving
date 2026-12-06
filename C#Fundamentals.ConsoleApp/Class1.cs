namespace C_Fundamentals.ConsoleApp
{
    internal class Program1
    {
        static void Main(string[] args)
        {
        }
        public int[] GetConcatenation(int[] nums)
        {
            int[] ints = new int[nums.Length * 2];

            for(int i = 0; i < nums.Length; i++)
            {
                ints[i] = nums[i];

                ints[nums.Length + 1] = nums[i];
            }
            return ints;
        }
    }
}