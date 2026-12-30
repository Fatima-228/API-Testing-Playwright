
using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Api_Testing
{
    public class Delete_Api
    {
        [Test]
        public async Task APITest_deleteResponse()
        {
            var playwright = await Playwright.CreateAsync();

            await using var browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

            var page = await browser.NewPageAsync();

            string API_URL = "http://localhost:3000/players/25";

            var response = await page.APIRequest.DeleteAsync(API_URL);

            Assert.That(response.Status, Is.EqualTo(200));

            var responseBody = await page.APIRequest.GetAsync(API_URL);

            Assert.That(responseBody.Status, Is.EqualTo(404));

            await page.CloseAsync();
            playwright.Dispose();
        }
    }
}
