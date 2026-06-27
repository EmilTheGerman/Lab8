using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Один обробник для всіх кнопок
            button1.Click += Button_Click;
            button2.Click += Button_Click;
            button3.Click += Button_Click;
            button4.Click += Button_Click;
            button5.Click += Button_Click;
            button6.Click += Button_Click;
            button7.Click += Button_Click;
            button8.Click += Button_Click;
            button9.Click += Button_Click;
            button10.Click += Button_Click;
        }

        private void Button_Click(object? sender, EventArgs e)
        {
            Button button = (Button)sender!;

            if (button.BackColor == Color.Green)
            {
                MessageBox.Show("Правильно! Це зелена кнопка.");
            }
            else
            {
                MessageBox.Show("Неправильно! Це не зелена кнопка.");
            }
        }
    }
}