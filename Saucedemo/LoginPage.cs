
using Microsoft.Playwright;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Threading.Tasks;
using NUnit.Framework;

namespace Saucedemo
{
    public class LoginPage
    {
        IPage _page;
        ILocator _userName;
        ILocator _password;
        ILocator _loginButton;

        private readonly string dataFilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data.json");

        public LoginPage(IPage page)
        {
            _page = page;

            _userName = _page.Locator("#user-name");
            _password = _page.Locator("#password");
            _loginButton = _page.Locator("#login-button");
        }

        private JObject GetData()
        {
            if (!File.Exists(dataFilePath))
            {
                throw new FileNotFoundException(
                    "Data.json was not found. Make sure it is copied to the output directory.",
                    dataFilePath);
            }

            return JObject.Parse(File.ReadAllText(dataFilePath));
        }

        public async Task NavigateToURL()
        {
            var jsonData = GetData();
            string url = jsonData["url"]?.ToString();

            await _page.GotoAsync(url);
        }

        public async Task ValidLogin()
        {
            var jsonData = GetData();

            string user = jsonData["username"]?.ToString();
            string passcode = jsonData["password"]?.ToString();

            await _userName.FillAsync(user);
            await _password.FillAsync(passcode);
            await _loginButton.ClickAsync();

            Assert.That(
                await _page.InnerTextAsync(LocatorClass.ExpectedProductText),
                Is.EqualTo("Products"));

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SuccessfulLogin.png"),
                FullPage = true
            });
        }

        public async Task InValidLogin()
        {
            var jsonData = GetData();

            string user = jsonData["username"]?.ToString();
            string invalidPasscode = jsonData["invalidpassword"]?.ToString();
            string invalidMessage = jsonData["invaliderrormessage"]?.ToString();

            await _userName.FillAsync(user);
            await _password.FillAsync(invalidPasscode);
            await _loginButton.ClickAsync();

            Assert.That(
                await _page.InnerTextAsync(LocatorClass.ExpectedInvalidMessageText),
                Is.EqualTo(invalidMessage));

            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "InvalidLogin.png"),
                FullPage = true
            });
        }
    }
}
