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
    public partial class Form1 : Form
    {
        int index = 0;
        int[] number = new int[10];
        int pluss = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(index < number.Length)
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void plus()
        {
           
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < number.Length; i++)
            {
                pluss = pluss + number[i];
            }
            textBox2.Text = pluss.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
