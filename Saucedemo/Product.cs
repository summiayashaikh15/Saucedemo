
using Microsoft.Playwright;
using Newtonsoft.Json.Linq;
using Saucedemo;
using System.IO;
using System.Threading.Tasks;

public class ProductClass
{
    private readonly IPage _page;

    private readonly ILocator _product1;
    private readonly ILocator _product2;
    private readonly ILocator _product3;
    private readonly ILocator _cartLink;
    private readonly ILocator _expectedProductText;

    private readonly string dataFilePath = "Data.json";

    public ProductClass(IPage page)
    {
        _page = page;

        _product1 = _page.Locator($"#{LocatorClass.Product1}");
        _product2 = _page.Locator($"#{LocatorClass.Product2}");
        _product3 = _page.Locator($"#{LocatorClass.Product3}");

        _cartLink = _page.Locator(".shopping_cart_link");

        _expectedProductText =
            _page.Locator(LocatorClass.ExpectedProductText);
    }

    public async Task VerifyProductPage()
    {
        var jsonData = JObject.Parse(
            File.ReadAllText(dataFilePath));

        string expectedText =
            jsonData["producttext"]!.ToString();

        await _expectedProductText.WaitForAsync();

        string actualText =
            await _expectedProductText.InnerTextAsync();

        if (actualText != expectedText)
        {
            throw new System.Exception("Product page text does not match!");
        }

        await _page.ScreenshotAsync(
            new() { Path = "product-page.png" });
    }

    public async Task AddProductsToCart()
    {
        await _product1.ClickAsync();
        await _product2.ClickAsync();
        await _product3.ClickAsync();

        await _page.ScreenshotAsync(
            new() { Path = "products-added.png" });
    }

    public async Task OpenCart()
    {
        await _cartLink.ClickAsync();

        await _page.ScreenshotAsync(
            new() { Path = "shopping-cart.png" });
    }
}

