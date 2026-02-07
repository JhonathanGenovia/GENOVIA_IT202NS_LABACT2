using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void txtbox1(object sender, EventArgs e)
        {

        }

        private void txtbox2(object sender, EventArgs e)
        {

        }

        private void txtbox3(object sender, EventArgs e)
        {

        }

        private void txtbox4(object sender, EventArgs e)
        {

        }

        private void txtbox5(object sender, EventArgs e)
        {

        }

        private void lbl1(object sender, EventArgs e)
        {

        }

        private void btn1(object sender, EventArgs e)
        {
            double num1, num2, num3, num4, num5, result;
            double.TryParse(textBox1.Text, out num1);
            double.TryParse(textBox2.Text, out num2);
            double.TryParse(textBox3.Text, out num3);
            double.TryParse(textBox4.Text, out num4);
            double.TryParse(textBox5.Text, out num5);

            double absol1 = Math.Abs(num1);
            double absol2 = Math.Abs(num2);
            double absol3 = Math.Abs(num3);
            double absol4 = Math.Abs(num4);
            double absol5 = Math.Abs(num5);

            double sqrt1 = Math.Round(Math.Sqrt(num1), 2);
            double sqrt2 = Math.Round(Math.Sqrt(num2), 2);
            double sqrt3 = Math.Round(Math.Sqrt(num3), 2);
            double sqrt4 = Math.Round(Math.Sqrt(num4), 2);
            double sqrt5 = Math.Round(Math.Sqrt(num5), 2);

            double floor1 = Math.Floor(num1);
            double floor2 = Math.Floor(num1);
            double floor3 = Math.Floor(num1);
            double floor4 = Math.Floor(num1);
            double floor5 = Math.Floor(num1);

            double max =
                Math.Max(Math.Max(Math.Max(Math.Max(num1, num2), num3), num4), num5);
            double min =
                Math.Min(Math.Min(Math.Min(Math.Min(num1, num2), num3), num4), num5);

            labelResult.Text = 
                $"\nAbsolute Value:{absol1}, {absol2}, {absol3}, {absol4}, {absol5}" +
                $"\nSquare Roots:{sqrt1}, {sqrt2}, {sqrt3}, {sqrt4}, {sqrt5}" +
                $"\nFloor Values:{floor1}, {floor2}, {floor3}, {floor4}, {floor5}" +
                $"\nMaximum Value:{max}" +
                $"\nMinimum Value:{min}";
        }

        private void btn2(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox1.Focus();
        }

        private void btn3(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
