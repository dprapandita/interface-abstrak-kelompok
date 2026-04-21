using GrabApp;
using System;

namespace GrabApp.Core
{
    public interface IGrabPayment
    {
        void ProsesPembayaran(decimal jumlah);
    }

    public abstract class GrabService: IGrabPayment
    {
        private string _namaLayanan;

        public string NamaLayanan
        {
            get { return _namaLayanan; }
            set { _namaLayanan = value; }
        }

        public GrabService(string namaLayanan)
        {
            NamaLayanan = namaLayanan;
        }

        public void TampilkanLayanan()
        {
            Console.WriteLine($"Layanan: {NamaLayanan}");
        }

        public abstract decimal Tarif(int jumlah);

        public void ProsesPembayaran(decimal jumlah)
        {
            Console.WriteLine($"Memproses pembayaran sebesar {jumlah} untuk layanan {NamaLayanan}");
        }
    }

    public class  GrabRide: GrabService
    {
        public GrabRide() : base("Grab Ride")
        {

        }

        public override decimal Tarif(int jumlah) 
        {
            return jumlah * 5000;
        }

    }

    public class GrabCar: GrabService
    {
        public GrabCar() : base("Grab Car")
        {
        }
        public override decimal Tarif(int jumlah)
        {
            return jumlah * 10000;
        }
    }

    public class Mitra
    {
        private string _namaMitra;

        public string NamaMitra
        {
            get { return _namaMitra; }
            set { _namaMitra = value; }
        }

        public Mitra(string nama)
        {
            NamaMitra = nama;
        }

        public void TerimaOrder(string namaPenumpang)
        {
            Console.WriteLine($"[Mitra] {NamaMitra} sedang meluncur ke titik penjemputan {namaPenumpang}.");
        }
    }

    public class Penumpang
    {
        private string _namaPenumpang;

        public string NamaPenumpang
        {
            get { return _namaPenumpang; }
            set { _namaPenumpang = value; }
        }

        public Penumpang(string nama)
        {
            NamaPenumpang = nama;
        }

        public void PesanPerjalanan(Mitra driver, GrabService layanan, int jarak)
        {
            Console.WriteLine($"\n--- {NamaPenumpang} Membuat Pesanan ---");

            // Menggunakan objek layanan
            layanan.TampilkanLayanan();
            decimal totalTarif = layanan.Tarif(jarak);

            // Menggunakan objek Mitra
            driver.TerimaOrder(NamaPenumpang);

            // Mengeksekusi antarmuka pembayaran
            layanan.ProsesPembayaran(totalTarif);
        }
    }

}