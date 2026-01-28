using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WF_VeXemPhim
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblTenPhim.Text = cboChonPhim.SelectedItem.ToString();
        }

       

        

        private void toolTip2_Popup(object sender, PopupEventArgs e)
        {

        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }

        private void toolTip3_Popup(object sender, PopupEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Button bt = (Button)sender;
            int tong = 0;
            if (bt.Text.Contains("A"))
            {
                bt.BackColor = Color.Green;
                if (bt.BackColor == Color.Green)
                {
                    tong += 25000;
                }
            }
            else if (bt.Text.Contains("B"))
            {
                tong += 30000;
            }else if (bt.Text.Contains("C"))
            {
                tong += 35000;
            }else if(bt.Text.Contains("D"))
            {
                tong += 40000;
            }else if ((bt.Text.Contains("E"))) {
                tong += 50000;
            }else if( bt.Text.Contains("F"))
            {
                tong += 45000;
            }
            lblThanhTien.Text = tong.ToString();
        }
    }
}
