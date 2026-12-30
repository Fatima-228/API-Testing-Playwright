
using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Api_Testing
{
    public class Get_Api
    {
        [Test]
        public async Task APITest_GetResponse()
        {
            var playwright = await Playwright.CreateAsync();

            await using var browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

            var page = await browser.NewPageAsync();

            // API URL
            string API_URL = "http://localhost:3000/players/2";

            // GET API Response
            var response = await page.APIRequest.GetAsync(API_URL);

            // Status Code Validation
            Assert.That(response.Status, Is.EqualTo(200));

            // Response Body Validation
            string responseBody = await response.TextAsync();

            Assert.That(responseBody, Does.Contain("Babar Azam"));

            await page.CloseAsync();
            playwright.Dispose();
        }
    }
}
