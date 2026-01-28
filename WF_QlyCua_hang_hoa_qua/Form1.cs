using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WF_QlyCua_hang_hoa_qua
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int u = 1;
        int tong = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            int thanhtien = 0;
            thanhtien = Convert.ToInt32(textBox1.Text)*Convert.ToInt16(numericUpDown1.Value);
            tong += thanhtien;
            textBox2.Text = tong.ToString();
            dataGridView1.Rows.Add(u++, comboBox1.Text, textBox1.Text, numericUpDown1.Value, thanhtien.ToString());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            tong -= Convert.ToInt32(dataGridView1.CurrentRow.Cells[4].Value.ToString());
            dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);
            textBox2.Text = tong.ToString();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                textBox1.Text = "3000";
            }
            if (comboBox1.SelectedIndex == 1)
            {
                textBox1.Text = "12000";
            }
            if (comboBox1.SelectedIndex == 2)
            {
                textBox1.Text = "15000";
            }
            if (comboBox1.SelectedIndex == 3)
            {
                textBox1.Text = "30000";
            }
        }
    }
}
