using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp3
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0 || textBox2.Text.Length == 0)
            {
                MessageBox.Show("One of the fields is empty");
            }
            else
            {
                int x = int.Parse(textBox1.Text) + int.Parse(textBox2.Text);
                label1.Text = x.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0 || textBox2.Text.Length == 0)
            {
                MessageBox.Show("One of the fields is empty");
            }
            else
            {
                int x = int.Parse(textBox1.Text) - int.Parse(textBox2.Text);
                label1.Text = x.ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0 || textBox2.Text.Length == 0)
            {
                MessageBox.Show("One of the fields is empty");
            }
            else
            {
                int x = int.Parse(textBox1.Text) * int.Parse(textBox2.Text);
                label1.Text = x.ToString();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0 || textBox2.Text.Length == 0)
            {
                MessageBox.Show("One of the fields is empty");
            }
            else
            {
                if (textBox1.Text == "0" || textBox2.Text == "0")
                {
                    MessageBox.Show("Cant divide by 0");
                }
                else
                {
                    int x = int.Parse(textBox1.Text) / int.Parse(textBox2.Text);
                    label1.Text = x.ToString();
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
