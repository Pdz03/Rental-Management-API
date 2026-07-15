namespace RentalManagementApi.Models;

public class Mobil
{
    public int Id { get; set; }

    public string NomorPolisi { get; set; } = string.Empty;

    public string Merk { get; set; } = string.Empty;

    public string Tipe { get; set; } = string.Empty;

    public decimal HargaSewaPerHari { get; set; }

    public bool IsAvailable { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
