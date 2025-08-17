using FoodprintEstimator.Services;
using OpenAI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Add OpenAI client as Singleton
builder.Services.AddSingleton<OpenAIClient>(sp =>
{
    var apiKey = builder.Configuration["OpenAI:ApiKey"];
    Console.WriteLine($"OpenAI API Key configured: {!string.IsNullOrEmpty(apiKey)}");
    if (string.IsNullOrEmpty(apiKey))
    {
        Console.WriteLine("WARNING: OpenAI API Key is missing!");
    }
    return new OpenAIClient(apiKey);
});

builder.Services.AddSingleton<IngredientService>();
builder.Services.AddSingleton<CarbonService>();
builder.Services.AddSingleton<VisionService>();


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
