using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VDWF
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            while (lvDanhsach.SelectedItems.Count > 0)
            {
                lvDanhsach.Items.Remove(lvDanhsach.SelectedItems[0]);
            }

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            ListViewItem item = new ListViewItem(txtMa.Text);
            item.SubItems.Add(txtTk.Text);
            item.SubItems.Add(txtMatKhau.Text);
            lvDanhsach.Items.Add(item);

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if(lvDanhsach.Items.Count>0)
            {
                ListViewItem lv1 = lvDanhsach.SelectedItems[0];
                lv1.SubItems[0].Text = txtMa.Text;
                lv1.SubItems[1].Text = txtTk.Text;
                lv1.SubItems[2].Text = txtMatKhau.Text;

            }
        }

       

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

       
    }
}
