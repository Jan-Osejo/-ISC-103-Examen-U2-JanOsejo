using CalculadoraRpn.API.Dtos.Common;
using Microsoft.AspNetCore.Mvc;
using CalculadoraRpn.API.Operators;
using CalculadoraRpn.API.Services;
using CalculadoraRpn.API.Database;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errores = context.ModelState.Values
            .SelectMany(valor => valor.Errors)
            .Select(error => error.ErrorMessage)
            .ToList();

        return new BadRequestObjectResult(new ResponseDto<List<string>>
        {
            StatusCode = 400,
            Status = false,
            Message = "Error de validación",
            Data = errores
        });
    };
});
builder.Services.AddOpenApi();

builder.Services.AddDbContext<CalculadoraDbContext>(options =>
options.UseSqlite(builder.Configuration.GetConnectionString("CalculadoraConnection")));

builder.Services.AddSingleton<IOperador, Suma>();
builder.Services.AddSingleton<IOperador, Resta>();
builder.Services.AddSingleton<IOperador, Multiplicacion>();
builder.Services.AddSingleton<IOperador, Division>();
builder.Services.AddSingleton<IOperador, Potencia>();

builder.Services.AddSingleton<IRpnService, RpnService>();

builder.Services.AddScoped<IOperacionService, OperacionService>();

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
