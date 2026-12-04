namespace JwtLab.Models;

public class Transaksi
{
    public int Id { get; set; }
    public string NoFaktur { get; set; } = "";
    public DateTime Tanggal { get; set; }
    public string Barang { get; set; } = "";
    public decimal Harga { get; set; }
    public int Qty { get; set; }
    public string Provinsi { get; set; } = "";
    public string Kabupaten { get; set; } = "";
    public string Kecamatan { get; set; } = "";
}