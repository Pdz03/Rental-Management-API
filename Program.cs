using Microsoft.EntityFrameworkCore;
using RentalManagementApi.Data;
using RentalManagementApi.Models;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.MapGet("/", () => "Rental Management API berjalan.");

app.MapGet("/api/mobils", async (AppDbContext db) =>
{
    var mobils = await db.Mobils
        .OrderByDescending(m => m.Id)
        .ToListAsync();

    return Results.Ok(mobils);
});

app.MapGet("/api/mobils/{id:int}", async (int id, AppDbContext db) =>
{
    var mobil = await db.Mobils.FindAsync(id);

    if (mobil is null)
    {
        return Results.NotFound(new
        {
            message = "Mobil tidak ditemukan."
        });
    }

    return Results.Ok(mobil);
});

app.MapPost("/api/mobils", async (Mobil input, AppDbContext db) =>
{
    bool nomorPolisiSudahAda = await db.Mobils
        .AnyAsync(m => m.NomorPolisi == input.NomorPolisi);

    if (nomorPolisiSudahAda)
    {
        return Results.BadRequest(new
        {
            message = "Nomor polisi sudah terdaftar."
        });
    }

    var mobil = new Mobil
    {
        NomorPolisi = input.NomorPolisi,
        Merk = input.Merk,
        Tipe = input.Tipe,
        HargaSewaPerHari = input.HargaSewaPerHari,
        IsAvailable = input.IsAvailable
    };

    db.Mobils.Add(mobil);
    await db.SaveChangesAsync();

    return Results.Created($"/api/mobils/{mobil.Id}", mobil);
});

app.MapPut("/api/mobils/{id:int}", async (int id, Mobil input, AppDbContext db) =>
{
    var mobil = await db.Mobils.FindAsync(id);

    if (mobil is null)
    {
        return Results.NotFound(new
        {
            message = "Mobil tidak ditemukan."
        });
    }

    mobil.NomorPolisi = input.NomorPolisi;
    mobil.Merk = input.Merk;
    mobil.Tipe = input.Tipe;
    mobil.HargaSewaPerHari = input.HargaSewaPerHari;
    mobil.IsAvailable = input.IsAvailable;

    await db.SaveChangesAsync();

    return Results.Ok(mobil);
});

app.MapDelete("/api/mobils/{id:int}", async (int id, AppDbContext db) =>
{
    var mobil = await db.Mobils.FindAsync(id);

    if (mobil is null)
    {
        return Results.NotFound(new
        {
            message = "Mobil tidak ditemukan."
        });
    }

    db.Mobils.Remove(mobil);
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        message = "Mobil berhasil dihapus."
    });
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
