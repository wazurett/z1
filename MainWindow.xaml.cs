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
using System.Windows.Navigation;
using System.Windows.Shapes;
using static z1.MainWindow;

namespace z1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Princess pr = new Princess(); //Создаем принцессу
        public MainWindow()
        {
            InitializeComponent();
        }
        public class Princess //Класс принцесса
        {
            string name = "Ариель";
            string korvo = "Челябинское";   //Значения по умолчанию
            int poruch = 0;
            int nastr = 50;
            int krasota = 50;

            public void Perezgr()
            {
                name = "Алина";
                korvo = "Русалия"; //Перезагрузка установка, установка других значений
                poruch = 0;
                nastr = 50;
                krasota = 100;
            }
            public string Tekush()
            {
                return "Имя: " + name + "\nКоролевство: " + korvo + "\nПоручения: " + poruch + "\nНастроение: " + nastr + "\nКрасота: " + krasota; //Вывод теущего состояния
            }

            public void Poruch(int kol)
            {
                for (int i = 0; i < kol; i++) //Выполнение поручений
                {
                    poruch++;
                    nastr += 10;
                    krasota -= 5;
                }
            }

            public void Bal() //Поход на бал
            {
                krasota += 15;
                nastr += 20;
            }

            public void Putesh() //Путешествие
            {
                nastr += 15;
                krasota -= 5;
            }

            public void Magic() //Магия
            {
                krasota += 20;
                nastr += 20;    
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            switch (cb.SelectedIndex) //Выбор метода
            {
                case 0:
                    lb.Items.Add(pr.Tekush());
                    break;

                case 1:
                    int kol;
                    if (int.TryParse(tb.Text, out kol)) //Проверка на целое число
                    {
                        pr.Poruch(kol);
                        lb.Items.Add("Поручения выполнены");
                      }
                    else
                    {
                        MessageBox.Show("Введите целое число");
                    }
                    break;

                case 2:
                    pr.Bal();
                    lb.Items.Add("Принцесса посетила бал!");
                    break;

                case 3:
                    pr.Perezgr();
                    lb.Items.Add("Характеристики сброшены!");
                    break;

                case 4:
                    pr.Putesh();
                    lb.Items.Add("Принцесса отправилась в путешествие!");
                    break;

                case 5:
                    pr.Magic();
                    lb.Items.Add("Магия красоты использована!");
                    break;
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Window1 w = new Window1();
            w.Show();
        }
    }
}
