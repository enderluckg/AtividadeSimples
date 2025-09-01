using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atividade1a4metodos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num = int.Parse(textBox1.Text);

            cubo(num);
            fatorial(num);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int num = int.Parse(textBox1.Text);

            cubo(num);
            fatorial(num);
        }

        private void cubo(int a)
        {
            a = a * a;

            MessageBox.Show("O quadrado do número é: " + a);
        }

        private void fatorial(int a)
        {
            if (a > 0)
            {
                int cont = a;
                for (int i = a; i != 1;i-- )
           
                { 
                    a = a * (cont - 1);
                    cont -= 1;
                   
                }
                MessageBox.Show("O fatorial do numero é: " + a);
            }
            else {
                MessageBox.Show("Escreva um número maior que 0");
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            double num1 = double.Parse(textBox2.Text);
            double num2 = double.Parse(textBox3.Text);
            double num3 = double.Parse(textBox4.Text);

            maiorsalario(num1, num2, num3);
        }

        private void maiorsalario(double a , double b , double c)
        {
            
            if(a > b && a > c)
            {
                MessageBox.Show("O maior número é " + a);
            }

             else if (b > a && b > c)
            {
                MessageBox.Show("O maior número é " + b);
            }

            else 
            {
                MessageBox.Show("O maior número é " + c);
            }
        }
    }

}
