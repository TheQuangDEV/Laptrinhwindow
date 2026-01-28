using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyNameProject
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Ban chac chan muon thoat",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Close();
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            errorProvider2.Clear();
            bool check = true;
            if(txtYourName.Text == " ")
            {
                errorProvider1.SetError(txtYourName, "Thong tin bat buoc!");
                check = false;
            }
            int year = 0;
            if(int.TryParse(txtYear.Text,out year) == false)
            {
                errorProvider2.SetError(txtYear, "Nhap sai dinh dang!");
                check = false;
            }
            if (check == true)
            {
                MessageBox.Show(txtYourName.Text + "_" + (2024 - year)+" tuoi","Thong tin",MessageBoxButtons.YesNo,MessageBoxIcon.Information);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtYourName.Text = "";
            txtYear.Text = "";
        }

    }
}
