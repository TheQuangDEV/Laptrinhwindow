using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace ConNguoi
{
    public class CANBO : CONNGUOI
    {
        private float hesoluong;
        private float thamnien;

        public float HeSoLuong
        {
            get { return this.hesoluong; }
            set { this.hesoluong = value; }
        }
        public float ThamNien
        {
            get { return this.thamnien; }
            set { this.thamnien = value; }
        }

        public CANBO(string hoten, int tuoi, string que, string gioitinh, float hesoluong, float thamnien) : base(hoten, tuoi, que, gioitinh)
        {
            this.hesoluong = hesoluong;
            this.thamnien= thamnien;
        }
        public CANBO():base()
        {
            this.hesoluong = 0;
            this.thamnien = 0;
        }

        public void NhapCB()
        {
            base.Nhap();
            Console.Write("Nhap he so luong: ");
            this.hesoluong = float.Parse(Console.ReadLine());
            Console.Write("Nhap tham nien cong tac: ");
            this.thamnien = float.Parse(Console.ReadLine());
        }
        public void XuatCB()
        {
            base.Xuat();
            Console.WriteLine("He so luong: " +this.hesoluong);
            Console.WriteLine("Tham nien cong tac: " + this.thamnien);
        }

        public float Tinhluong()
        {
            return this.hesoluong*1300+this.thamnien*100;
        }
    }
}
