using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CounterApp;

namespace CounterApp.Tests
{
    [TestClass]
    public class CounterTests
    {
        // Тест 1: збільшення (0, 10, 0, 2) на крок дає поточне значення 2.
        [TestMethod]
        public void Increment_FromMinimum_AddsStep()
        {
            // Arrange
            Counter counter = new Counter(0, 10, 0, 2);

            // Act
            counter.Increment();

            // Assert
            Assert.AreEqual(2, counter.Current);
        }

        // Тест 2: два збільшення (0, 10, 3, 2) на крок дають поточне значення 7.
        [TestMethod]
        public void Increment_TwoTimes_AddsTwoSteps()
        {
            // Arrange
            Counter counter = new Counter(0, 10, 3, 2);

            // Act
            counter.Increment();
            counter.Increment();

            // Assert
            Assert.AreEqual(7, counter.Current);
        }

        // Тест 3: збільшення (0, 10, 8, 2) доводить лічильник до максимуму 10.
        [TestMethod]
        public void Increment_UpToMaximum_ReachesMaximum()
        {
            // Arrange
            Counter counter = new Counter(0, 10, 8, 2);

            // Act
            counter.Increment();

            // Assert
            Assert.AreEqual(10, counter.Current);
        }

        // Тест 4: збільшення (0, 10, 9, 2) за межу максимуму генерує виняток.
        [TestMethod]
        public void Increment_AboveMaximum_ThrowsInvalidOperationException()
        {
            // Arrange
            Counter counter = new Counter(0, 10, 9, 2);

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => counter.Increment());
        }

        // Тест 5: після винятку в Increment поточне значення 9 не змінюється.
        [TestMethod]
        public void Increment_AboveMaximum_CurrentNotChanged()
        {
            // Arrange
            Counter counter = new Counter(0, 10, 9, 2);

            // Act
            Assert.ThrowsException<InvalidOperationException>(() => counter.Increment());

            // Assert
            Assert.AreEqual(9, counter.Current);
        }

        // Тест 6: зменшення (0, 10, 10, 3) на крок дає поточне значення 7.
        [TestMethod]
        public void Decrement_FromMaximum_SubtractsStep()
        {
            // Arrange
            Counter counter = new Counter(0, 10, 10, 3);

            // Act
            counter.Decrement();

            // Assert
            Assert.AreEqual(7, counter.Current);
        }

        // Тест 7: зменшення (-5, 5, 0, 5) доводить лічильник до мінімуму -5.
        [TestMethod]
        public void Decrement_NegativeRange_ReachesMinimum()
        {
            // Arrange
            Counter counter = new Counter(-5, 5, 0, 5);

            // Act
            counter.Decrement();

            // Assert
            Assert.AreEqual(-5, counter.Current);
        }

        // Тест 8: зменшення (0, 10, 1, 2) за межу мінімуму генерує виняток.
        [TestMethod]
        public void Decrement_BelowMinimum_ThrowsInvalidOperationException()
        {
            // Arrange
            Counter counter = new Counter(0, 10, 1, 2);

            // Act & Assert
            Assert.ThrowsException<InvalidOperationException>(() => counter.Decrement());
        }

        // Тест 9: Increment, а потім Decrement повертають (0, 10, 4, 3) до значення 4.
        [TestMethod]
        public void IncrementThenDecrement_ReturnsToStartValue()
        {
            // Arrange
            Counter counter = new Counter(0, 10, 4, 3);

            // Act
            counter.Increment();
            counter.Decrement();

            // Assert
            Assert.AreEqual(4, counter.Current);
        }

        // Тест 10: однакові лічильники (0, 10, 5, 1) рівні між собою.
        [TestMethod]
        public void Equals_SameCounters_ReturnsTrue()
        {
            // Arrange
            Counter a = new Counter(0, 10, 5, 1);
            Counter b = new Counter(0, 10, 5, 1);

            // Act
            bool actual = a.Equals(b);

            // Assert
            Assert.IsTrue(actual);
        }

        // Тест 11: лічильники з різним поточним значенням (5 і 6) не рівні.
        [TestMethod]
        public void Equals_DifferentCurrent_ReturnsFalse()
        {
            // Arrange
            Counter a = new Counter(0, 10, 5, 1);
            Counter b = new Counter(0, 10, 6, 1);

            // Act
            bool actual = a.Equals(b);

            // Assert
            Assert.IsFalse(actual);
        }

        // Тест 12: лічильники з різним кроком (1 і 2) не рівні.
        [TestMethod]
        public void Equals_DifferentStep_ReturnsFalse()
        {
            // Arrange
            Counter a = new Counter(0, 10, 5, 1);
            Counter b = new Counter(0, 10, 5, 2);

            // Act
            bool actual = a.Equals(b);

            // Assert
            Assert.IsFalse(actual);
        }

        // Тест 13: порівняння лічильника з null повертає false.
        [TestMethod]
        public void Equals_Null_ReturnsFalse()
        {
            // Arrange
            Counter a = new Counter(0, 10, 5, 1);

            // Act
            bool actual = a.Equals(null);

            // Assert
            Assert.IsFalse(actual);
        }

        // Тест 14: (0, 10, 0, 1) після трьох збільшень дорівнює (0, 10, 3, 1).
        [TestMethod]
        public void Equals_AfterIncrements_ReturnsTrue()
        {
            // Arrange
            Counter a = new Counter(0, 10, 0, 1);
            Counter b = new Counter(0, 10, 3, 1);

            // Act
            a.Increment();
            a.Increment();
            a.Increment();
            bool actual = a.Equals(b);

            // Assert
            Assert.IsTrue(actual);
        }

        // Тест 15: ToString для (0, 10, 5, 1) повертає "5 [0; 10], крок 1".
        [TestMethod]
        public void ToString_PositiveValues_ReturnsText()
        {
            // Arrange
            Counter counter = new Counter(0, 10, 5, 1);

            // Act
            string actual = counter.ToString();

            // Assert
            Assert.AreEqual("5 [0; 10], крок 1", actual);
        }

        // Тест 16: ToString для (-20, 20, -4, 4) повертає "-4 [-20; 20], крок 4".
        [TestMethod]
        public void ToString_NegativeValues_ReturnsText()
        {
            // Arrange
            Counter counter = new Counter(-20, 20, -4, 4);

            // Act
            string actual = counter.ToString();

            // Assert
            Assert.AreEqual("-4 [-20; 20], крок 4", actual);
        }
    }
}
