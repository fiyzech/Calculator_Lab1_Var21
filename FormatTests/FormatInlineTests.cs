using System;
using AnalaizerClassLibrary;
using ErrorLibrary;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FormatTests
{
    /// <summary>
    /// Модульні тести методу AnalaizerClass.Format() (варіант 21).
    ///
    /// Метод Format():
    ///   1) видаляє всі пробіли;
    ///   2) перевіряє довжину виразу (Error 07);
    ///   3) повертає "" для порожнього виразу;
    ///   4) шукає невідомі символи (Error 02);
    ///   5) перевіряє коректність першого символу (Error 03);
    ///   6) перевіряє коректність останнього символу (Error 05);
    ///   7) у головному циклі перевіряє допустимість пар сусідніх символів
    ///      (Error 01 / Error 04 / Error 03 / Error 05);
    ///   8) повертає нормалізований вираз, якщо помилок немає.
    ///
    /// Цей клас дублює набір даних inline через [DataRow] — тести проходять
    /// навіть без підключення до БД і гарантують максимальне покриття гілок.
    /// Аналогічний набір, що читається з MS SQL Server, — у FormatDatabaseTests.
    /// </summary>
    [TestClass]
    public class FormatInlineTests
    {
        /// <summary>
        /// Перед кожним тестом приводимо статичний стан класу до відомого,
        /// оскільки expression і ShowMessage — статичні поля.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            AnalaizerClass.ShowMessage = false;
            AnalaizerClass.expression = string.Empty;
        }

        private static string Format(string input)
        {
            AnalaizerClass.expression = input;
            return AnalaizerClass.Format();
        }

        // ---------- КОРЕКТНІ ВИРАЗИ (повертається нормалізований рядок) ----------

        [DataTestMethod]
        [DataRow("2+2", "2+2")]
        [DataRow("2 + 2", "2+2")]                 // пробіли прибираються
        [DataRow("   10   -   5   ", "10-5")]     // багато пробілів
        [DataRow("(2+3)*4", "(2+3)*4")]
        [DataRow("2%3", "2%3")]                    // остача (mod = '%')
        [DataRow("2*3%4", "2*3%4")]
        [DataRow("m5", "m5")]                      // унарний мінус + число
        [DataRow("p5", "p5")]                      // унарний плюс + число
        [DataRow("(m5+3)", "(m5+3)")]              // унарний після дужки
        [DataRow("((2+3))", "((2+3))")]            // вкладені дужки
        [DataRow("2+3-4*5/6", "2+3-4*5/6")]        // усі бінарні оператори
        public void Format_ValidExpression_ReturnsNormalized(string input, string expected)
        {
            Assert.AreEqual(expected, Format(input));
        }

        [TestMethod]
        public void Format_EmptyString_ReturnsEmpty()
        {
            Assert.AreEqual(string.Empty, Format(string.Empty));
        }

        [TestMethod]
        public void Format_OnlySpaces_ReturnsEmpty()
        {
            Assert.AreEqual(string.Empty, Format("     "));
        }

        // ---------- ПОМИЛКИ ----------

        [TestMethod]
        public void Format_TooLongExpression_ReturnsError07()
        {
            // 65537 цифр > MAX_LENGHT_EXPRESSION (65536)
            string longExpr = new string('1', 65537);
            Assert.AreEqual("&" + ErrorsExpression.ERROR_07, Format(longExpr));
        }

        [DataTestMethod]
        [DataRow("2a3", 1)]   // невідомий символ 'a' на позиції 1
        [DataRow("2#2", 1)]   // невідомий символ '#'
        [DataRow("12x", 2)]   // невідомий символ 'x' на позиції 2
        public void Format_UnknownSymbol_ReturnsError02(string input, int pos)
        {
            string expected = "&" + ErrorsExpression.GetFullStringError(ErrorsExpression.ERROR_02, pos);
            Assert.AreEqual(expected, Format(input));
        }

        [DataTestMethod]
        [DataRow(")2+2")]     // вираз починається з ')'
        [DataRow("*2")]       // вираз починається з бінарного оператора
        [DataRow("%5")]       // вираз починається з '%'
        public void Format_BadStartSymbol_ReturnsError03(string input)
        {
            Assert.AreEqual("&" + ErrorsExpression.ERROR_03, Format(input));
        }

        [DataTestMethod]
        [DataRow("2+")]       // закінчується оператором
        [DataRow("2m")]       // закінчується унарним оператором
        [DataRow("5p")]       // закінчується унарним оператором
        public void Format_BadEndSymbol_ReturnsError05(string input)
        {
            Assert.AreEqual("&" + ErrorsExpression.ERROR_05, Format(input));
        }

        [DataTestMethod]
        [DataRow("2(3)", 1)]  // цифра, за якою йде '('
        [DataRow("7p3", 1)]   // цифра, за якою йде унарний 'p'
        [DataRow("9m1", 1)]   // цифра, за якою йде унарний 'm'
        public void Format_DigitFollowedByBracketOrUnary_ReturnsError01(string input, int pos)
        {
            string expected = "&" + ErrorsExpression.GetFullStringError(ErrorsExpression.ERROR_01, pos);
            Assert.AreEqual(expected, Format(input));
        }

        [DataTestMethod]
        [DataRow("2+*3", 2)]  // два оператори підряд
        [DataRow("2*/3", 2)]
        [DataRow("2%-3", 2)]  // '%' та '-' підряд
        public void Format_TwoOperatorsInRow_ReturnsError04(string input, int pos)
        {
            string expected = "&" + ErrorsExpression.GetFullStringError(ErrorsExpression.ERROR_04, pos);
            Assert.AreEqual(expected, Format(input));
        }

        [DataTestMethod]
        [DataRow("2+)")]      // оператор, за яким йде недопустимий символ
        [DataRow("(+2)")]     // '(' , за якою йде оператор
        [DataRow("()")]       // '(' , за якою йде ')'
        [DataRow("(2)3")]     // ')' , за якою йде цифра
        [DataRow("(m)")]      // унарний, за яким йде ')'
        [DataRow("m+2")]      // унарний, за яким йде оператор
        [DataRow("mm2")]      // унарний, за яким йде унарний
        public void Format_InvalidNeighbour_ReturnsError03(string input)
        {
            Assert.AreEqual("&" + ErrorsExpression.ERROR_03, Format(input));
        }
    }
}
