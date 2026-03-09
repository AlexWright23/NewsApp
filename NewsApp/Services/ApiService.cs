using NewsApp.Models;
using Newtonsoft.Json;

namespace NewsApp.Services
{
    public class ApiService
    {
        private const string ApiKey = "2d4c4dde72ac97185d46d72e2d2eda49";

        public async Task<Root?> GetNews(string categoryName)
        {
            var httpClient = new HttpClient();

            string url =
                $"https://gnews.io/api/v4/top-headlines?category={categoryName.ToLower()}&lang=en&country=us&max=10&apikey={ApiKey}";

            var response = await httpClient.GetAsync(url);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"GNews error {response.StatusCode}: {responseBody}");
            }

            return JsonConvert.DeserializeObject<Root>(responseBody);
        }
    }
}