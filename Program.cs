using EncryptionPOC.Interfaces;
using EncryptionPOC.Services;
using EncryptionPOC.Services.EncryptionTypes;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IEncryptionStrategyManager, EncryptionStrategyManager>();
builder.Services.AddScoped<IEncryptionStrategy, SingleAesGcmStrategy>();
builder.Services.AddScoped<IEncryptionStrategy, AesGcmWithHashStrategy>();
builder.Services.AddScoped<IEncryptionStrategy, EnvelopeEncryptionStrategy>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
