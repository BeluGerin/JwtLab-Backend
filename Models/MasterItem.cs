namespace JwtLab.Models;

public class MasterItem
{
    public int Id { get; set; }
    public string Kode { get; set; } = "";
    public string Nama { get; set; } = "";
    public string Kategori { get; set; } = "";
    public decimal Harga { get; set; }
    public int Stok { get; set; }
    public string Provinsi { get; set; } = "";
    public string Kabupaten { get; set; } = "";
    public string Kecamatan { get; set; } = "";
}