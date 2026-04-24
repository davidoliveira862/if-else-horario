using System;
using System.Globalization;

namespace uri
{
    class Pronpt
    {
        static void Main(string[] args)
        {



            Console.WriteLine("Qual é a hora?");

            double n = double.Parse(Console.ReadLine());

            if (n >= 0 && n < 12)
            {
                Console.WriteLine("Bom dia");
            }
            else if (n >= 12 && n < 18)
            {
                Console.WriteLine("Boa tarde");
            }
            else if (n >= 18 && n <= 23)
            {
                Console.WriteLine("Boa noite");
            }

        Console.ReadLine();





        }
    }
}