using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Printing_dates_Privious
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int Day = 0;

            Console.WriteLine("Enter Number You want to get back : ");
            Day = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Privious Dates is : ");

            for (int i = 1; i <= Day; i++)
            {
                DateTime Dates = DateTime.Now.AddDays(-i);

                Console.WriteLine(Dates.ToString("dd MMMM yyyy"));
            }
        }
    }
}
