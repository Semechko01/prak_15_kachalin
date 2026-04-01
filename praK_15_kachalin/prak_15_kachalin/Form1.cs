using System;

using System.Windows.Forms;

namespace prak_15_kachalin
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0 && textBox2.Text.Length > 0 && textBox3.Text.Length > 0 && textBox4.Text.Length > 0)
            {
                try
                {
                    double num1 = Convert.ToDouble(textBox1.Text);
                    double num2 = Convert.ToDouble(textBox2.Text);
                    double num3 = Convert.ToDouble(textBox3.Text);
                    double num4 = Convert.ToDouble(textBox4.Text);
                    CompInt local = new CompInt(num1, num2);
                    CompInt local2 = new CompInt(num3, num4);

                    CompInt sum = local.Plus(local2);
                    sum.PrintResult(label5);
                }
                catch
                {
                    MessageBox.Show("Не тот тип данных");
                }
            }
            else
            {
                MessageBox.Show("Ошибка у вас есть пустая строка");
            }
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0 && textBox2.Text.Length > 0 && textBox3.Text.Length > 0 && textBox4.Text.Length > 0)
            {
                try
                {
                    double num1 = Convert.ToDouble(textBox1.Text);
                    double num2 = Convert.ToDouble(textBox2.Text);
                    double num3 = Convert.ToDouble(textBox3.Text);
                    double num4 = Convert.ToDouble(textBox4.Text);
                    CompInt local = new CompInt(num1, num2);
                    CompInt local2 = new CompInt(num3, num4);

                    CompInt sum = local.Minus(local2);
                    sum.PrintResult(label5);
                }
                catch
                {
                    MessageBox.Show("Не тот тип данных");
                }
            }
            else
            {
                MessageBox.Show("Ошибка у вас есть пустая строка");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0 && textBox2.Text.Length > 0 && textBox3.Text.Length > 0 && textBox4.Text.Length > 0)
            {
                try
                {
                    double num1 = Convert.ToDouble(textBox1.Text);
                    double num2 = Convert.ToDouble(textBox2.Text);
                    double num3 = Convert.ToDouble(textBox3.Text);
                    double num4 = Convert.ToDouble(textBox4.Text);
                    CompInt local = new CompInt(num1, num2);
                    CompInt local2 = new CompInt(num3, num4);

                    CompInt sum = local.Ymno(local2);
                    sum.PrintResult(label5);
                }
                catch
                {
                    MessageBox.Show("Не тот тип данных");
                }
            }
            else
            {
                MessageBox.Show("Ошибка у вас есть пустая строка");
            }
        }
    }
}
