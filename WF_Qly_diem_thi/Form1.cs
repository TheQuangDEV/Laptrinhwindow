using System.Text;

namespace WF_Qly_diem_thi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                textBox1.Text = "Nguyen Thi Quynh Anh";
            }
            if (comboBox1.SelectedIndex == 1)
            {
                textBox1.Text = "Ðong Anh Quan";
            }
            if(comboBox1.SelectedIndex == 2)
            {
                textBox1.Text = "Nguyen Thi A";
            }
            if (comboBox1.SelectedIndex == 3)
            {
                textBox1.Text = "Nguyen Van B";
            }
        }
    }
}
