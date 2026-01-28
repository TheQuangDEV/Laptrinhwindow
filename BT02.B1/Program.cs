using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT02.B1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b;
            char tt;
            bool test = true;
            char rl;
            int test1 = 0;
            while (test)
            {
                Console.WriteLine("**Tro choi tinh nhanh**");
                Console.WriteLine("**  +: tinh phep cong**");
                Console.WriteLine("**  -: tinh phep tru **");
                Console.WriteLine("**  *: tinh phep nhan**");
                Console.WriteLine("**  /: tinh phep chia**");
                Console.WriteLine("***********************");
                Console.WriteLine("nhap 2 so va toan tu:");
                Console.Write("a = ");
                a = int.Parse(Console.ReadLine());
                Console.Write("b = ");
                b = int.Parse(Console.ReadLine());
                Console.Write("tt = ");
                tt = char.Parse(Console.ReadLine());
                if (tt == '+')
                {
                    Console.Write("a + b = " + (a + b));
                    Console.WriteLine();

                    test1 = 1;

                }
                if (tt == '-')
                {
                    Console.Write("a - b = " + (a - b));
                    Console.WriteLine();

                    test1 = 1;

                }
                if (tt == '*')
                {
                    Console.Write("a * b = " + (a * b));
                    Console.WriteLine();
                    test1 = 1;
                }
                if (tt == '/')
                {
                    Console.Write("a / b = " + (a / b));
                    Console.WriteLine();
                    test1 = 1;
                }
                if (test1 == 1)
                {
                    Console.WriteLine("ban co muon lam nua khong? y/n");
                    rl = char.Parse(Console.ReadLine());
                    if (rl == 'y')
                    {
                        test = true;
                    }
                    else
                    {
                        test = false;
                    }
                }
            }
            Console.ReadKey();  
        }
    }
}
