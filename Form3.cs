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
    public partial class Form3 : Form
    {
        int index = 0;
        int[] number = new int[15];
        Random random = new Random();
        int numche = 0;
        int numdche = 0;
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < number.Length; i++)
            {
                number[i] = random.Next(10, 51);
                listBox1.Items.Add($"Элемент {i + 1}: {number[i]}");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (int numbers in number)
            {
                if (numbers % 2 == 0)
                {
                    numche++;
                }
                if (numbers % 2 != 0)
                {
                    numdche++;
                }
            }
            textBox1.Text = numche.ToString();
            textBox2.Text = numdche.ToString();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
