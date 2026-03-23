using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Diagnostics;
using System.Threading;

namespace FirstProgram
{
    [TestFixture]
    public class FirstTestScripts
    {
        IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver(ChromeDriverService.CreateDefaultService());
            driver.Manage().Window.Maximize();
        }

        [Test]
        [Category("Chrome")]
       
        public void Test1()
        {
            driver.Navigate().GoToUrl("https://www.google.com/");
            driver.FindElement(By.Name("q")).SendKeys("CPSAT");
            driver.FindElement(By.Name("q")).SendKeys(Keys.Enter);

            Thread.Sleep(4000);

            string title = driver.Title;

            Assert.That(title, Does.Contain("CPSAT"));
            Trace.WriteLine(title);

        }
        [TearDown]
        public void Clean()
        {
            driver.Quit();
        }
    }
}