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

app.MapGet("/api/customers", async (AppDbContext db) =>
{
    var customers = await db.Customers
        .OrderByDescending(c => c.Id)
        .ToListAsync();

    return Results.Ok(customers);
});

app.MapGet("/api/customers/{id:int}", async (int id, AppDbContext db) =>
{
    var customer = await db.Customers.FindAsync(id);

    if (customer is null)
    {
        return Results.NotFound(new
        {
            message = "Customer tidak ditemukan."
        });
    }

    return Results.Ok(customer);
});

app.MapPost("/api/customers", async (Customer input, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(input.Nama))
    {
        return Results.BadRequest(new
        {
            message = "Nama customer wajib diisi."
        });
    }

    if (string.IsNullOrWhiteSpace(input.NomorTelepon))
    {
        return Results.BadRequest(new
        {
            message = "Nomor telepon wajib diisi."
        });
    }

    var customer = new Customer
    {
        Nama = input.Nama,
        NomorTelepon = input.NomorTelepon,
        Alamat = input.Alamat
    };

    db.Customers.Add(customer);
    await db.SaveChangesAsync();

    return Results.Created($"/api/customers/{customer.Id}", customer);
});

app.MapPut("/api/customers/{id:int}", async (int id, Customer input, AppDbContext db) =>
{
    var customer = await db.Customers.FindAsync(id);

    if (customer is null)
    {
        return Results.NotFound(new
        {
            message = "Customer tidak ditemukan."
        });
    }

    customer.Nama = input.Nama;
    customer.NomorTelepon = input.NomorTelepon;
    customer.Alamat = input.Alamat;

    await db.SaveChangesAsync();

    return Results.Ok(customer);
});

app.MapDelete("/api/customers/{id:int}", async (int id, AppDbContext db) =>
{
    var customer = await db.Customers.FindAsync(id);

    if (customer is null)
    {
        return Results.NotFound(new
        {
            message = "Customer tidak ditemukan."
        });
    }

    db.Customers.Remove(customer);
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        message = "Customer berhasil dihapus."
    });
});

app.MapGet("/api/rentals", async (AppDbContext db) =>
{
    var rentals = await db.RentalTransactions
        .Include(r => r.Mobil)
        .Include(r => r.Customer)
        .OrderByDescending(r => r.Id)
        .ToListAsync();

    return Results.Ok(rentals);
});

app.MapGet("/api/rentals/{id:int}", async (int id, AppDbContext db) =>
{
    var rental = await db.RentalTransactions
        .Include(r => r.Mobil)
        .Include(r => r.Customer)
        .FirstOrDefaultAsync(r => r.Id == id);

    if (rental is null)
    {
        return Results.NotFound(new
        {
            message = "Transaksi rental tidak ditemukan."
        });
    }

    return Results.Ok(rental);
});

app.MapPost("/api/rentals", async (RentalTransaction input, AppDbContext db) =>
{
    var mobil = await db.Mobils.FindAsync(input.MobilId);

    if (mobil is null)
    {
        return Results.BadRequest(new
        {
            message = "Mobil tidak ditemukan."
        });
    }

    if (!mobil.IsAvailable)
    {
        return Results.BadRequest(new
        {
            message = "Mobil sedang tidak tersedia."
        });
    }

    var customer = await db.Customers.FindAsync(input.CustomerId);

    if (customer is null)
    {
        return Results.BadRequest(new
        {
            message = "Customer tidak ditemukan."
        });
    }

    if (input.TanggalSelesai <= input.TanggalMulai)
    {
        return Results.BadRequest(new
        {
            message = "Tanggal selesai harus lebih besar dari tanggal mulai."
        });
    }

    int jumlahHari = (input.TanggalSelesai.Date - input.TanggalMulai.Date).Days;

    if (jumlahHari <= 0)
    {
        jumlahHari = 1;
    }

    var rental = new RentalTransaction
    {
        MobilId = input.MobilId,
        CustomerId = input.CustomerId,
        TanggalMulai = input.TanggalMulai,
        TanggalSelesai = input.TanggalSelesai,
        JumlahHari = jumlahHari,
        TotalHarga = jumlahHari * mobil.HargaSewaPerHari,
        Status = "Booked"
    };

    mobil.IsAvailable = false;

    db.RentalTransactions.Add(rental);
    await db.SaveChangesAsync();

    return Results.Created($"/api/rentals/{rental.Id}", rental);
});

app.MapPut("/api/rentals/{id:int}/complete", async (int id, AppDbContext db) =>
{
    var rental = await db.RentalTransactions
        .Include(r => r.Mobil)
        .FirstOrDefaultAsync(r => r.Id == id);

    if (rental is null)
    {
        return Results.NotFound(new
        {
            message = "Transaksi rental tidak ditemukan."
        });
    }

    rental.Status = "Completed";

    if (rental.Mobil is not null)
    {
        rental.Mobil.IsAvailable = true;
    }

    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        message = "Transaksi rental berhasil diselesaikan.",
        rental
    });
});

app.MapPut("/api/rentals/{id:int}/cancel", async (int id, AppDbContext db) =>
{
    var rental = await db.RentalTransactions
        .Include(r => r.Mobil)
        .FirstOrDefaultAsync(r => r.Id == id);

    if (rental is null)
    {
        return Results.NotFound(new
        {
            message = "Transaksi rental tidak ditemukan."
        });
    }

    rental.Status = "Cancelled";

    if (rental.Mobil is not null)
    {
        rental.Mobil.IsAvailable = true;
    }

    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        message = "Transaksi rental berhasil dibatalkan.",
        rental
    });
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}


