using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PHO[] Pho = new PHO[5];

            for (int i = 0; i < Pho.Length; i++)
            {
                Console.WriteLine("Nhap du lieu cho bat pho thu {0}: ", (i+1));
                Pho[i] = new PHO();
                Console.Write("Luong thit = ");
                Pho[i].Thit = float.Parse(Console.ReadLine());
                Console.Write("Luong banh pho = ");
                Pho[i].BanhPho = float.Parse(Console.ReadLine());
                Console.Write("Luong hanh = ");
                Pho[i].Hanh = float.Parse(Console.ReadLine());
            }
            Console.WriteLine("Thong tin 10 bat pho vua nhap la: ");
            Console.WriteLine("STT" + "\t" + "Thit" + "\t" + "banhPho" + "\t" + "hanh" + "\t" + "thanhtien");
            for ( int i = 0;i<Pho.Length;i++)
            {
                Console.WriteLine("{0}"+ "\t" + Pho[i].ToString() + "\t" + Pho[i].TinhTien(),(i+1));
            }

            float min = Pho[0].TinhTien();
            int index = 0;
            for (int i = 1; i<Pho.Length; i++)
            {
                if (Pho[i].TinhTien() < min)
                {
                    min = Pho[i].TinhTien();
                    index = i;
                }
                
            }
            Console.WriteLine("Bat pho thu {0} co gia thap nhat la {1}", index + 1, min);

            float max = Pho[0].TinhTien();
            int index_max = 0;
            for (int i = 1; i < Pho.Length; i++)
            {
                if (Pho[i].TinhTien() > max)
                {
                    max = Pho[i].TinhTien();
                    index_max = i;
                }
            }
            Console.WriteLine("Bat pho thu {0} co gia cao nhat la {1}", index_max + 1, max);
            Console.ReadKey();
        }
    }
}
