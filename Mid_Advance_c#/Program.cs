using Mid_Advance_c_;
using System;
namespace Mid_Advance_csharp
{ 
 class program
{
       static void Main(string[] args) {
            Console.WriteLine("array=1");
            Console.WriteLine("decision making array=2");
            string input = Console.ReadLine();
            int choice;
            if (int.TryParse(input,out choice)) {

                switch (choice)
                {
                    case 1:
                        Array.arr();
                        break;
                    case 2:
                        Decision_making_arr.arr();
                        break;
                    default:
                        Console.WriteLine("invalid input");
                        break;


                }
            }
            else
            {
                Console.WriteLine("program failed");
            }
            
        }


}
}