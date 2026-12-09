using System;
using System.Threading;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace gulsat_test
{
    [TestFixture]
    public class wiki_test
    {
        IWebDriver webDriver;

        [SetUp]
        public void StartBrowser()
        {
            webDriver = new ChromeDriver();
            webDriver.Manage().Window.Maximize();
        }

        [Test]
        public void Test1_TitleAndVisibility()
        {
            webDriver.Url = "https://ru.wikipedia.org/";
            Assert.That(webDriver.Title, Does.Contain("Википедия"));

            IWebElement logo = webDriver.FindElement(By.XPath("//img[@class='mw-logo-icon']"));
            Assert.That(logo.Displayed, Is.True);
        }

        [Test]
        public void Test2_LinkNavigation()
        {
            webDriver.Url = "https://ru.wikipedia.org/";
            Thread.Sleep(1500);
            IWebElement loginLink = webDriver.FindElement(By.XPath("//li[@id='pt-login-2']//a | //li[@id='pt-login']//a"));
            loginLink.Click();
            Thread.Sleep(1500);
            Assert.That(webDriver.Title, Does.Contain("Войти"));
        }

        [Test]
        public void Test3_SearchInputAndButton()
        {
            webDriver.Url = "https://ru.wikipedia.org/";
            Thread.Sleep(1500);

            IWebElement searchBox = webDriver.FindElement(By.XPath("//input[@name='search']"));
            searchBox.SendKeys("Docker");
            Thread.Sleep(1000);

            IWebElement searchButton = webDriver.FindElement(By.XPath("//form[@id='searchform']//button"));
            searchButton.Click();

            Thread.Sleep(2500);
            Assert.That(webDriver.Title, Does.Contain("Docker"));
        }

        [TearDown]
        public void TestEnd()
        {
            webDriver.Quit();
        }
    }
}
