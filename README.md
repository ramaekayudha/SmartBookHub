# SMARTBOOK HUB

**Portal Manajemen dan Penjualan Buku & Ebook Berbasis Desktop (Windows Forms)**

![VB.NET](https://img.shields.io/badge/VB.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D4?style=for-the-badge&logo=windows&logoColor=white)
![.NET Framework 4.8](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?style=for-the-badge)
![SQL Server LocalDB](https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Windows Desktop](https://img.shields.io/badge/Windows-Desktop-0078D4?style=for-the-badge&logo=windows&logoColor=white)
![MIT License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

SMARTBOOK HUB adalah aplikasi e-business desktop untuk mengelola toko buku dan ebook dalam satu sistem Windows Forms. Aplikasi mengintegrasikan autentikasi, dashboard, katalog, pelanggan, transaksi, riwayat, laporan, pencetakan, dan penyimpanan cover/PDF.

## Screenshot

| Login | Dashboard |
|---|---|
| ![Login](assets/screenshots/login.png) | ![Dashboard](assets/screenshots/dashboard.png) |

| Buku | Ebook |
|---|---|
| ![Buku](assets/screenshots/buku.png) | ![Ebook](assets/screenshots/ebook.png) |

| Pelanggan | Transaksi |
|---|---|
| ![Pelanggan](assets/screenshots/pelanggan.png) | ![Transaksi](assets/screenshots/transaksi.png) |

| Riwayat | Laporan |
|---|---|
| ![Riwayat](assets/screenshots/riwayat.png) | ![Laporan](assets/screenshots/laporan.png) |

| Print Preview | Pengaturan |
|---|---|
| ![Print Preview](assets/screenshots/print-preview.png) | ![Pengaturan](assets/screenshots/pengaturan.png) |

## Tujuan

- Mengelola data buku fisik dan ebook.
- Menyediakan katalog, kategori, pelanggan, keranjang, dan pembayaran.
- Menyimpan transaksi atomik beserta stok dan riwayat.
- Menyajikan laporan harian, bulanan, tahunan, dan pratinjau cetak.
- Menampilkan penggunaan konsep wajib Pemrograman Visual secara nyata.

## Fitur Administrator

- Login dan dashboard.
- CRUD kategori, buku, ebook, dan pelanggan.
- Upload cover serta upload, preview metadata, dan unduh PDF.
- Membuat transaksi dan melihat riwayat transaksi.
- Menjalankan laporan harian, bulanan, tahunan, dan pencetakan.
- Membuka halaman Pengaturan berisi informasi aplikasi dan status sistem.
- Membuka dialog Tentang.

## Fitur Operator

- Login dan akses transaksi penjualan.
- Menambah produk ke keranjang, memilih pelanggan, dan memproses pembayaran.
- Melihat riwayat transaksi.
- Mencetak daftar dan detail riwayat.

## Teknologi

- VB.NET dan Windows Forms.
- .NET Framework 4.8.
- SQL Server LocalDB.
- `System.Drawing`/GDI+ untuk identitas dan rendering cetak.
- Arsitektur berlapis: Forms, Models, Services, Repositories, Data, Storage, Helpers, dan Enums.

## Arsitektur Singkat

Form dan control menangani UI serta event. Service memvalidasi dan mengorkestrasi use case. Repository menjalankan SQL berparameter. Storage menyimpan cover/PDF di folder aplikasi per pengguna dan database hanya menyimpan path relatif.

## Modul

1. Login dan sesi.
2. Dashboard.
3. Kategori.
4. Buku dan cover.
5. Ebook dan PDF.
6. Pelanggan.
7. Keranjang dan pembayaran.
8. Riwayat transaksi.
9. Laporan dan pratinjau cetak.
10. Pengaturan.
11. Tentang.

## Pemetaan Kriteria UTS Pemrograman Visual

| Kriteria | Implementasi Aktual |
|---|---|
| Common Controls | `Label`, `TextBox`, `ComboBox`, `Button`, `PictureBox`, `DataGridView`, `DateTimePicker`, dan `RichTextBox` digunakan pada form, katalog, transaksi, dan laporan. |
| Container Controls | `Panel`, `TableLayoutPanel`, `FlowLayoutPanel`, `GroupBox`, `TabControl`, `MenuStrip`, dan `StatusStrip` membentuk shell dan halaman. |
| Button Event | Handler tombol tersedia untuk login, tambah/ubah/hapus, cari, upload, bayar, cetak, refresh, dan logout. |
| Menu Event | Navigasi sidebar membuka Dashboard, Buku, Ebook, Kategori, Pelanggan, Transaksi, Riwayat, Laporan, dan Pengaturan. |
| MessageBox | Validasi, konfirmasi hapus/logout/pembayaran, kesalahan operasional, dan informasi hasil ditampilkan lewat `MessageBox`. |
| Form | Form login, shell utama, dialog data, detail, pembayaran, Tentang, dan pratinjau cetak merupakan `Form`. |
| Custom Dialog | `FrmCategoryEdit`, `FrmBookEdit`, `FrmEbookEdit`, `FrmCustomerEdit`, dan `FrmPrintPreview` menyediakan dialog khusus. |
| Variable | Model, variabel kerja, dan hasil query digunakan di form/service/repository. |
| Konstanta | Konstanta aplikasi meliputi pajak 11% dan batas ukuran file 10.000.000 byte. |
| Operator Aritmatika | Subtotal, PPN, dan total dihitung dari harga × kuantitas serta tarif pajak. |
| Enum | `UserRole`, `PaymentMethod`, dan `ProductType` didefinisikan sebagai enum nyata dan dipakai aplikasi. |

## Persyaratan Instalasi

- Windows dengan Visual Studio 2022.
- .NET Framework 4.8 Developer Pack.
- SQL Server LocalDB dengan instance `(LocalDB)\MSSQLLocalDB`.
- Perangkat pencetak atau printer virtual sebagai opsional untuk pencetakan PDF.

## Cara Menjalankan

1. Buka `SmartBookHub.sln` di Visual Studio 2022.
2. Pastikan project target framework adalah `.NET Framework 4.8`.
3. Rebuild solution dengan konfigurasi Debug atau Release.
4. Jalankan `F5` atau `Ctrl+F5`.
5. Buat Administrator Awal saat database belum memiliki akun, atau login menggunakan akun yang sudah ditambahkan.

## Informasi Database

Database SQL Server LocalDB dibuat dan diperbarui secara non-destruktif saat aplikasi dimulai. Pengguna tidak perlu menjalankan migrasi manual. File cover/PDF disimpan terpisah pada folder data aplikasi per pengguna; database menyimpan path relatif.

## Tim Pengembang

- Rama Eka Yudha — NIM 250401010385
- Aditya Nanda — NIM 250401010388
- Febryadi Artha Diansyah — NIM 250401010404

Detail pembagian kontribusi tersedia di [CONTRIBUTION.md](CONTRIBUTION.md).

## Lisensi

Proyek dilisensikan di bawah [MIT License](LICENSE).
