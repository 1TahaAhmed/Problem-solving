using System.Text;
using static C_Fundamentals.ConsoleApp.Program1;

namespace C_Fundamentals.ConsoleApp
{
    internal class Program1
    {
        static void Main(string[] args)
        {
            Console.WriteLine(string.Join(", ", ReplaceElements(new int[]{ 17, 18, 5, 4, 6, 1 })));
        }
        public static int[] ReplaceElements(int[] arr)
        {
            var MyList = new List<int>();

            int current = 0;

            for (int i = 0; i < arr.Length; i++) 
            {
                for(int j = i + 1; j < arr.Length; j++)
                {
                    if(arr[j] > current)
                    {
                        current = arr[j];
                    }
                }
                MyList.Add(current);
                current = 0;
            }
            return MyList.ToArray();
        }
    }
}
