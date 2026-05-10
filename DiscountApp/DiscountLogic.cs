using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiscountApp
{
    public static class DiscountLogic
    {
        public static decimal CalculateDiscountedPrice(decimal price, decimal discountPercentage)
        {
            // Проверки согласно методичке
            if (price < 0)
                throw new ArgumentOutOfRangeException(nameof(price), "Цена не может быть отрицательной.");

            if (discountPercentage < 0 || discountPercentage > 100)
                throw new ArgumentOutOfRangeException(nameof(discountPercentage), "Процент скидки должен быть от 0 до 100.");

            // Вычисление
            decimal discountAmount = price * discountPercentage / 100;
            decimal discountedPrice = price - discountAmount;
            return discountedPrice;
        }
    }
}
