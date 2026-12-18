using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Growmity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            label1.BackColor = Color.Transparent;
            label2.BackColor = Color.Transparent;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void SignInButton_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                using (var userForm = new Form3())
                {
                    userForm.ShowDialog(this);
                }
            }
            else if (radioButton2.Checked)
            {
                using (var managerForm = new Form7())
                {
                    managerForm.ShowDialog(this);
                }
            }
            else if (radioButton3.Checked)
            {
                using (var adminForm = new Form13())
                {
                    adminForm.ShowDialog(this);
                }
            }
        }

        private void SignUpButton_Click(object sender, EventArgs e)
        {
            using (var signUpForm = new Form2())
            {
                signUpForm.ShowDialog(this);
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
