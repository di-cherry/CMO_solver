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

namespace СМО_решение_wpf
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private SMOCalculator calc = new SMOCalculator();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Calc_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string mode = (SmoTypeCombo.SelectedItem as ComboBoxItem)?.Tag.ToString();
                string unit = (TimeUnitCombo.SelectedItem as ComboBoxItem)?.Tag.ToString();

                if (mode == null || unit == null)
                {
                    MessageBox.Show("Выберите тип системы и единицу времени!");
                    return;
                }

                double λ = double.Parse(LambdaBox.Text);
                double μ = double.Parse(MuBox.Text);

                int n = 1;
                int m = 0;

                if (!string.IsNullOrWhiteSpace(NBox.Text))
                    n = int.Parse(NBox.Text);

                if (!string.IsNullOrWhiteSpace(MBox.Text))
                    m = int.Parse(MBox.Text);

                string result = calc.Calculate(mode, unit, λ, μ, n, m);

                OutputBox.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}