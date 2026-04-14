using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chk_Privious_Dates
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int Num = 0;
            Console.WriteLine("Enter Number You Want to get back this date : ");
            Num = Convert.ToInt32(Console.ReadLine());

            DateTime Date = DateTime.Now.AddDays(-Num);

            Console.WriteLine("The date is:" + Date.ToString("dd MMMM yyyy"));

        }
    }
}
