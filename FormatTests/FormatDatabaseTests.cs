using AnalaizerClassLibrary;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FormatTests
{
    /// <summary>
    /// Data-driven тест методу Format(), у якому набір вхідних даних та
    /// очікуваних результатів зберігається в базі даних MS SQL Server
    /// (таблиця FormatCases бази CalcTestDB).
    ///
    /// Джерело даних описане в App.config (секція
    /// microsoft.visualstudio.testtools -> dataSources -> FormatCasesDS).
    /// Скрипт створення й наповнення БД — у теці Database\CalcTestDB.sql.
    ///
    /// MSTest виконує тест стільки разів, скільки рядків у таблиці,
    /// підставляючи значення колонок через TestContext.DataRow.
    /// </summary>
    [TestClass]
    public class FormatDatabaseTests
    {
        /// <summary>
        /// Контекст надає доступ до поточного рядка джерела даних (DataRow).
        /// </summary>
        public TestContext TestContext { get; set; }

        [TestInitialize]
        public void Setup()
        {
            AnalaizerClass.ShowMessage = false;
            AnalaizerClass.expression = string.Empty;
        }

        [TestMethod]
        [DataSource("FormatCasesDS")]
        public void Format_FromDatabase_MatchesExpected()
        {
            // Колонки таблиці FormatCases: Id, Input, Expected, Description
            string input = TestContext.DataRow["Input"].ToString();
            string expected = TestContext.DataRow["Expected"].ToString();
            string description = TestContext.DataRow["Description"].ToString();

            AnalaizerClass.expression = input;
            string actual = AnalaizerClass.Format();

            Assert.AreEqual(
                expected,
                actual,
                $"Провалено кейс: \"{description}\" (вхід: \"{input}\")");
        }
    }
}
