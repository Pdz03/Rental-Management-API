namespace RentalManagementApi.Models;

public class Customer
{
    public int Id { get; set; }

    public string Nama { get; set; } = string.Empty;

    public string NomorTelepon { get; set; } = string.Empty;

    public string? Alamat { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
