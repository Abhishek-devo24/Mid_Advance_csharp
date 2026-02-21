using System;


namespace Mid_Advance_c_
{
    internal class Decision_making_arr
    {
        public static void arr()
        {
            int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            int sum=0;

            Console.WriteLine("#validation on flow ::if arr contain 1 wich is start from position 0 then our program run");
            Console.WriteLine("arry");
            foreach (int item in arr)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("in program we add all the element of arr if our validation pass");
            if (arr[0]>=1)
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    sum = sum + arr[i];

                }
                Console.WriteLine($"sum of arr={sum}");
            }
            else
            {
                Console.Write(sum);


            }
        }
    }
}
