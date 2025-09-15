using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hesap_Makinesi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private char _islem;
        private bool _silinecekMi;
        private double _ilksayi;

        private void equal_Click(object sender, EventArgs e)
        {
            double ikincisayi = Convert.ToDouble(result.Text);
            double islemresult;

            switch (_islem)
            {
                case '+':
                    islemresult = _ilksayi + ikincisayi; break;
                case '-':
                    islemresult = _ilksayi - ikincisayi; break;
                case '*':
                    islemresult = _ilksayi * ikincisayi; break;
                case '/':
                    islemresult = _ilksayi / ikincisayi; break;
                default:
                    islemresult = Convert.ToInt32(result.Text); break;
            }

            result.Text = Convert.ToString(islemresult);
        }

        private void plus_Click(object sender, EventArgs e)
        {
            _islem = '+';
            _ilksayi = Convert.ToDouble(result.Text);
            _silinecekMi = true;
        }

        private void minus_Click(object sender, EventArgs e)
        {
            _islem = '-';
            _ilksayi = Convert.ToDouble(result.Text);
            _silinecekMi = true;
        }

        private void times_Click(object sender, EventArgs e)
        {
            _islem = '*';
            _ilksayi = Convert.ToDouble(result.Text);
            _silinecekMi = true;
        }

        private void divide_Click(object sender, EventArgs e)
        {
            _islem = '/';
            _ilksayi = Convert.ToDouble(result.Text);
            _silinecekMi = true;
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (Convert.ToDouble(result.Text) > 0)
            {
                result.Text = result.Text.Remove(result.Text.Length - 1, 1);
                if (result.Text.Length == 0)
                {
                    result.Text = "0";
                }
            }
        }

        private void deleteall_Click(object sender, EventArgs e)
        {
            result.Text = "0";
            _ilksayi = 0;
            _islem = ' ';
            _silinecekMi = false;
        }

        private void comma_Click(object sender, EventArgs e)
        {
            if (result.Text == "0")
            {
                result.Text = "0,";
                _silinecekMi = false;
            }
            else
            {
                result.Text += ",";
            }
        }

        private void zero_Click(object sender, EventArgs e)
        {
            if (result.Text == "0" || _silinecekMi)
            {
                result.Text = one.Text;
                _silinecekMi = false;
            }
            else
            {
                result.Text += zero.Text;
            }
        }

        private void one_Click(object sender, EventArgs e)
        {
            if (result.Text == "0" || _silinecekMi)
            {
                result.Text = one.Text;
                _silinecekMi = false;
            }
            else
            {
                result.Text += one.Text;
            }
        }

        private void two_Click(object sender, EventArgs e)
        {
            if (result.Text == "0" || _silinecekMi)
            {
                result.Text = two.Text;
                _silinecekMi = false;
            }
            else
            {
                result.Text += two.Text;
            }
        }

        private void three_Click(object sender, EventArgs e)
        {
            if (result.Text == "0" || _silinecekMi)
            {
                result.Text = three.Text;
                _silinecekMi = false;
            }
            else
            {
                result.Text += three.Text;
            }
        }

        private void four_Click(object sender, EventArgs e)
        {
            if (result.Text == "0" || _silinecekMi)
            {
                result.Text = four.Text;
                _silinecekMi = false;
            }
            else
            {
                result.Text += four.Text;
            }
        }

        private void five_Click(object sender, EventArgs e)
        {
            if (result.Text == "0" || _silinecekMi)
            {
                result.Text = five.Text;
                _silinecekMi = false;
            }
            else
            {
                result.Text += five.Text;
            }
        }

        private void six_Click(object sender, EventArgs e)
        {
            if (result.Text == "0" )
            {
                result.Text = six.Text;
                _silinecekMi = false;
            }
            else
            {
                result.Text += six.Text;
            }
        }

        private void seven_Click(object sender, EventArgs e)
        {
            if (result.Text == "0" || _silinecekMi)
            {
                result.Text = seven.Text;
                _silinecekMi = false;
            }
            else
            {
                result.Text += seven.Text;
            }
        }

        private void eight_Click(object sender, EventArgs e)
        {
            if (result.Text == "0" || _silinecekMi)
            {
                result.Text = eight.Text;
                _silinecekMi = false;
            }
            else
            {
                result.Text += eight.Text;
            }
        }

        private void nine_Click(object sender, EventArgs e)
        {
            if (result.Text == "0" || _silinecekMi)
            {
                result.Text = nine.Text;
                _silinecekMi = false;
            }
            else
            {
                result.Text += nine.Text;
            }
        }


    }
}
