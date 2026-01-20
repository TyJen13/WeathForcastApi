using WeatherApi.DataLayer;
using WeatherApi.Options;
using WeatherApi.Services;
using WeatherApi.WebApiEndpoints;

var builder = WebApplication.CreateBuilder(args);

// Configure strongly-typed options
builder.Services.Configure<WeatherApiSettings>(
    builder.Configuration.GetSection(WeatherApiSettings.SectionName)
);

builder.Services.AddScoped<IWeatherStore,  WeatherStore>();
builder.Services.AddScoped<IWeatherService, WeatherService>();

// Add services to the container.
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

app.MapWeatherEndpoints();

app.Run();
