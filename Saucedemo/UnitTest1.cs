
using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Saucedemo
{
    public class Tests
    {
        [Test]
        public async Task Test01()
        {
            var playwright = await Playwright.CreateAsync();

            var browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

            var page = await browser.NewPageAsync();

            var loginPage = new LoginPage(page);

            await loginPage.NavigateToURL();
            await loginPage.ValidLogin();

            await browser.CloseAsync();
            playwright.Dispose();
        }

        [Test]
        public async Task Test02()
        {
            var playwright = await Playwright.CreateAsync();

            var browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

            var page = await browser.NewPageAsync();

            var loginPage = new LoginPage(page);

            await loginPage.NavigateToURL();
            await loginPage.InValidLogin();

            await browser.CloseAsync();
            playwright.Dispose();
        }

        [Test]
        public async Task Test03()
        {
            var playwright = await Playwright.CreateAsync();

            var browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

            var page = await browser.NewPageAsync();

            var loginPage = new LoginPage(page);
            var productPage = new ProductClass(page);

            await loginPage.NavigateToURL();
            await loginPage.ValidLogin();

            await productPage.VerifyProductPage();
            await productPage.AddProductsToCart();
            await productPage.OpenCart();

            await browser.CloseAsync();
            playwright.Dispose();
        }

        [Test]
        public async Task Test04()
        {
            var playwright = await Playwright.CreateAsync();

            var browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

            var page = await browser.NewPageAsync();

            var loginPage = new LoginPage(page);
            var productPage = new ProductClass(page);

            await loginPage.NavigateToURL();
            await loginPage.ValidLogin();

            await productPage.VerifyProductPage();
            await productPage.AddProductsToCart();
            await productPage.OpenCart();

            var shipmentPage = new ShipmentClass(page);

            await shipmentPage.ClickCheckout();
            await shipmentPage.EnterShipmentDetails();

            await shipmentPage.FinishOrder();
            await shipmentPage.VerifyOrderConfirmation();

            await browser.CloseAsync();
            playwright.Dispose();
        }
    }
}
