using System;
using System.IO;
using System.Collections.Generic;
using NUnit.Framework;
using CartApp;

namespace CartApp.Tests
{
    [TestFixture]
    public class CartPriceCalculatorTests
    {
        private CartPriceCalculator _calculator;

        [SetUp]
        public void Setup()
        {
            _calculator = new CartPriceCalculator();
        }

        [Test]
        public void EmptyCart_ReturnsZero()
        {
            // Arrange
            var items = new List<Item>();
            string coupon = null;
            bool isVip = false;
            bool sendEmail = false;

            // Act
            decimal total = _calculator.CalculateTotal(items, coupon, isVip, sendEmail);

            // Assert
            Assert.AreEqual(0m, total);
        }

        [Test]
        public void SingleItem_100_NoCoupon_NoVip_Total142_00()
        {
            // Arrange
            var items = new List<Item> { new Item("Taza", 100m, false) };
            string coupon = null;
            bool isVip = false;
            bool sendEmail = false;

            // Act
            decimal total = _calculator.CalculateTotal(items, coupon, isVip, sendEmail);

            // Assert
            Assert.AreEqual(142.00m, total);
        }

        [Test]
        public void SingleItem_250_NoCoupon_NoVip_Total280_00()
        {
            // Arrange
            var items = new List<Item> { new Item("Plato", 250m, false) };
            string coupon = null;
            bool isVip = false;
            bool sendEmail = false;

            // Act
            decimal total = _calculator.CalculateTotal(items, coupon, isVip, sendEmail);

            // Assert
            Assert.AreEqual(280.00m, total);
        }

        [Test]
        public void TwoItems_80_60_WithPROMO10_Total171_12()
        {
            // Arrange
            var items = new List<Item> 
            { 
                new Item("A", 80m, false),
                new Item("B", 60m, false)
            };
            string coupon = "PROMO10";
            bool isVip = false;
            bool sendEmail = false;

            // Act
            decimal total = _calculator.CalculateTotal(items, coupon, isVip, sendEmail);

            // Assert
            Assert.AreEqual(171.12m, total);
        }

        [Test]
        public void Fragile_210_WithPROMO10_Total226_68()
        {
            // Arrange
            var items = new List<Item> { new Item("Florero", 210m, true) };
            string coupon = "PROMO10";
            bool isVip = false;
            bool sendEmail = false;

            // Act
            decimal total = _calculator.CalculateTotal(items, coupon, isVip, sendEmail);

            // Assert
            Assert.AreEqual(226.68m, total);
        }

        [Test]
        public void TwoFragile_90_120_NoCoupon_Total250_20()
        {
            // Arrange
            var items = new List<Item> 
            { 
                new Item("J1", 90m, true),
                new Item("J2", 120m, true)
            };
            string coupon = null;
            bool isVip = false;
            bool sendEmail = false;

            // Act
            decimal total = _calculator.CalculateTotal(items, coupon, isVip, sendEmail);

            // Assert
            Assert.AreEqual(250.20m, total);
        }

        [Test]
        public void ShippingBoundary_199_99_vs_200_00()
        {
            // Arrange
            var items1 = new List<Item> { new Item("X", 199.99m, false) };
            var items2 = new List<Item> { new Item("Y", 200m, false) };
            string coupon = null;
            bool isVip = false;
            bool sendEmail = false;

            // Act
            decimal total1 = _calculator.CalculateTotal(items1, coupon, isVip, sendEmail);
            decimal total2 = _calculator.CalculateTotal(items2, coupon, isVip, sendEmail);

            // Assert
            Assert.AreEqual(253.99m, total1);
            Assert.AreEqual(224.00m, total2);
        }

        [Test]
        public void NegativePrice_ThrowsArgumentException_WithItemName()
        {
            // Arrange
            var items = new List<Item> { new Item("Defectuoso", -5m, false) };
            string coupon = null;
            bool isVip = false;
            bool sendEmail = false;

            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => _calculator.CalculateTotal(items, coupon, isVip, sendEmail));
            StringAssert.Contains("Defectuoso", ex.Message);
        }

        [Test]
        public void VipAndPROMO10_TwoItems_100_60_ExpectedTotals()
        {
            // Arrange
            var items = new List<Item> 
            { 
                new Item("A", 100m, false),
                new Item("B", 60m, false)
            };
            string coupon = "PROMO10";
            bool isVip = true;
            bool sendEmail = false;

            // Act
            decimal total = _calculator.CalculateTotal(items, coupon, isVip, sendEmail);

            // Assert
            Assert.AreEqual(182.32m, total);
        }

        [Test]
        public void InvalidCoupon_IgnoresDiscount_TotalUnchanged()
        {
            // Arrange
            var items = new List<Item> { new Item("X", 100m, false) };
            string coupon = "PROMO5";
            bool isVip = false;
            bool sendEmail = false;

            // Act
            decimal total = _calculator.CalculateTotal(items, coupon, isVip, sendEmail);

            // Assert
            Assert.AreEqual(142.00m, total);
        }

        [Test]
        public void Receipt_Prints_Keywords_ToConsole()
        {
            // Arrange
            var items = new List<Item> { new Item("X", 100m, false) };
            string coupon = null;
            bool isVip = false;
            bool sendEmail = false;

            StringWriter sw = new StringWriter();
            TextWriter original = Console.Out;
            Console.SetOut(sw);

            // Act
            decimal total = _calculator.CalculateTotal(items, coupon, isVip, sendEmail);

            // Restore console
            Console.SetOut(original);
            string output = sw.ToString();

            // Assert
            StringAssert.Contains("RECIBO", output);
            StringAssert.Contains("Subtotal:", output);
            StringAssert.Contains("TOTAL:", output);
            StringAssert.Contains("X", output);
        }

        [Test]
        public void EmailReceipt_FlagTrue_PrintsEmailBlock()
        {
            // Arrange
            var items = new List<Item> { new Item("X", 100m, false) };
            string coupon = null;
            bool isVip = false;
            bool sendEmail = true;

            StringWriter sw = new StringWriter();
            TextWriter original = Console.Out;
            Console.SetOut(sw);

            // Act
            decimal total = _calculator.CalculateTotal(items, coupon, isVip, sendEmail);

            // Restore console
            Console.SetOut(original);
            string output = sw.ToString();

            // Assert
            StringAssert.Contains("Enviando Email", output);
            StringAssert.Contains("cliente@example.com", output);
            StringAssert.Contains("Recibo de compra", output);
        }

        [Test]
        public void Combined_Fragile_Promo10_VIP_Email_Total224_44()
        {
            // Arrange
            var items = new List<Item> 
            { 
                new Item("A", 120m, true),
                new Item("B", 100m, false)
            };
            string coupon = "PROMO10";
            bool isVip = true;
            bool sendEmail = true;

            StringWriter sw = new StringWriter();
            TextWriter original = Console.Out;
            Console.SetOut(sw);

            // Act
            decimal total = _calculator.CalculateTotal(items, coupon, isVip, sendEmail);

            // Restore console
            Console.SetOut(original);
            string output = sw.ToString();

            // Assert
            Assert.AreEqual(224.44m, total);
            StringAssert.Contains("RECIBO", output);
            StringAssert.Contains("Enviando Email", output);
        }
    }
}