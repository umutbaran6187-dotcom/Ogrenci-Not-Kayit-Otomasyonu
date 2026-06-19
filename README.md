Bu proje, C# Windows Forms mimarisi ve MS SQL Server veri tabanı kullanılarak geliştirilmiş, öğrencilerin ders notlarını güvenli ve performanslı bir şekilde kayıt altına alan bir masaüstü otomasyon uygulamasıdır.

## 🚀 Özellikler
- **Gelişmiş Windows Forms Arayüzü:** Kullanıcı dostu, dinamik boyutlandırılabilen (`AutoSize` & `Multiline` optimizasyonlu) giriş panelleri.
- **Canlı Veri Listeleme (Data Binding):** Veri tabanına eklenen verilerin `SqlDataAdapter` ve `DataTable` mimarisiyle `DataGridView` üzerinde anlık ve dinamik olarak sergilenmesi.
- **SQL Injection Koruması:** Veri güvenliğini sağlamak amacıyla parametreli sorgu (`SqlCommand.Parameters Asıl Değer Atama`) kullanımı.
- **Optimize Bağlantı Yönetimi:** Sistem kaynaklarını ve RAM'i yormamak adına "Just in Time" (Bağlantıyı tam zamanında açıp-kapatma) prensibi.

## 🛠️ Kullanılan Teknolojiler
- **Geliştirme Ortamı:** Visual Studio 2022
- **Programlama Dili:** C# (.NET Framework / .NET Desktop)
- **Veri Tabanı:** Microsoft SQL Server (SSMS)
- **Veri Erişim Teknolojisi:** ADO.NET (`System.Data.SqlClient`)

## 📂 Veri Tabanı Şeması
Projenin çalışması için MS SQL Server üzerinde **OkulDB** isimli bir veri tabanı ve altında aşağıdaki sütunlara sahip **OgrenciNotlari** tablosu yer almaktadır:
- `Ad` (Varchar/Nvarchar)
- `Soyad` (Varchar/Nvarchar)
- `Numara` (Int)
- `Edebiyat` (Tinyint)
- `Matematik` (Tinyint)
- `Fen` (Tinyint)

## 🔧 Kurulum ve Çalıştırma
1. Bu repoyu bilgisayarınıza indirin (Clone).
2. `Form1.cs` içerisindeki `SqlConnection` satırında yer alan `Data Source` adresini kendi yerel SQL Server (`SQLEXPRESS`) adresinize göre güncelleyin.
3. Projeyi Visual Studio üzerinden derleyip `Start` butonuna basarak çalıştırabilirsiniz.

---
*Not: Bu proje, yapay zeka mentörlüğünde; kopyala-yapıştır mimarilerden uzak durularak, her kod satırının mantığı ve veri tabanı çalışma prensipleri sorgulanarak/öğrenilerek geliştirilmiştir.*
