using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zadachi
{
    public partial class Form4 : Form
    {
        int index = 0;
        int[] number = new int[5];
        int[] number2 = new int[5];
        int pluss = 0;
        int add = 0;
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (index < number.Length)
            {
                if (int.TryParse(textBox1.Text, out int value))
                {
                    number[index] = value;
                    listBox1.Items.Add($"Элемент {index + 1}: {value}");
                    index++;
                    textBox1.Clear();
                }
                else
                {
                    MessageBox.Show("Введите корректное число!");
                }

            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            for(int i = 4; i>=0; i--)
            {
                pluss = number[i];
                number2[add] =pluss;
                add++;
            }
            textBox2.Text = string.Join(", ", number);
            textBox3.Text = string.Join(", ", number2);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
