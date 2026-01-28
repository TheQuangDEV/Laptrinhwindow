using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QlyDiemThi1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtLanthi1_TextChanged(object sender, EventArgs e)
        {
            float diemthi = 0;
            if (float.TryParse(txtLanthi1.Text, out diemthi) == false && txtLanthi1.Text != "")
            {
                MessageBox.Show("Nhap sai dinh dang!");
            } 
            if (diemthi < 0 || diemthi > 10)
            {
                MessageBox.Show("Nhap sai dinh dang!");
            }
        }

        private void cbMMH_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbMMH.SelectedIndex == 0)
            {
                txtTMH.Text = "Toan";
            }
            if (cbMMH.SelectedIndex == 1)
            {
                txtTMH.Text = "Van";
            }
            if (cbMMH.SelectedIndex == 2)
            {
                txtTMH.Text = "Anh";
            }
            if (cbMMH.SelectedIndex == 3)
            {
                txtTMH.Text = "C#";
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(txtMSV.Text, txtTenSV.Text, cbMMH.Text, txtTMH.Text, "1", txtLanthi1.Text);
            txtMSV.ResetText();
            txtTenSV.ResetText();
            cbMMH.ResetText();
            txtTMH.ResetText();
            txtLanthi1.ResetText();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtMSV.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txtTenSV.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            cbMMH.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txtTMH.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            txtLanthi1.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows[0].Cells[0].Value =txtMSV.Text;
            dataGridView1.Rows[0].Cells[1].Value=txtTenSV.Text;
            dataGridView1.Rows[0].Cells[2].Value= cbMMH.Text;
            dataGridView1.Rows[0].Cells[3].Value= txtTMH.Text;
            dataGridView1.Rows[0].Cells[5].Value= txtLanthi1.Text;

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);
        }
    }
}
