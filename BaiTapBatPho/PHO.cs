using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class PHO
    {
        private float thit;
        private float banhPho;
        private float hanh;
        
        public PHO()
        {
            this.thit = 0;
            this.banhPho = 0;
            this.hanh = 0;
        }

        public PHO(float thit, float banhPho, float hanh)
        {
            this.thit = thit;
            this.banhPho = banhPho;
            this.hanh = hanh;
        }

        public float Thit
        {
            set { thit = value; }
            get { return thit; }
        }

        public float BanhPho
        {
            set { banhPho = value;}
            get { return banhPho; }
        }

        public float Hanh
        {
            set { hanh = value;}
            get { return hanh; }
        }

        public override string ToString()
        {
            return this.thit + "\t" + this.banhPho + "\t" + this.hanh;
        }

        public float TinhTien()
        {
            float TongTien = 0;
            TongTien = this.thit * 15000 + this.banhPho * 10000 + this.hanh * 2000;
            return TongTien;
        }
    }
}
