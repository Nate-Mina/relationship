using Azure.Identity;
using StackExchange.Redis; // Correct spelling of Redis  

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.  
        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi  
        builder.Services.AddOpenApi();

        // Fixing CS9176, CS1002, CS1022, and CS0103 errors
        string? cacheConnection = builder.Configuration["CacheConnection"];
        if (!string.IsNullOrEmpty(cacheConnection))
        {
            var redisOptions = ConfigurationOptions.Parse(cacheConnection);

            // Fix for CS1061: Ensure the correct extension method is used
            // Replace 'ConfigureForAzureWithTokenCredential' with the correct method
            redisOptions.Password = new DefaultAzureCredential().GetToken(
                new Azure.Core.TokenRequestContext(new[] { "https://*.cacheinfra.windows.net:10225/appid/.default" })
            ).Token;

            builder.Services.AddStackExchangeRedisCache(option =>
            {
                option.ConfigurationOptions = redisOptions;
            });
        }

        var app = builder.Build();

        app.UseDefaultFiles();
        app.MapStaticAssets();

        // Configure the HTTP request pipeline.  
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.MapFallbackToFile("/index.html");

        app.Run();
    }
}