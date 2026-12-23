using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 newForm = new Form2();
            newForm.Show();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void очиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBoxDate1.Clear();
            textBoxDate2.Clear();
            textBoxDate3.Clear();
            textBoxResult.Clear();
        }

        private void textBoxDate1_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(textBoxDate1, "Введите число!");
        }

        private void textBoxDate2_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(textBoxDate2, "Введите число!");
        }

        private void textBoxDate3_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(textBoxDate3, "Введите число!");
        }

        private void textBoxResult_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(textBoxResult, "Сюда будет выведен результат");
        }

        private void btnMath_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(btnMath, "Выполнить расчет");
        }

        private void btnClose_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(btnClose, "Выход из приложения");
        }

        private void btnMath_Click(object sender, EventArgs e)
        {
            try
            {
                double v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, x;
                double a = Convert.ToDouble(textBoxDate1.Text);
                double b = Convert.ToDouble(textBoxDate2.Text);
                double c = Convert.ToDouble(textBoxDate3.Text);
                if (a == 0 || b == 0 || c == 0)
                {
                    throw new DivideByZeroException();
                }
                v1 = 1 / a;
                v2 = 1 / (b + c);
                v3 = v1 - v2;
                v4 = v1 + v2;
                v5 = v3 / v4;
                v6 = Math.Pow(b, 2);
                v7 = Math.Pow(c, 2);
                v8 = Math.Pow(a, 2);
                v9 = v6 + v7 - v8;
                v10 = 2 * b;
                v11 = v10 * c;
                v12 = v9 / v11;
                v13 = 1 + v12;
                v14 = v5 * v13;
                v15 = a - b;
                v16 = v15 - c;
                v17 = a * b;
                v18 = v17 * c;
                v19 = v16 / v18;
                if (v4==0 || v19 == 0) 
                {  
                    throw new DivideByZeroException(); 
                }
                x = Math.Round(v14 / v19, 2);
                textBoxResult.Text = x.ToString();
                
            }
            catch(FormatException)
            {
                MessageBox.Show("Вы ввели неправильные данные!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxDate1.Clear();
                textBoxDate2.Clear();
                textBoxDate3.Clear();
                textBoxResult.Clear();
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Нельзя делить на ноль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxDate1.Clear();
                textBoxDate2.Clear();
                textBoxDate3.Clear();
                textBoxResult.Clear();
            }
            catch (Exception)
            {
                MessageBox.Show("Что-то пошло не так...", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxDate1.Clear();
                textBoxDate2.Clear();
                textBoxDate3.Clear();
                
            }
        }

        private void программаРасчетыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnMath_Click(sender, e);
        }
    }
}
