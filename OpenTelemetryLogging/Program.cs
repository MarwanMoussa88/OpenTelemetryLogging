using Microsoft.AspNetCore.Mvc;
using OpenTelemetryLogging.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.RegisterServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    //app.UseDeveloperExceptionPage();
}
else
    app.UseExceptionHandler("/error");

app.UseHttpLogging();


app.UseHttpsRedirection();

app.UseCors();

app.UseAuthorization();

app.UseStatusCodePages();

app.MapPost("api/Log", ([FromQuery] int Id) =>
{
    return new Random().Next();
});

app.MapGet("Test", () =>
{
    throw new Exception();
});

app.Run();

