# 💰 Kasa Takip ve Döviz İşlem Uygulaması #
Bu proje, Windows Forms üzerinde geliştirilen bir kasa takip sistemidir. Kullanıcılar döviz alış/satış işlemleri yapabilir, anlık TCMB kurlarını çekebilir ve tüm hareketleri SQL veritabanında takip edebilir.

## 🚀 Özellikler ##
- TCMB üzerinden anlık döviz kuru çekme (USD & EUR)
- Döviz alış ve satış işlemleri
- TL karşılığı hesaplama ve kalan tutar gösterimi
- SQL Server üzerinde kasa hareketlerini kayıt altına alma
- Anlık kasa bakiyesi güncelleme (TL, USD, EUR)
- DataGridView ile işlem geçmişi görüntüleme

## 🧱 Teknolojiler ##
- C# (.NET Framework) – Windows Forms
- SQL Server – Veritabanı
- XmlDocument – TCMB XML veri çekimi
- ADO.NET – SqlConnection, SqlCommand, SqlDataAdapter

## 🖥️ Kullanım ##

1. Form Açılışında
- TCMB'den döviz kurları çekilir.
- Son kasa durumu etiketlere yazılır.
- İşlem geçmişi tabloya yüklenir.

2. Döviz Seçimi
- btnDolarAl, btnEuroSat gibi butonlara basıldığında:
- txtKur.Text güncellenir
- txtKur.Tag ile para birimi (USD veya EUR) atanır

3. İşlem Hesaplama
- btnislem1: Tutar hesaplama (kur × miktar)
- btnislem2: Maksimum alınabilecek adet ve kalan tutar

4. Alış / Satış
- btnAl: TL azalır, döviz artar
- btnSat: TL artar, döviz azalır
- Her işlem SQL'e kaydedilir ve kasa güncellenir

5. Yenileme
- btnYenile: Kasa bakiyesi ve işlem tablosu güncellenir
  
<img width="1350" height="642" alt="Ekran Görüntüsü (49)" src="https://github.com/user-attachments/assets/25e2072c-7939-4400-97d6-b899a7f5ea01" />

<img width="1350" height="637" alt="Ekran Görüntüsü (50)" src="https://github.com/user-attachments/assets/65a58dac-0807-4595-bcb0-0a80518f1728" />

## 📦 Kod Yapısı ##
- Form1_Load_1: Açılışta veri çekimi ve yükleme
- KasayiGuncelle(): Etiketleri güncelleyen metod
- btnAl_Click, btnSat_Click: SQL'e kayıt ve kasa güncelleme
- btnDolarAl_Click vs: Kur seçimi ve para birimi ayarı

## 📌 Notlar ##
- txtKur.Tag özelliği para birimini belirlemek için kullanılır.
- Karşılaştırma hatalarını önlemek için Tag kullanımı zorunludur.
- Kasa bakiyesi her işlem sonrası otomatik güncellenir.
