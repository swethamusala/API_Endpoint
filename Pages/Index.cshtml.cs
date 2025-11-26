using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;

public class IndexModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public IndexModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public string Result { get; set; }

    //Handler code
    public void OnGetConvert(string value)
    {
        var client = _httpClientFactory.CreateClient("MyClient");
        var response = client.GetAsync($"/convertTest?value={value}").Result;
        if (response.IsSuccessStatusCode)
        {
            Result = response.Content.ReadAsStringAsync().Result;
        }
        else
        {
            Result = "Invalid input. Please enter a valid word.";
        }
    }
}
