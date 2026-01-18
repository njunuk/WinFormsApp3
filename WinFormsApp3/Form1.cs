namespace WinFormsApp3
{
    //zav1 + zav2
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Counter.number = 0;
            Form2 form2 = new Form2();
            form2.Show();
            Form3 form3 = new Form3();
            form3.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Counter.number += 1;
            if (Counter.number % 10 == 0)
            {
                Random rnd = new Random();
                int r = rnd.Next(0, 256);
                int g = rnd.Next(0, 256);
                int b = rnd.Next(0, 256);
                button1.BackColor = Color.FromArgb(r, g, b);
                button2.BackColor = Color.FromArgb(r, g, b);
            }
            else
            {
                button1.BackColor = Color.White;
                button2.BackColor = Color.White;
            }
            label1.Text = Counter.number.ToString();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Counter.number = 0;
            label1.Text = Counter.number.ToString();
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            Random rnd = new Random();
            int r = e.X % 255;
            int g = e.Y % 255;
            int b = rnd.Next(0, 255);
            this.BackColor = Color.FromArgb(r, g, b);
        }
    }
    public static class Counter
    {
        public static int number { get; set; }
    }
}
