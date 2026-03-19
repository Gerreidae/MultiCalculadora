using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MultiCalculadora
{
    public partial class CalculadoraBasica : Form
    {
        // Memoria de la calculadora
        double primerNumero;
        string operacion;

        public CalculadoraBasica()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (pantalla.Text == "0")
            {
                pantalla.Text = "7";
            }
            else
            {
                pantalla.Text = pantalla.Text + "7";
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (pantalla.Text == "0")
            {
                pantalla.Text = "8";
            }
            else
            {
                pantalla.Text = pantalla.Text + "8";
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (pantalla.Text == "0")
            {
                pantalla.Text = "9";
            }
            else
            {
                pantalla.Text = pantalla.Text + "9";
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (pantalla.Text == "0")
            {
                pantalla.Text = "4";
            }
            else
            {
                pantalla.Text = pantalla.Text + "4";
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (pantalla.Text == "0")
            {
                pantalla.Text = "5";
            }
            else
            {
                pantalla.Text = pantalla.Text + "5";
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (pantalla.Text == "0")
            {
                pantalla.Text = "6";
            }
            else
            {
                pantalla.Text = pantalla.Text + "6";
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (pantalla.Text == "0")
            {
                pantalla.Text = "1";
            }
            else
            {
                pantalla.Text = pantalla.Text + "1";
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (pantalla.Text == "0")
            {
                pantalla.Text = "2";
            }
            else
            {
                pantalla.Text = pantalla.Text + "2";
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (pantalla.Text == "0")
            {
                pantalla.Text = "3";
            }
            else
            {
                pantalla.Text = pantalla.Text + "3";
            }
        }
        private void button17_Click(object sender, EventArgs e)
        {
            if (pantalla.Text == "0")
            {
                pantalla.Text = "0";
            }
            else
            {
                pantalla.Text = pantalla.Text + "0";
            }

        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (!pantalla.Text.Contains("."))
            {
                pantalla.Text = pantalla.Text + ".";
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            primerNumero = Convert.ToDouble(pantalla.Text);

            operacion = "+";

            pantalla.Text = "0";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            primerNumero = Convert.ToDouble(pantalla.Text);

            operacion = "-";

            pantalla.Text = "0";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            primerNumero = Convert.ToDouble(pantalla.Text);

            operacion = "*";

            pantalla.Text = "0";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            primerNumero = Convert.ToDouble(pantalla.Text);

            operacion = "/";

            pantalla.Text = "0";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            double segundoNumero;
            double resultado = 0;

            segundoNumero = Convert.ToDouble(pantalla.Text);

            if (operacion == "+")
            {
                resultado = primerNumero + segundoNumero;
            }
            else if (operacion == "-")
            {
                resultado = primerNumero - segundoNumero;
            }
            else if (operacion == "*")
            {
                resultado = primerNumero * segundoNumero; 
            }
            else if (operacion == "/")
            {
                resultado = primerNumero / segundoNumero; 
            }

            pantalla.Text = Convert.ToString(resultado);
        }

        
    }
}
