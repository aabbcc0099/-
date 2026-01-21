using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _123p
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void sig_Click(object sender, EventArgs e)
        {
            string userId = id.Text;
            string userPass = pass.Text;

            if (userId.Equals("나") && userPass.Equals("로그인창"))
            {
                MessageBox.Show("로그인 성공이다.", "뇌가 있긴 하구나");
            }
            else
            {
                MessageBox.Show("로그인 실패다.", "멍청한 녀석");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
