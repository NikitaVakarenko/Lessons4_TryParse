using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lessons4_TryParse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string strNumber = "1234";
            int a = int.Parse(strNumber); // This will throw an exception if strNumber is not a valid integer
            Console.WriteLine(a);

            string strNumber2 = "1.2";
            NumberFormatInfo nfi = new NumberFormatInfo();
            nfi.NumberDecimalSeparator = ".";
            double b = double.Parse(strNumber2,nfi);
            Console.WriteLine(b);

            string userAge = Console.ReadLine();
            if (int.TryParse(userAge, out int age) && age >= 21)
            {
                Console.WriteLine($"User age is {age}");
            }
            else
            {
                Console.WriteLine("Invalid age input");
            }
            Console.ReadKey();
        }
    }
}
