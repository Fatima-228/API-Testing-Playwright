
using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Api_Testing
{
    public class Put_Api
    {
        [Test]
        public async Task APITest_putResponse()
        {
            var playwright = await Playwright.CreateAsync();

            await using var browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

            var page = await browser.NewPageAsync();

            string API_URL = "http://localhost:3000/players/3";

            var response = await page.APIRequest.PutAsync(
                API_URL,
                new APIRequestContextOptions
                {
                    DataObject = new
                    {
                        id = "3",
                        name = "This is the football guy",
                        sport = "Football"
                    }
                });

            Assert.That(response.Status, Is.EqualTo(200));

            string responseBody = await response.TextAsync();

            Assert.That(responseBody, Does.Contain("This is the football guy"));

            await page.CloseAsync();
            playwright.Dispose();
        }
    }
}
