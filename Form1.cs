using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace years_in_a_range
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string year = textBox1.Text;//inputted year
            int number = 0;//creates counter of repeating numbers
            for (int a = 0; a < year.Length; a++)//repeats number of digits in year
            {
                for (int b = a + 1; b < year.Length; b++)//repeats number of digits in year
                {
                    if (year[a] == year[b])//if first digit = second digit
                    {
                        number++;//increment
                    }
                }
            }
            textBox2.Text = "Number of repeating digits in " + year + " is " + number.ToString();//outputs results
        }
    }
}
