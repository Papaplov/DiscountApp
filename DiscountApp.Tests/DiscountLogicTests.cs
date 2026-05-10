using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiscountApp.Tests
{
    internal class DiscountLogicTests
    {
        [TestMethod]
        public void CalculateDiscountedPrice_NormalValues_ReturnsCorrect()
        {
            // Arrange
            decimal price = 100m;
            decimal discount = 20m;
            decimal expected = 80m;

            // Act
            decimal actual = DiscountLogic.CalculateDiscountedPrice(price, discount);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void CalculateDiscountedPrice_ZeroDiscount_ReturnsSamePrice()
        {
            decimal price = 50m;
            decimal discount = 0m;
            decimal result = DiscountLogic.CalculateDiscountedPrice(price, discount);
            Assert.AreEqual(50m, result);
        }

        [TestMethod]
        public void CalculateDiscountedPrice_HundredPercentDiscount_ReturnsZero()
        {
            decimal price = 99.99m;
            decimal discount = 100m;
            decimal result = DiscountLogic.CalculateDiscountedPrice(price, discount);
            Assert.AreEqual(0m, result);
        }

        [TestMethod]
        public void CalculateDiscountedPrice_NegativePrice_ThrowsException()
        {
            try
            {
                DiscountLogic.CalculateDiscountedPrice(-10m, 10m);
                Assert.Fail("Ожидалось исключение, но его не было.");
            }
            catch (ArgumentOutOfRangeException)
            {
            }
            catch (Exception ex)
            {
                Assert.Fail($"Ожидалось ArgumentOutOfRangeException, а выброшено {ex.GetType().Name}");
            }
        }

        [TestMethod]
        public void CalculateDiscountedPrice_NegativeDiscount_ThrowsException()
        {
            try
            {
                DiscountLogic.CalculateDiscountedPrice(100m, -5m);
                Assert.Fail("Ожидалось исключение, но его не было.");
            }
            catch (ArgumentOutOfRangeException) { }
            catch (Exception ex)
            {
                Assert.Fail($"Ожидалось ArgumentOutOfRangeException, а выброшено {ex.GetType().Name}");
            }
        }

        [TestMethod]
        public void CalculateDiscountedPrice_DiscountOver100_ThrowsException()
        {
            try
            {
                DiscountLogic.CalculateDiscountedPrice(100m, 110m);
                Assert.Fail("Ожидалось исключение, но его не было.");
            }
            catch (ArgumentOutOfRangeException) { }
            catch (Exception ex)
            {
                Assert.Fail($"Ожидалось ArgumentOutOfRangeException, а выброшено {ex.GetType().Name}");
            }
        }
    }
}
