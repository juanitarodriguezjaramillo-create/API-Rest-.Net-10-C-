using System.Text.Json.Serialization;
using JobsApi.Data;
using JobsApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.AllowReadingFromString);

builder.Services.AddSingleton<Database>();
builder.Services.AddScoped<JobRepository>();

var app = builder.Build();

app.MapControllers();

app.Run();