using UnleashSolution.Library;
using UnleashSolution.NetApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddBizayUnleash(
    new BizayUnleashContextProvider(),
    options =>
    {
        options.Environment = builder.Configuration["BizayUnleash:Environment"];
        options.AppName = builder.Configuration["BizayUnleash:AppName"];
        options.ApiUrl = builder.Configuration["BizayUnleash:ApiUrl"];
        options.ApiToken = builder.Configuration["BizayUnleash:ApiToken"];
        options.FetchIntervalSeconds = int.Parse(builder.Configuration["BizayUnleash:FetchIntervalSeconds"] ?? "15");
        options.SynchronousInitialization = bool.Parse(builder.Configuration["BizayUnleash:SynchronousInitialization"] ?? "false");
    });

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