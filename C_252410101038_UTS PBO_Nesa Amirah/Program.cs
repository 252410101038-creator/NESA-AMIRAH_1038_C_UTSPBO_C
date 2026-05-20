using System;

// 1. encapsulation kelas TiketBioskop dengan atribut namaPenonton, idBooking, dan judulFilm serta method tampilInfo()
abstract class TiketBioskop // 4. abstrak 
{
    private string namaPenonton;
    private string idBooking;
    private string judulFilm;

    public string NamaPenonton
    {
        get { return namaPenonton; }
        set { namaPenonton = value; }
    }

    public string IdBooking
    {
        get { return idBooking; }
        set { idBooking = value; }
    }

    public string JudulFilm
    {
        get { return judulFilm; }
        set { judulFilm = value; }
    }

    public TiketBioskop(string nama, string id, string film)
    {
        NamaPenonton = nama;
        IdBooking = id;
        JudulFilm = film;
    }

    public void TampilInfo()
    {
        Console.WriteLine($"Nama: {NamaPenonton} | ID: {IdBooking} | Film: {JudulFilm}");
    }

    public abstract int HitungTotalHarga(int jumlahTiket);
}

// 2. Inheritance dengan kelas turunan TiketBioskop yaitu TiketReguler dan TiketPremiere
class TiketReguler : TiketBioskop
{
    public int hargaTiket;

    public TiketReguler(string nama, string id, string film, int harga)
        : base(nama, id, film)
    {
        hargaTiket = harga;
    }

    // 3. polymorphism dengan menambahkan metode hitungTotalHarga()
    public override int HitungTotalHarga(int jumlahTiket)
    {
        return jumlahTiket * hargaTiket;
    }
}

class TiketPremiere : TiketBioskop
{
    public int hargaTiket;
    public int biayaLounge;

    public TiketPremiere(string nama, string id, string film, int harga, int lounge)
        : base(nama, id, film)
    {
        hargaTiket = harga;
        biayaLounge = lounge;
    }

    // 3. polymorphism dengan menambahkan metode hitungTotalHarga()
    public override int HitungTotalHarga(int jumlahTiket)
    {
        return (jumlahTiket * hargaTiket) + biayaLounge;
    }
}

// 5. tambahan kelas RiwayatNonton
class RiwayatNonton
{
    public string jenisStudio;
    public int jumlahTiket;
    public string tanggalNonton;

    public RiwayatNonton(string studio, int jumlah, string tanggal)
    {
        jenisStudio = studio;
        jumlahTiket = jumlah;
        tanggalNonton = tanggal;
    }

    public void CetakRiwayat()
    {
        Console.WriteLine($"1. {jenisStudio} | {jumlahTiket} tiket | {tanggalNonton}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        TiketPremiere premiere = new TiketPremiere(
            "Nesa",
            "BKS02",
            "Dilan 1991",
            70000,
            40000
        );

        int jumlahTiket = 5;

        premiere.TampilInfo();

        int total = premiere.HitungTotalHarga(jumlahTiket);

        Console.WriteLine($"Total: Rp {total}");

        RiwayatNonton riwayat = new RiwayatNonton(
            "Premiere",
            5,
            "12-10-2025"
        );

        riwayat.CetakRiwayat();
    }
}