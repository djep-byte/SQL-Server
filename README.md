# Student Registration System

Praktikum Pemrograman Berbasis Kerangka Kerja (PBKK) — Pertemuan 6

Implementasi database SQL Server yang diintegrasikan dengan aplikasi desktop Windows Presentation Foundation (WPF) menggunakan C# dan .NET 8.

## Tujuan

- Memahami penggunaan database SQL Server.
- Mengimplementasikan relasi antar tabel menggunakan Primary Key dan Foreign Key.
- Menghubungkan database dengan aplikasi WPF menggunakan ADO.NET.
- Menampilkan data mahasiswa melalui aplikasi desktop.
- Menerapkan struktur Model dan Repository.

## Technologies Used

| Technology | Description |
| --- | --- |
| C# | Programming Language |
| .NET 8 | Framework |
| WPF | Desktop Application |
| SQL Server 2025 Express | Database |
| SSMS | Database Management |
| ADO.NET | Database Connectivity |
| Visual Studio Code | Code Editor |

---

## Langkah-Langkah Pengerjaan

### 1. Persiapan Software

Pastikan software berikut sudah terinstal:

- SQL Server Express
- SQL Server Management Studio (SSMS)
- Visual Studio Code
- .NET 8 SDK
- C# Extension

Untuk memastikan .NET SDK sudah terinstal, jalankan:

```powershell
dotnet --list-sdks
```

### 2. Menghubungkan SQL Server

Buka SQL Server Management Studio (SSMS), kemudian masukkan konfigurasi berikut:

```text
Server Name    : localhost\SQLEXPRESS
Authentication : Windows Authentication
```

Aktifkan Trust Server Certificate, kemudian klik Connect.

### 3. Membuat Database

Klik New Query pada SSMS, kemudian jalankan query berikut:

```sql
CREATE DATABASE StudentRegistrationDB;
GO

USE StudentRegistrationDB;
GO
```

### 4. Membuat Tabel Programs

Tabel Programs digunakan untuk menyimpan data program studi.

```sql
CREATE TABLE Programs (
    ProgramId INT IDENTITY(1,1) PRIMARY KEY,
    ProgramCode VARCHAR(10) NOT NULL UNIQUE,
    ProgramName NVARCHAR(100) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);
```

### 5. Membuat Tabel Students

Tabel Students digunakan untuk menyimpan data mahasiswa yang memiliki relasi dengan tabel Programs.

```sql
CREATE TABLE Students (
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    NIM VARCHAR(20) NOT NULL UNIQUE,
    Name NVARCHAR(100) NOT NULL,
    ProgramId INT NOT NULL,
    BirthDate DATE,
    Address NVARCHAR(255),
    PhoneNumber VARCHAR(20),
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,
    FOREIGN KEY (ProgramId)
        REFERENCES Programs(ProgramId)
);
```

### 6. Memasukkan Data Program Studi

```sql
INSERT INTO Programs (ProgramCode, ProgramName)
VALUES
    ('IF', 'Teknik Informatika'),
    ('SI', 'Sistem Informasi'),
    ('TI', 'Teknologi Informasi'),
    ('TK', 'Teknik Komputer'),
    ('SD', 'Sains Data');
```

Untuk menampilkan data program studi:

```sql
SELECT * FROM Programs;
```

### 7. Memasukkan Data Mahasiswa

Masukkan enam contoh data mahasiswa menggunakan query berikut:

```sql
INSERT INTO Students
    (NIM, Name, ProgramId, BirthDate, Address, PhoneNumber)
VALUES
    ('5025241001', 'Adrian Putra', 1, '2006-05-12', 'Surabaya', '081200000001'),
    ('5025241002', 'Kevin Pratama', 1, '2006-08-21', 'Sidoarjo', '081200000002'),
    ('5026241001', 'Sarah Amanda', 2, '2006-03-15', 'Malang', '081200000003'),
    ('5027241001', 'Daniel Saputra', 3, '2006-07-09', 'Surabaya', '081200000004'),
    ('5028241001', 'Jessica Natalia', 4, '2006-09-24', 'Gresik', '081200000005'),
    ('5029241001', 'Nathan Wijaya', 5, '2006-11-10', 'Surabaya', '081200000006');
```

Untuk menampilkan data mahasiswa:

```sql
SELECT * FROM Students;
```

### 8. Menggabungkan Data Menggunakan JOIN

Gunakan INNER JOIN untuk menampilkan data mahasiswa beserta nama program studinya.

```sql
SELECT
    s.StudentId,
    s.NIM,
    s.Name,
    p.ProgramName,
    s.BirthDate,
    s.Address,
    s.PhoneNumber
FROM Students s
INNER JOIN Programs p
    ON s.ProgramId = p.ProgramId;
```

### 9. Membuat Project WPF

Buka terminal Visual Studio Code, kemudian jalankan:

```powershell
dotnet new wpf -n StudentRegistration -f net8.0
cd StudentRegistration
```

### 10. Menginstal Library SqlClient

Install library Microsoft.Data.SqlClient untuk menghubungkan aplikasi dengan SQL Server.

```powershell
dotnet add package Microsoft.Data.SqlClient --version 5.2.3
```

### 11. Membuat Model

Buat folder `Models` dan file `Student.cs`.

```csharp
using System;

namespace StudentRegistration.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string NIM { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string ProgramName { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
    }
}
```

Model digunakan untuk merepresentasikan data mahasiswa dalam bentuk objek C#.

### 12. Membuat Repository

Buat folder `Repositories` dan file `StudentRepository.cs`.

Repository digunakan untuk mengatur koneksi database dan mengambil data mahasiswa.

Gunakan connection string berikut:

```csharp
private readonly string connectionString =
    @"Server=localhost\SQLEXPRESS;Database=StudentRegistrationDB;Trusted_Connection=True;TrustServerCertificate=True;";
```

Kemudian implementasikan method `GetAllStudents()` menggunakan:

- SqlConnection
- SqlCommand
- SqlDataReader

Source code lengkap dapat dilihat pada [StudentRepository.cs](StudentRegistration/Repositories/StudentRepository.cs).

### 13. Membuat User Interface

Lakukan konfigurasi antarmuka pada file `MainWindow.xaml`.

Aplikasi menggunakan tema Coffee & Cream dengan komponen berikut:

- Header Student Registration
- Total Students
- Refresh Data Button
- Student Directory DataGrid
- Footer

Source code: [MainWindow.xaml](StudentRegistration/MainWindow.xaml)

### 14. Menghubungkan UI dengan Database

Pada file `MainWindow.xaml.cs`, buat method `LoadStudents()` untuk mengambil data mahasiswa dari repository.

```csharp
private void LoadStudents()
{
    try
    {
        var students = repository.GetAllStudents();

        StudentsDataGrid.ItemsSource = students;

        TotalStudentsText.Text = students.Count.ToString();
    }
    catch (Exception ex)
    {
        MessageBox.Show(
            "Failed to load student data.\n" + ex.Message,
            "Database Error",
            MessageBoxButton.OK,
            MessageBoxImage.Error
        );
    }
}
```

Method tersebut juga dipanggil ketika tombol Refresh Data ditekan.

Source code: [MainWindow.xaml.cs](StudentRegistration/MainWindow.xaml.cs)

### 15. Menjalankan Aplikasi

Lakukan build project:

```powershell
dotnet build
```

Kemudian jalankan aplikasi:

```powershell
dotnet run
```

---

## Project Structure

```text
SQL-Server/
├── StudentRegistration/
│   ├── Models/
│   │   └── Student.cs
│   ├── Repositories/
│   │   └── StudentRepository.cs
│   ├── .gitignore
│   ├── App.xaml
│   ├── App.xaml.cs
│   ├── AssemblyInfo.cs
│   ├── MainWindow.xaml
│   ├── MainWindow.xaml.cs
│   └── StudentRegistration.csproj
└── README.md
```

## Application Features

- [x] SQL Server Database
- [x] Primary Key and Foreign Key
- [x] Student Data Model
- [x] Student Repository
- [x] Student Directory DataGrid
- [x] Total Students
- [x] Refresh Data Button
- [x] Coffee & Cream User Interface

## Hasil Implementasi

Aplikasi Student Registration dirancang untuk menampilkan enam data mahasiswa dari lima program studi yang tersimpan pada database SQL Server.

<!-- Tambahkan screenshot hasil aplikasi di sini -->

## Kesimpulan

Melalui praktikum ini, database SQL Server dapat diintegrasikan dengan aplikasi desktop WPF menggunakan ADO.NET. Penggunaan Model dan Repository membuat struktur kode lebih terorganisasi serta memisahkan proses pengambilan data dari antarmuka aplikasi.

---

## Author

**Derryell Josua E Pandiangan**

Informatics Engineering — Institut Teknologi Sepuluh Nopember

Pemrograman Berbasis Kerangka Kerja (PBKK) — 2026
