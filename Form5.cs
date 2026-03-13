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
    public partial class Form5 : Form
    {
        int index = 0;
        int[] number = new int[5];
        
        public Form5()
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

        private void button3_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
            int last = number[number.Length - 1];
            for(int i = number.Length-1; i>0; i--)
            {
                number[i] = number[i - 1];
            }
            number[0] = last;
            textBox2.Text = string.Join(", ", number);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
