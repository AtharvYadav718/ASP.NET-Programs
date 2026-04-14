using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculate_YDHM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter date (dd/MM/yyyy HH:mm):");
            String input = Console.ReadLine();

            DateTime Result = DateTime.ParseExact(input, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

            DateTime now = DateTime.Now;

            TimeSpan diff = now - Result;


            Console.WriteLine("Total Days : " + diff.Days);
            Console.WriteLine("Total Hourse : " + diff.TotalHours);

            Console.ReadLine();
        }
    }
}
