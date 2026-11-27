using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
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

namespace MiddleScoreStudentS
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
               double x = double.Parse(txtX.Text);
               double y = double.Parse(txtY.Text);
               double z = double.Parse(txtZ.Text);

                if(x <= 0 || y < 0 || z <= 0)
                {
                    MessageBox.Show("Проверьте введеные данные!");
                    return;
                }
                double average = (x + y + z) / 3;
                string result = $"Средний балл: {average:F1}.\n";

                if (average >= 4.5)
                {
                    MessageBox.Show("Стипендия");
                }
                else
                {
                    if(y == 0)
                    {
                        MessageBox.Show("Невозможно вычислить K: y равно нулю!");
                        return;
                    }
                    double K = (x + z) / y;
                    result += $"Коэффициент K = {K:F1}";
                }
                txtResult.Text = result;
            }
            catch(FormatException) 
            {
                MessageBox.Show("Введите корректные данные");
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            txtX.Clear();
            txtY.Clear();
            txtZ.Clear();
            txtFio.Clear();
            txtResult.Clear();
        }
    }
}
