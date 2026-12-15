using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace z1
{
    /// <summary>
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            res.Text = "";
            try
            {
                double A = Convert.ToDouble(a.Text);
                double B = Convert.ToDouble(b.Text);
                double C = Convert.ToDouble(c.Text);
                double D = Convert.ToDouble(d.Text);
                double[] arr = {A, B, C, D};
                double max1 = 0;
                double max2 = 0;
                double sum = 0;
                
                for (int i = 0; i < arr.Length; i++)
                {
                    if (arr[i] > max1)
                    {
                        max2 = max1;
                        max1 = arr[i];
                    }
                    else if (arr[i] > max2)
                    {
                        max2 = arr[i];
                    }
                }
                sum = max1 + max2;
                res.Text = "Сумма 2 максимальных чисел = " + sum;
            }
            catch
            {
                res.Text = "Ошибка";
            }
        }
    }
}
