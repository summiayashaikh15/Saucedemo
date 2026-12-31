
using Microsoft.Playwright;
using Newtonsoft.Json.Linq;
using Saucedemo;
using System.IO;
using System.Threading.Tasks;

public class ShipmentClass
{
    private readonly IPage _page;

    private readonly ILocator _checkoutButton;
    private readonly ILocator _firstName;
    private readonly ILocator _lastName;
    private readonly ILocator _zipcode;
    private readonly ILocator _continueButton;
    private readonly ILocator _orderNumber;
    private readonly ILocator _finishButton;
    private readonly ILocator _orderConfirmation;

    private readonly string dataFilePath = "Data.json";

    public ShipmentClass(IPage page)
    {
        _page = page;

        _checkoutButton =
            _page.Locator($"#{LocatorClass.CheckoutButton}");

        _firstName =
            _page.Locator($"#{LocatorClass.FirstName}");

        _lastName =
            _page.Locator($"#{LocatorClass.LastName}");

        _zipcode =
            _page.Locator($"#{LocatorClass.Zipcode}");

        _continueButton =
            _page.Locator($"#{LocatorClass.ContinueButton}");

        _orderNumber =
            _page.Locator(LocatorClass.OrderNumber);

        _finishButton =
            _page.Locator($"#{LocatorClass.FinishButton}");

        _orderConfirmation =
            _page.Locator(LocatorClass.OrderConfirmation);
    }

    public async Task ClickCheckout()
    {
        await _checkoutButton.ClickAsync();

        await _page.ScreenshotAsync(
            new() { Path = "checkout-page.png" });
    }

    public async Task EnterShipmentDetails()
    {
        var jsonData = JObject.Parse(
            File.ReadAllText(dataFilePath));

        string firstName =
            jsonData["firstname"]!.ToString();

        string lastName =
            jsonData["lastname"]!.ToString();

        string zipcode =
            jsonData["zipcode"]!.ToString();

        await _firstName.FillAsync(firstName);
        await _lastName.FillAsync(lastName);
        await _zipcode.FillAsync(zipcode);

        await _continueButton.ClickAsync();

        await _page.ScreenshotAsync(
            new() { Path = "shipment-details.png" });
    }

    public async Task VerifyOrderNumber()
    {
        var jsonData = JObject.Parse(
            File.ReadAllText(dataFilePath));

        string expectedOrderNumber =
            jsonData["orderNumber"]!.ToString();

        string actualOrderNumber =
            await _orderNumber.InnerTextAsync();

        if (!actualOrderNumber.Contains(expectedOrderNumber))
        {
            throw new System.Exception(
                "Order number does not match!");
        }
    }

    public async Task FinishOrder()
    {
        await _finishButton.ClickAsync();

        await _page.ScreenshotAsync(
            new() { Path = "order-completed.png" });
    }

    public async Task VerifyOrderConfirmation()
    {
        var jsonData = JObject.Parse(
            File.ReadAllText(dataFilePath));

        string expectedText =
            jsonData["orderconfirmationtext"]!.ToString();

        await _orderConfirmation.WaitForAsync();

        string actualText =
            await _orderConfirmation.InnerTextAsync();

        if (actualText != expectedText)
        {
            throw new System.Exception(
                "Order confirmation text does not match!");
        }
    }
}
