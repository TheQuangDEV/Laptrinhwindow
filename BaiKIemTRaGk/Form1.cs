using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaiKIemTRaGk
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void btnThem_Click(object sender, EventArgs e)
        {
            string gioitinh;
            if (radioButton1.Checked)
            {
                gioitinh = "Nam";
            }
            else
            {
                gioitinh = "Nữ";
            }
            dataGridView1.Rows.Add(txtMa.Text, txtName.Text,dateTimePicker1.Text,gioitinh,CBNoisinh.Text);
        }
        int id = -1;
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string gioitinh;
            if(e.RowIndex>=0)
            {
                id = e.RowIndex;
                if (dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString()=="Nam")
                {
                    radioButton1.Checked = true;
                }
                else
                {
                    radioButton2.Checked = true;
                }
            txtMa.Text= dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtName.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            dateTimePicker1.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            CBNoisinh.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
            }    
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (id >= 0)
            {
                string gioitinh;
                if (radioButton1.Checked)
                {
                    gioitinh = "Nam";
                }
                else
                {
                    gioitinh = "Nữ";
                }
                dataGridView1.Rows[id].Cells[0].Value = txtMa.Text;
                dataGridView1.Rows[id].Cells[1].Value = txtName.Text;
                dataGridView1.Rows[id].Cells[2].Value = dateTimePicker1.Text;
                dataGridView1.Rows[id].Cells[3].Value = gioitinh;
                dataGridView1.Rows[id].Cells[4].Value = CBNoisinh.Text;

            }
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            Form2 formLoc = new Form2();
            formLoc.Show();
        }
    }
}
