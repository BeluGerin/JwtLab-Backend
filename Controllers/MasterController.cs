using Microsoft.AspNetCore.Mvc;
using JwtLab.Models;

namespace JwtLab.Controllers;

public record MasterInput(string Kode, string Nama, string Kategori, decimal Harga, int Stok,
                          string Provinsi, string Kabupaten, string Kecamatan);

public record MasterDto(int Id, string Kode, string Nama, string Kategori, decimal Harga,
                        decimal Ppn, decimal Total, int Stok,
                        string Provinsi, string Kabupaten, string Kecamatan);

public record BulkDeleteInput(List<int> Ids);

[ApiController]
[Route("api/master")]
public class MasterController : ControllerBase
{
    // PPN 2,5% dihitung otomatis di server
    private const decimal PpnRate = 0.025m;

    // Data awal (disimpan di memori, hilang saat backend di-restart)
    private static readonly List<MasterItem> Data = new()
    {
        new MasterItem { Id = 1, Kode = "BRG-001", Nama = "Kopi Kapal Api", Kategori = "Minuman",
                         Harga = 15000, Stok = 40, Provinsi = "Kepulauan Riau", Kabupaten = "Batam", Kecamatan = "Bengkong" },
        new MasterItem { Id = 2, Kode = "BRG-002", Nama = "Beras 5 Kg", Kategori = "Sembako",
                         Harga = 72000, Stok = 15, Provinsi = "Kepulauan Riau", Kabupaten = "Natuna", Kecamatan = "Bunguran Timur" },
    };

    private static int _nextId = 3;
    private static readonly object Sync = new();

    [HttpGet]
    public IActionResult GetAll()
    {
        lock (Sync) return Ok(Data.Select(ToDto));
    }

    [HttpPost]
    public IActionResult Create([FromBody] MasterInput input)
    {
        var err = Validate(input);
        if (err is not null) return BadRequest(new { message = err });

        lock (Sync)
        {
            var item = Apply(new MasterItem { Id = _nextId++ }, input);
            Data.Add(item);
            return StatusCode(201, ToDto(item));
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] MasterInput input)
    {
        var err = Validate(input);
        if (err is not null) return BadRequest(new { message = err });

        lock (Sync)
        {
            var item = Data.FirstOrDefault(x => x.Id == id);
            if (item is null) return NotFound(new { message = "Data tidak ditemukan" });
            Apply(item, input);
            return Ok(ToDto(item));
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        lock (Sync)
        {
            var n = Data.RemoveAll(x => x.Id == id);
            return n == 0 ? NotFound(new { message = "Data tidak ditemukan" }) : NoContent();
        }
    }

    [HttpPost("bulk-delete")]
    public IActionResult BulkDelete([FromBody] BulkDeleteInput body)
    {
        if (body.Ids is null || body.Ids.Count == 0)
            return BadRequest(new { message = "Tidak ada data dipilih" });

        lock (Sync)
        {
            var n = Data.RemoveAll(x => body.Ids.Contains(x.Id));
            return Ok(new { message = "Data dihapus", jumlah = n });
        }
    }

    private static MasterItem Apply(MasterItem item, MasterInput i)
    {
        item.Kode = i.Kode;
        item.Nama = i.Nama;
        item.Kategori = i.Kategori;
        item.Harga = i.Harga;
        item.Stok = i.Stok;
        item.Provinsi = i.Provinsi;
        item.Kabupaten = i.Kabupaten;
        item.Kecamatan = i.Kecamatan;
        return item;
    }

    private static string? Validate(MasterInput i)
    {
        if (string.IsNullOrWhiteSpace(i.Kode) || string.IsNullOrWhiteSpace(i.Nama))
            return "Kode dan nama wajib diisi";
        if (i.Harga <= 0) return "Harga harus lebih dari 0";
        if (i.Stok < 0) return "Stok tidak boleh negatif";
        if (string.IsNullOrWhiteSpace(i.Kecamatan))
            return "Lokasi (provinsi, kabupaten, kecamatan) wajib dipilih";
        return null;
    }

    private static MasterDto ToDto(MasterItem x)
    {
        var ppn = Math.Round(x.Harga * PpnRate, 2);
        return new MasterDto(x.Id, x.Kode, x.Nama, x.Kategori, x.Harga,
                             ppn, x.Harga + ppn, x.Stok,
                             x.Provinsi, x.Kabupaten, x.Kecamatan);
    }
}