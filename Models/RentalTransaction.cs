namespace RentalManagementApi.Models;

public class RentalTransaction
{
    public int Id { get; set; }

    public int MobilId { get; set; }

    public Mobil? Mobil { get; set; }

    public int CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public DateTime TanggalMulai { get; set; }

    public DateTime TanggalSelesai { get; set; }

    public int JumlahHari { get; set; }

    public decimal TotalHarga { get; set; }

    public string Status { get; set; } = "Booked";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
