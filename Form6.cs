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
    public partial class Form6 : Form
    {
        int index = 0;
        int[] number = new int[10];
        int num = 0;
        public Form6()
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
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            for(int i = 0; i < number.Length; i++)
            {
                for(int j = 0; j < number.Length; j++)
                {
                    if (number[i] == number[j]) {
                        num++;
                    }
                   
                }
                listBox2.Items.Add($"Элемент {number[i]}: {num}");
                num = 0;
            }
        }
    }
}
