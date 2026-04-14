using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Printing_Dates_Next
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int Num = 0;

            Console.WriteLine("Enter Number You Want forword : ");

            Num = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= Num; i++)
            {
                DateTime Result = DateTime.Now.AddDays(i);
                Console.WriteLine(Result.ToString("dd MMMM yyyy dddd"));
            }

        }
    }
}
