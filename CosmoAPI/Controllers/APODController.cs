using Microsoft.AspNetCore.Mvc;

namespace CosmoAPI.Controllers;

[ApiController]
[Route("apod")]
public class APODController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public APODController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    [HttpGet("today")]
    public async Task<IActionResult> GetToday()
    {
        // Important: run the commands below for storing API key the proper way beforehand
        // dotnet user-secrets init
        // dotnet user-secrets set "NasaApiKey" "your_key_here"
        // PS: I know this comments should not be here / are not elegant, but I keep them, for future references
        var apiKey = _configuration["NasaApiKey"];
        var today = DateTime.UtcNow.ToString("yyyy-MM-dd");

        var url = $"https://api.nasa.gov/planetary/apod?api_key={apiKey}&date={today}&thumbs=True";

        var client = _httpClientFactory.CreateClient();
        var response = await client.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            return StatusCode((int)response.StatusCode, "Error calling NASA API");
        }

        var content = await response.Content.ReadAsStringAsync();

        return Content(content, "application/json");
    }
    
    [HttpGet("photos")]
    public async Task<IActionResult> Get()
    {
        var apiKey = _configuration["NasaApiKey"];
        var today = "2026-07-10";

        var url = $"https://api.nasa.gov/planetary/apod?api_key={apiKey}&date={today}&thumbs=True";

        var client = _httpClientFactory.CreateClient();
        var response = await client.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            return StatusCode((int)response.StatusCode, "Error calling NASA API");
        }

        var content = await response.Content.ReadAsStringAsync();

        return Content(content, "application/json");
    }
}
