# SMARTBOOK HUB

**Portal Manajemen dan Penjualan Buku & Ebook**

Studi kasus: **E-Business** · Platform: aplikasi desktop Windows Forms.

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

## Struktur Repository

- `Data/`, `Models/`, `Enums/`, `Security/`: konfigurasi dan inisialisasi database, model, tipe, serta keamanan akun.
- `Forms/`, `Helpers/`: antarmuka Windows Forms, kontrol, tema, dan utilitas UI/cetak.
- `Services/`, `Repositories/`: aturan bisnis dan akses data.
- `Storage/`: penyimpanan cover/PDF dan migrasi file cover lama yang masih dirujuk.
- `assets/`: ikon, screenshot, font Lora, dan lisensinya.
- `tests/`: harness verifikasi dan regression; `docs/`: dokumentasi proyek dan laporan audit lokal.
- `RecoveryTool/`: utilitas pemulihan database terpisah dari aplikasi utama.
- `SmartBookHub.sln`, `SmartBookHub.vbproj`, `installer.iss`, `build-installer.ps1`: solution, project aplikasi, dan definisi/build installer.
- `README.md`, `SRS.md`, `SKILL.md`, `CONTRIBUTION.md`, `LICENSE`: panduan, spesifikasi, catatan proyek, kontribusi, dan lisensi.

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

## Instalasi Windows

Untuk pengguna akhir, jalankan `SmartBookHubSetup-1.0.0.0.exe` dari paket rilis. Installer
memasang aplikasi per pengguna tanpa hak Administrator dan memeriksa prasyarat sebelum melanjutkan:

### Persyaratan Sistem

- Windows dengan .NET Framework 4.8 atau yang lebih baru.
- SQL Server Express LocalDB.
- Printer fisik atau virtual bersifat opsional untuk pencetakan.

.NET Framework dapat diunduh dari [Microsoft .NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48);
LocalDB tersedia melalui [SQL Server Express LocalDB](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb).
Installer tidak mengunduh atau memasang prasyarat secara otomatis.

Saat pertama kali dijalankan, aplikasi menyiapkan database melalui mekanisme normal dan meminta
pembuatan Administrator Awal bila database belum memiliki akun. Installer tidak membawa database
demo, data seed, atau kredensial bawaan. Instalasi, upgrade, maupun uninstall tidak menghapus
database LocalDB atau file pengguna di `%LOCALAPPDATA%\SmartBookHub`.

Font Lora disertakan di paket aplikasi dan dimuat secara privat tanpa mengubah font Windows.
Lisensi Lora Open Font License (`assets\fonts\OFL.txt`) terpisah dari MIT License aplikasi.

## Persyaratan Pengembangan

- Windows dengan Visual Studio 2022 atau .NET SDK/MSBuild yang mendukung project .NET Framework.
- .NET Framework 4.8 Developer Pack.
- SQL Server LocalDB untuk menjalankan aplikasi dan pengujian database.
- Inno Setup 6 atau 7 untuk mengompilasi installer.

## Cara Menjalankan dari Source

1. Buka `SmartBookHub.sln` di Visual Studio 2022.
2. Pastikan project target framework adalah `.NET Framework 4.8`.
3. Rebuild solution dengan konfigurasi Debug atau Release.
4. Jalankan `F5` atau `Ctrl+F5`.
5. Buat Administrator Awal saat database belum memiliki akun, atau login menggunakan akun yang sudah ditambahkan.

## Build Installer

1. Pastikan Inno Setup 6/7 sudah dipasang dari [situs resmi Inno Setup](https://jrsoftware.org/isinfo.php).
2. Jalankan `.\build-installer.ps1` dari PowerShell di root repository.
3. Skrip melakukan Rebuild Release, menyalin hanya allowlist runtime ke `bin\InstallerPayload`,
   mengaudit payload, lalu mengompilasi `installer.iss`.
4. Installer dihasilkan di `bin\InstallerOutput\SmartBookHubSetup-1.0.0.0.exe`. Folder `bin`
   diabaikan Git; payload dan installer tidak dimasukkan ke repository.

`bin\InstallerPayload` tidak berisi database, log, PDB, source, project, tests, demo seed, atau
data LocalDB.

## Informasi Database

Database SQL Server LocalDB dibuat dan diperbarui secara non-destruktif saat aplikasi dimulai. Pengguna tidak perlu menjalankan migrasi manual. File cover/PDF disimpan terpisah pada folder data aplikasi per pengguna; database menyimpan path relatif.

### Penggunaan Pertama

1. Pastikan SQL Server Express LocalDB tersedia, lalu pasang dan jalankan aplikasi.
2. Pada startup, aplikasi membuat database `SmartBookHub` dan schema yang belum ada melalui initializer resmi. Aplikasi tidak mengisi data demo atau membuat akun bawaan.
3. Jika belum ada akun, pilih **Buat Administrator Awal**, isi username, password, dan konfirmasi password. Password minimal 6 karakter.
4. Setelah akun berhasil dibuat, masuk menggunakan akun Administrator tersebut. Wizard awal tidak ditawarkan lagi setelah akun tersedia.
5. Administrator dapat membuat akun Operator dari menu manajemen pengguna. Operator berfokus pada transaksi dan riwayat; pengelolaan katalog, pelanggan, laporan, pengaturan, dan pengguna tersedia untuk Administrator.

### Lokasi Data dan Konfigurasi

- Database default: `SmartBookHub` pada `(LocalDB)\MSSQLLocalDB`, menggunakan Windows Integrated Authentication.
- `SMARTBOOKHUB_DBNAME` dapat mengarahkan proses aplikasi ke database lain untuk verifikasi terisolasi; jangan mengaturnya untuk penggunaan normal kecuali memang memahami target database yang dipilih.
- Storage default: `%LOCALAPPDATA%\SmartBookHub`. Cover disimpan di `Images\Covers` dan file ebook di `Documents\Ebooks`; database menyimpan path relatif, bukan salinan file.
- `SMARTBOOKHUB_STORAGE_ROOT` menerima path absolut untuk mengisolasi storage, terutama pada pengujian.
- Instalasi, upgrade, dan uninstall tidak menghapus database maupun file storage pengguna. Kelola backup dan file pengguna secara terpisah.

## Batasan

- Aplikasi ditujukan untuk Windows desktop dengan Windows Forms dan .NET Framework 4.8; bukan aplikasi web atau mobile.
- SQL Server Express LocalDB harus tersedia pada komputer pengguna. Installer memeriksa prasyarat, tetapi tidak memasangnya otomatis.
- Ukuran file yang diterima aplikasi dibatasi hingga 10.000.000 byte.
- Data database dan dokumen disimpan lokal sesuai akun Windows yang menjalankan aplikasi.

## Tim Pengembang

- Rama Eka Yudha — NIM 250401010385
- Aditya Nanda — NIM 250401010388
- Febryadi Artha Diansyah — NIM 250401010404

Detail pembagian kontribusi tersedia di [CONTRIBUTION.md](CONTRIBUTION.md).

## Lisensi

Kode aplikasi dilisensikan di bawah [MIT License](LICENSE). Font Lora didistribusikan terpisah
di bawah SIL Open Font License pada `assets\fonts\OFL.txt`.
