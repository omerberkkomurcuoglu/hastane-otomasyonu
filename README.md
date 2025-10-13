# Hastane Otomasyonu Projesi

Bu proje, Angular ile geliştirilmiş bir ön yüz (frontend) ve ASP.NET 8.0 ile geliştirilmiş bir arka yüze (backend) sahip tam kapsamlı bir hastane otomasyon sistemidir.

---

## 🛠️ Teknolojiler ve Versiyonlar

### **Frontend (ClientApp)**
- **Framework**: Angular CLI 15.2.11
- **Dil**: TypeScript
- **Paket Yöneticisi**: npm 10.8.1

### **Backend (ServerApp)**
- **Teknoloji**: ASP.NET Core Web API 8.0
- **Dil**: C#

### **Veritabanı**
- **Sistem**: Microsoft SQL Server
- **Veritabanı Yedeği**: `hospitalDb.bak`

---

## 🚀 Kurulum ve Çalıştırma Adımları

Projeyi yerel makinenizde çalıştırmak için aşağıdaki adımları sırasıyla izleyin.

### **1. Veritabanı Kurulumu**
1.  **SQL Server Management Studio (SSMS)** programını açın.
2.  `hospitalDb.bak` dosyasını kullanarak veritabanını geri yükleyin (Restore Database). Bu işlem `hospitalDb` adında bir veritabanı oluşturacaktır.
3. ER Diyagramı

Aşağıda projenin temel veritabanı ilişkilerini gösteren ER diyagramı yer almaktadır:

![ER Diyagramı](er.png) 


### **2. Backend (ServerApp) Kurulumu**
1.  Projeyi Visual Studio ile açın.
2.  **ServerApp** projesine sağ tıklayın ve **"Manage NuGet Packages"** seçeneğini açın.
3.  **`System.Data.SqlClient`** paketini aratın ve kurun.
4.  **Veritabanı Bağlantısını Yapılandırma:**
    - `ServerApp/Repository/` klasörü içindeki aşağıdaki dosyalara gidin:
      - `DoctorRepository.cs`
      - `PatientRepository.cs`
      - `PersonalRepository.cs`
    - Bu dosyalardaki `connectUrl` değişkenini kendi SQL Server bağlantı dizeniz (connection string) ile güncelleyin.
    - **Örnek Bağlantı Dizesi:**
      ```csharp
      "Data Source=OMER\\MSSQLSERVER01;Initial Catalog=hospitalDb;Integrated Security=True;Encrypt=False;"
      ```
5.  Projenizi Visual Studio üzerinden çalıştırın (Genellikle `F5` tuşu ile).

### **3. Frontend (ClientApp) Kurulumu**
**Önemli Not:** Proje, Angular CLI `15.2.11` sürümü ile geliştirilmiştir. Uyumsuzluk sorunları yaşamamak için bu sürümü kullanmanız önerilir. Ayrıca, Node.js `22.4.0` sürümü Angular'ın bu versiyonu tarafından resmi olarak desteklenmemektedir. Node.js'in [LTS (Uzun Süreli Destek)](https://nodejs.org/tr/about/releases/) sürümlerinden birini (örn: v18) kullanmanız tavsiye edilir.

1.  Yeni bir terminal (Komut İstemi, PowerShell veya VS Code Terminali) açın.
2.  `ClientApp` klasörünün içine girin:
    ```bash
    cd ClientApp
    ```
3.  Gerekli paketleri yükleyin:
    ```bash
    npm install
    ```
4.  Geliştirme sunucusunu başlatın:
    ```bash
    ng serve -o
    ```
    `-o` parametresi, uygulamanın otomatik olarak varsayılan tarayıcınızda (`http://localhost:4200`) açılmasını sağlar.

---

## 📝 Proje Mimarisi ve Mevcut Durum

### **Backend Mimarisi**
-   **Model Klasörü:** Uygulamada kullanılan tüm C# sınıflarını (modelleri) içerir.
-   **Repository Klasörü:** Veritabanı sorgularının (SQL komutları) yönetildiği katmandır.
-   **Service Klasörü:** Sadece soyutlama amacıyla oluşturulmuştur, aktif bir işlevi bulunmamaktadır.
-   **Controller Klasörü:** Frontend'den gelen API isteklerini karşılayan ve yöneten katmandır.

### **Projenin Mevcut Durumu ve Eksiklikler**
-   **Admin Paneli:** Sadece doktor verilerinin silinmesi işlemi aktiftir. Diğer modüller tamamlanmamıştır.
-   **"Şifremi Unuttum" Fonksiyonu:** Bu özellik henüz implemente edilmemiştir ve çalışmamaktadır.
-   **Hasta Ekranı:** Radyoloji testi dahil olmak üzere ilk 5-6 menü seçeneği aktif olarak çalışmaktadır. Diğer menüler henüz tamamlanmamıştır.