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
            //if (arr.Length == 1)
            //{
            //    return new int[]{-1};
            //}

            //var MyList = new List<int>();

            //int current = 0;

            //for (int i = 0; i < arr.Length; i++) 
            //{
            //    for(int j = i + 1; j < arr.Length; j++)
            //    {
            //        if (arr[j] > current)
            //        {
            //            current = arr[j];
            //        }
            //    }
            //    MyList.Add(current);
            //    current = 0;

            //    if (MyList[MyList.Count - 1] == 0)
            //    {
            //        MyList[MyList.Count - 1] = -1;
            //    }
            //}
            //return MyList.ToArray();

            int globalLargest = arr[arr.Length - 1];

            for(int i = arr.Length - 2; i >= 0; i--)
            {
                int temp = globalLargest;

                if(arr[i] > globalLargest)
                {
                    globalLargest = arr[i];
                }

                arr[i] = temp;
            }
            arr[arr.Length - 1] = -1;
            return arr;
        }
    }
}