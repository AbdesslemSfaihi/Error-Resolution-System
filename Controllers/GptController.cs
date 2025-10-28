using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Mvc;
using InternshipMonitoringProject.Models;
using Newtonsoft.Json;

public class GptController : Controller
{
    private const string GptApiUrl = "https://api.openai.com/v1/completions";
    private static readonly string GptApiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
    // Replace this with your actual API key

    [HttpPost]
    public async Task<string> GetGptSolution(string error)
    {
        string gptSolution = await GetGptCompletion(error);

        return gptSolution;
    }

    private async Task<string> GetGptCompletion(string input)
    {
        using (var httpClient = new HttpClient())
        {
            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {GptApiKey}");

            var requestBody = new
            {
                prompt = input,
                max_tokens = 150 // Adjust the value as needed to control the response length
            };

            var response = await httpClient.PostAsJsonAsync(GptApiUrl, requestBody);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            dynamic jsonResponse = JsonConvert.DeserializeObject(responseContent);
            return jsonResponse.choices[0].text;
        }
    }
}
