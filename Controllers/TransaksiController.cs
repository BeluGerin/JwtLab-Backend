using Microsoft.AspNetCore.Mvc;
using JwtLab.Models;

namespace JwtLab.Controllers;

public record TransaksiInput(DateTime Tanggal, string Barang, decimal Harga, int Qty,
                             string Provinsi, string Kabupaten, string Kecamatan);

public record TransaksiDto(int Id, string NoFaktur, DateTime Tanggal, string Barang,
                           decimal Harga, int Qty, decimal Subtotal, decimal Ppn, decimal Total,
                           string Provinsi, string Kabupaten, string Kecamatan);

[ApiController]
[Route("api/transaksi")]
public class TransaksiController : ControllerBase
{
    // PPN 2,5% dihitung otomatis di server dari nilai transaksi
    private const decimal PpnRate = 0.025m;

    // Data awal (disimpan di memori, hilang saat backend di-restart)
    private static readonly List<Transaksi> Data = new()
    {
        new Transaksi { Id = 1, NoFaktur = "TRX-0001", Tanggal = new DateTime(2026, 11, 1),
                        Barang = "Kopi Kapal Api", Harga = 15000, Qty = 2,
                        Provinsi = "Kepulauan Riau", Kabupaten = "Batam", Kecamatan = "Bengkong" },
        new Transaksi { Id = 2, NoFaktur = "TRX-0002", Tanggal = new DateTime(2026, 11, 2),
                        Barang = "Beras 5 Kg", Harga = 72000, Qty = 1,
                        Provinsi = "Kepulauan Riau", Kabupaten = "Natuna", Kecamatan = "Bunguran Timur" },
    };

    private static int _nextId = 3;
    private static readonly object Sync = new();

    [HttpGet]
    public IActionResult GetAll()
    {
        lock (Sync) return Ok(Data.Select(ToDto));
    }

    [HttpPost]
    public IActionResult Create([FromBody] TransaksiInput input)
    {
        var err = Validate(input);
        if (err is not null) return BadRequest(new { message = err });

        lock (Sync)
        {
            var item = Apply(new Transaksi { Id = _nextId++, NoFaktur = $"TRX-{_nextId - 1:0000}" }, input);
            Data.Add(item);
            return StatusCode(201, ToDto(item));
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] TransaksiInput input)
    {
        var err = Validate(input);
        if (err is not null) return BadRequest(new { message = err });

        lock (Sync)
        {
            var item = Data.FirstOrDefault(x => x.Id == id);
            if (item is null) return NotFound(new { message = "Transaksi tidak ditemukan" });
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
            return n == 0 ? NotFound(new { message = "Transaksi tidak ditemukan" }) : NoContent();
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

    private static Transaksi Apply(Transaksi item, TransaksiInput i)
    {
        item.Tanggal = i.Tanggal;
        item.Barang = i.Barang;
        item.Harga = i.Harga;
        item.Qty = i.Qty;
        item.Provinsi = i.Provinsi;
        item.Kabupaten = i.Kabupaten;
        item.Kecamatan = i.Kecamatan;
        return item;
    }

    private static string? Validate(TransaksiInput i)
    {
        if (string.IsNullOrWhiteSpace(i.Barang)) return "Barang wajib dipilih";
        if (i.Harga <= 0) return "Harga harus lebih dari 0";
        if (i.Qty <= 0) return "Qty harus lebih dari 0";
        if (string.IsNullOrWhiteSpace(i.Kecamatan))
            return "Lokasi (provinsi, kabupaten, kecamatan) wajib dipilih";
        return null;
    }

    private static TransaksiDto ToDto(Transaksi x)
    {
        var subtotal = x.Harga * x.Qty;
        var ppn = Math.Round(subtotal * PpnRate, 2);
        return new TransaksiDto(x.Id, x.NoFaktur, x.Tanggal, x.Barang, x.Harga, x.Qty,
                                subtotal, ppn, subtotal + ppn,
                                x.Provinsi, x.Kabupaten, x.Kecamatan);
    }
}