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

namespace DiscountApp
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
        private void OnCalculateClick(object sender, RoutedEventArgs e)
        {
            // Очищаем предыдущий результат
            ResultTextBlock.Text = "";

            try
            {
                // Чтение и парсинг цены
                string priceInput = PriceTextBox.Text;
                if (!decimal.TryParse(priceInput, out decimal price))
                {
                    MessageBox.Show("Некорректный формат цены. Введите число.", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Чтение и парсинг процента скидки
                string discountInput = DiscountTextBox.Text;
                if (!decimal.TryParse(discountInput, out decimal discount))
                {
                    MessageBox.Show("Некорректный формат процента скидки. Введите число от 0 до 100.", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Вызов бизнес-логики
                decimal result = DiscountLogic.CalculateDiscountedPrice(price, discount);
                ResultTextBlock.Text = $"Цена со скидкой: {result:F2}";
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка в данных", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Непредвиденная ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
