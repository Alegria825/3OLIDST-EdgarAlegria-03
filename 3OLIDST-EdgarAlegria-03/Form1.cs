using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3OLIDST_EdgarAlegria_03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //if (!string.IsNullorEmpty(tbCelcius.text))
            if (tbCelcius.Text != "" || tbFahrenheit.Text != "" || tbKelvin.Text != "")
            {

                if (!String.IsNullOrEmpty(tbCelcius.Text))
                {
                    float Ce = float.Parse(tbCelcius.Text);
                    float Fa2 = (Ce * 9f / 5f) + 32;
                    tbFahrenheit.Text = Fa2.ToString();
                    float ke = Ce + 273;
                    tbKelvin.Text = ke.ToString();
                }
                else if (!String.IsNullOrEmpty(tbFahrenheit.Text))
                {
                    float Fa = float.Parse(tbFahrenheit.Text);
                    float Ce = (Fa - 32) * 5.0f / 9.0f;
                    tbCelcius.Text = Ce.ToString();
                    float Ke = Ce + 273;
                    tbKelvin.Text = Ke.ToString();
                }
                else if (!String.IsNullOrEmpty(tbKelvin.Text))
                {
                    float Ke = float.Parse(tbKelvin.Text);
                    float Ce = Ke - 273;
                    tbCelcius.Text = Ce.ToString();
                    float Fa2 = (Ce * 9f / 5F) + 32;
                    tbFahrenheit.Text = Fa2.ToString();
                }

            }
            else
            {
                MessageBox.Show("Ingrese valores para el calculo de temperatura");
            }

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Se boraron los valores del TextoBox");
            //tbCelcius.text = "0";
            //tbFahrenheit.text = "0";
            //tbKelin.text = "0";
            tbCelcius.Clear();
            tbFahrenheit.Clear();
            tbKelvin.Clear();
        }

        private void tbCelcius_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
