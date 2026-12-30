
using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Api_Testing
{
    public class Patch_Api
    {
        [Test]
        public async Task APITest_patchResponse()
        {
            var playwright = await Playwright.CreateAsync();

            await using var browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

            var page = await browser.NewPageAsync();

            // API URL
            string API_URL = "http://localhost:3000/players/4";

            // PATCH updates only one field
            var response = await page.APIRequest.PatchAsync(
                API_URL,
                new APIRequestContextOptions
                {
                    DataObject = new
                    {
                        name = "Saim Ayub"
                    }
                });

            // Response status validation
            Assert.That(response.Status, Is.EqualTo(200));

            // Response body validation
            string responseBody = await response.TextAsync();

            Assert.That(responseBody, Does.Contain("Saim Ayub"));

            await page.CloseAsync();
            playwright.Dispose();
        }
    }
}
