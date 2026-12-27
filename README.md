# Görev ve Proje Takip Uygulaması (GorevTakip)

C# (.NET 8) kullanılarak Nesne Yönelimli Programlama (OOP) prensiplerine uygun geliştirilmiş konsol tabanlı görev ve proje yönetim sistemidir.

## Proje Klasör Yapısı

* **`Arayuzler/IAranabilir.cs`**: Metin tabanlı arama davranışını tanımlayan arayüz.
* **`Hatalar/GecersizIslemException.cs`**: İş kuralı ve doğrulama hataları için özel istisna sınıfı.
* **`Modeller/IsDurumu.cs`**: İş kalemlerinin durumlarını (`Yapilacak`, `DevamEdiyor`, `Tamamlandi`) tutan enum.
* **`Modeller/Calisan.cs`**: Çalışan bilgilerini ve atanan iş listesini kapsülleyen model sınıfı.
* **`Modeller/IsKalemi.cs`**: Tüm iş türlerinin ortak özelliklerini ve gecikme kontrolünü barındıran soyut (`abstract`) temel sınıf.
* **`Modeller/Gorev.cs`**, **`HataKaydi.cs`**, **`Arastirma.cs`**: `IsKalemi` sınıfından türetilen ve teslim sürelerini kendi kurallarına göre hesaplayan alt sınıflar.
* **`Servisler/Proje.cs`**: Çalışan/iş yönetimi, arama, atama sınırları ve raporlama kurallarını yürüten servis sınıfı.
* **`Program.cs`**: Kullanıcı etkileşimli konsol menüsü ve örnek başlangıç verileri.

## Kullanılan OOP Kavramları

* **Soyutlama (Abstraction)**: `IsKalemi` soyut sınıfı ve `TeslimSuresiGun()` soyut metodu.
* **Kalıtım (Inheritance)**: `Gorev`, `HataKaydi` ve `Arastirma` sınıflarının `IsKalemi` sınıfından miras alması.
* **Çok Biçimlilik (Polymorphism)**: `TeslimSuresiGun()` ve `ToString()` metotlarının her alt sınıfta farklı iş kurallarına göre `override` edilmesi; `IAranabilir` arayüzü üzerinden hem çalışanlarda hem iş kalemlerinde ortak arama yapılması.
* **Kapsülleme (Encapsulation)**: Alanların `private` tutulması, `property` üzerinden doğrulama yapılması ve koleksiyonların `IReadOnlyList<T>` ile dışarıya salt okunur sunulması.
* **Özel Hata Yönetimi**: Maksimum 5 aktif iş sınırı, tamamlanmış işin yeniden atanamaması ve boş veri girişi gibi durumlarda `GecersizIslemException` fırlatılması.

## Çalıştırma

Proje ana dizininde terminal üzerinden aşağıdaki komutla çalıştırılabilir:

```bash
dotnet run
```