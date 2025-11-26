using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Configure services
builder.Services.AddRazorPages();
builder.Services.AddHttpClient("MyClient", client =>
{
    client.BaseAddress = new Uri("http://localhost:5043");
});
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    //app.UseHsts();
}

//app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Map Razor Pages
app.MapRazorPages();

// API endpoint
app.MapGet("/convertTest", (string value, ILogger<Program> logger) =>
{
    
    if (long.TryParse(value, out long number))
    {
        var result = ConvertToWords(number);
        logger.LogInformation("Converted number to words: {Result}", result);
        return Results.Ok(result);
    }
    else
    {
        int convertedNumber = ConvertToNumber(value);
        if (convertedNumber == -1)
        {
            logger.LogWarning("Invalid input received: {Value}", value);
            return Results.BadRequest("Invalid input. Please enter a valid word.");
        }
        else
        {
            logger.LogInformation("Converted words to number: {Result}", convertedNumber);
            return Results.Ok(convertedNumber.ToString());
        }
    }
});

app.Run();

// Conversion functions
string ConvertToWords(long number)
{
    string[] single = { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine" };
    string[] doubleDigits = { "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
    string[] multiples = { "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

    if (number < 10)
        return single[number];
    else if (number < 20)
        return doubleDigits[number - 10];
    else if (number < 100)
        return multiples[number / 10 - 2] + (number % 10 > 0 ? " " + single[number % 10] : "");

    return ""; 
}

static int ConvertToNumber(string text)
{
    var singleDict = new Dictionary<string, int>
{
    { "Zero", 0 }, { "One", 1 }, { "Two", 2 }, { "Three", 3 }, { "Four", 4 },
    { "Five", 5 }, { "Six", 6 }, { "Seven", 7 }, { "Eight", 8 }, { "Nine", 9 }
};

var doubleDigitsDict = new Dictionary<string, int>
{
    { "Ten", 10 }, { "Eleven", 11 }, { "Twelve", 12 }, { "Thirteen", 13 }, { "Fourteen", 14 },
    { "Fifteen", 15 }, { "Sixteen", 16 }, { "Seventeen", 17 }, { "Eighteen", 18 }, { "Nineteen", 19 }
};

var multiplesDict = new Dictionary<string, int>
{
    { "Twenty", 20 }, { "Thirty", 30 }, { "Forty", 40 }, { "Fifty", 50 },
    { "Sixty", 60 }, { "Seventy", 70 }, { "Eighty", 80 }, { "Ninety", 90 }
};

string[] words = text.Split(' ');
    int number = 0;

    foreach (string word in words)
    {
        string convertedWord = char.ToUpper(word[0]) + word.Substring(1).ToLower();

        if (singleDict.ContainsKey(convertedWord))
            number += singleDict[convertedWord];
        else if (doubleDigitsDict.ContainsKey(convertedWord))
            number += doubleDigitsDict[convertedWord];
        else if (multiplesDict.ContainsKey(convertedWord))
            number += multiplesDict[convertedWord];
        else
            return -1; 
    }

    return number;
}
