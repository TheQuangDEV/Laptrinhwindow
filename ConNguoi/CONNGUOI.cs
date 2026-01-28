using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConNguoi
{
    public class CONNGUOI
    {
        private string hoten;
        private int tuoi;
        private string que;
        private string gioitinh;

        public CONNGUOI() 
        {
            this.hoten = string.Empty;
            this.tuoi = 0;
            this.que = string.Empty;
            this.gioitinh = string.Empty;
        }

        public CONNGUOI( string hoten, int tuoi, string que, string gioitinh )
        {
            this.hoten = hoten;
            this.tuoi = tuoi;
            this.que = que;
            this.gioitinh=gioitinh;
        }

        public string Hoten
        {
            get { return this.hoten; }
            set { this.hoten = value; }
        }
        public int Tuoi
        {
            get { return this.tuoi; }
            set { this.tuoi = value; }
        }
        public string Que
        {
            get { return this.que; }
            set { this.que = value; }
        }
        public string Gioitinh
        {
            get { return this.gioitinh; }
            set { this.gioitinh = value;  }
        }
        public void Nhap()
        {
            Console.Write("Nhap ten: ");
            this.hoten = Console.ReadLine();
            Console.Write("Nhap tuoi: ");
            this.tuoi = int.Parse(Console.ReadLine());
            Console.Write("Nhap que quan: ");
            this.que = Console.ReadLine();
            Console.Write("Nhap gioi tinh: ");
            this.gioitinh = Console.ReadLine();
        }
        public void Xuat()
        {
            Console.WriteLine("Ten la: " + this.hoten);
            Console.WriteLine("Tuoi: " + this.tuoi);
            Console.WriteLine("Que quan: " + this.que);
            Console.WriteLine("Gioi tinh: " + this.gioitinh);
        }
    }
}
