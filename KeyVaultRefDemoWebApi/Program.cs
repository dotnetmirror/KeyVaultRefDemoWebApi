using Microsoft.Extensions.Options;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services
    .AddOptions<ApiClientsOptions>()
    .Bind(builder.Configuration.GetSection(ApiClientsOptions.SectionName))
    //.Validate(o => !string.IsNullOrWhiteSpace(o.ApiBaseUrl), "ApiBaseUrl is required.")
    //.Validate(o => !string.IsNullOrWhiteSpace(o.DefaultConnection), "DefaultConnection is required.")
    .ValidateOnStart();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapGet("/api/values", (IOptions<ApiClientsOptions> options) =>
{
    var hasKeyVaultReference = !string.IsNullOrWhiteSpace(options.Value.ApiBaseUrl) && !string.IsNullOrWhiteSpace(options.Value.DefaultConnection);
    return Results.Ok(new { Configured = hasKeyVaultReference });
});  

app.Run();



public sealed class ApiClientsOptions
{
    public const string SectionName = "ExternalServices";

    public string ApiBaseUrl { get; init; } = string.Empty;

    public string DefaultConnection { get; init; } = string.Empty;
}