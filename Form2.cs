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
    public partial class Form2 : Form
    {
        int index = 0;
        int[] number = null;
        int num_max = 0;
        int num_min = 101;
        int num_maxind = 0;
        int num_minind = 0;
        Random rand = new Random();
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (number == null)
            {
                if (int.TryParse(textBox2.Text, out int length) && length > 0)
                {
                    number = new int[length];
                    index = 0;
                    listBox1.Items.Clear();
                }
                else
                {
                    MessageBox.Show("Введите длену массива");
                    return;
                }
            }
            for (int i = 0; i < number.Length; i++)
            {
                number[i] = rand.Next(1, 100);
                listBox1.Items.Add($"Элемент {i + 1}: {number[i]}");
            }
            for (int i = 0; i < number.Length; i++)
            {
                if (num_max < number[i])
                {
                    num_max = number[i];
                    num_maxind = i;
                }
            }
            textBox1.Text = num_max.ToString();
            textBox3.Text = num_maxind.ToString();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < number.Length; i++)
            {
                if (num_min > number[i])
                {
                    num_min = number[i];
                    num_minind = i;
                }
            }
            textBox4.Text = num_min.ToString();
            textBox5.Text = num_minind.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
