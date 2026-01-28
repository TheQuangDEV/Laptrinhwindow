using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT02.B2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] thang31 = {1, 3, 5, 7, 8, 10, 12 };
            int[] thang30 = { 4, 6, 9, 11 };
            int ngay, thang, nam;
            Console.Write("Nhap ngay: ");
            ngay = int .Parse(Console.ReadLine());
            Console.Write("Nhap thang: ");
            thang = int .Parse(Console.ReadLine());
            Console.Write("Nhap nam: ");
            nam = int .Parse(Console.ReadLine());
            for (int i = 0; i < thang31.Length; i++)
            {
                if((ngay>=1 && ngay <=31) && (thang == thang31[i]))
                {
                    Console.WriteLine("Ngay {0}/{1}/{2} la ngay hop le", ngay, thang, nam);
                }
                else
                {
                    Console.WriteLine("Ngay {0}/{1}/{2} la ngay khong hop le", ngay, thang, nam);
                    break;
                }
            }
            Console.ReadKey();
        }
    }
}
