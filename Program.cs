using GorevTakip.Hatalar;
using GorevTakip.Modeller;
using GorevTakip.Servisler;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Proje proje = new Proje("KMÜ Yazılım Geliştirme Projesi");
OrnekVerileriYukle(proje);

while (true)
{
    Console.WriteLine("\n==========================================");
    Console.WriteLine($"   {proje.Ad.ToUpper()}");
    Console.WriteLine("==========================================");
    Console.WriteLine("1. Çalışan Ekle");
    Console.WriteLine("2. İş Kaydı Ekle");
    Console.WriteLine("3. Tümünü Listele");
    Console.WriteLine("4. Ara");
    Console.WriteLine("5. İş Ata");
    Console.WriteLine("6. İşi Tamamla");
    Console.WriteLine("7. Geciken İşler Raporu");
    Console.WriteLine("0. Çıkış");
    Console.Write("Seçiminiz: ");

    string? secim = Console.ReadLine();
    Console.WriteLine();

    if (secim == "0")
    {
        Console.WriteLine("Programdan çıkılıyor...");
        break;
    }

    try
    {
        switch (secim)
        {
            case "1":
                Console.Write("Ad Soyad: ");
                string adSoyad = Console.ReadLine() ?? "";
                Console.Write("Unvan: ");
                string unvan = Console.ReadLine() ?? "";
                var yeniCalisan = new Calisan(adSoyad, unvan);
                proje.CalisanEkle(yeniCalisan);
                Console.WriteLine($"Başarılı: {yeniCalisan} eklendi.");
                break;

            case "2":
                KayitEkleMenusu(proje);
                break;

            case "3":
                TumunuListele(proje);
                break;

            case "4":
                Console.Write("Aranacak kelime (ad, başlık veya açıklama): ");
                string aranan = Console.ReadLine() ?? "";
                var sonuclar = proje.Ara(aranan);
                if (sonuclar.Count == 0)
                    Console.WriteLine("Eşleşen kayıt bulunamadı.");
                else
                    sonuclar.ForEach(s => Console.WriteLine(s));
                break;

            case "5":
                Console.Write("Atanacak İş ID: ");
                int isId = SayiOku();
                Console.Write("Çalışan ID: ");
                int calisanId = SayiOku();
                proje.Ata(isId, calisanId);
                Console.WriteLine("İş başarıyla çalışana atandı.");
                break;

            case "6":
                Console.Write("Tamamlanacak İş ID: ");
                int tamamlananId = SayiOku();
                proje.Tamamla(tamamlananId);
                Console.WriteLine("İş tamamlandı olarak işaretlendi.");
                break;

            case "7":
                GecikenlerRaporu(proje);
                break;

            default:
                Console.WriteLine("Geçersiz seçim! Lütfen menüdeki rakamlardan birini girin.");
                break;
        }
    }
    catch (GecersizIslemException ex)
    {
        Console.WriteLine($"[İŞ KURALI HATASI] {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[HATA] {ex.Message}");
    }
}

static void KayitEkleMenusu(Proje proje)
{
    Console.WriteLine("İş Türü Seçin: 1- Görev | 2- Hata Kaydı | 3- Araştırma");
    Console.Write("Tür: ");
    string? tur = Console.ReadLine();

    Console.Write("Başlık: ");
    string baslik = Console.ReadLine() ?? "";
    Console.Write("Açıklama: ");
    string aciklama = Console.ReadLine() ?? "";

    IsKalemi yeniIs = tur switch
    {
        "1" => new Gorev(baslik, aciklama, OncelikOku()),
        "2" => new HataKaydi(baslik, aciklama, KritikMiOku()),
        "3" => new Arastirma(baslik, aciklama, KonuOku()),
        _ => throw new GecersizIslemException("Geçersiz iş türü seçtiniz.")
    };

    proje.IsKalemiEkle(yeniIs);
    Console.WriteLine($"Başarılı: {yeniIs} oluşturuldu.");
}

static void TumunuListele(Proje proje)
{
    Console.WriteLine("--- ÇALIŞANLAR ---");
    foreach (var c in proje.Calisanlar)
        Console.WriteLine(c);

    Console.WriteLine("\n--- İŞ KALEMLERİ ---");
    List<IsKalemi> liste = proje.IsKalemleri.ToList();
    foreach (var isKalemi in liste)
        Console.WriteLine(isKalemi);
}

static void GecikenlerRaporu(Proje proje)
{
    var gecikenler = proje.GecikenleriGetir();
    Console.WriteLine("--- GECİKEN İŞLER RAPORU ---");
    if (gecikenler.Count == 0)
    {
        Console.WriteLine("Geciken iş bulunmuyor.");
        return;
    }

    foreach (var g in gecikenler)
    {
        string calisan = g.AtananCalisan != null ? g.AtananCalisan.AdSoyad : "Atanmadı";
        Console.WriteLine($"Tür: {g.GetType().Name} | Başlık: {g.Baslik} | Son Tarih: {g.SonTarih:dd.MM.yyyy} | Çalışan: {calisan}");
    }
}

static int SayiOku()
{
    if (!int.TryParse(Console.ReadLine(), out int sayi))
        throw new GecersizIslemException("Lütfen geçerli bir sayı giriniz.");
    return sayi;
}

static int OncelikOku()
{
    Console.Write("Öncelik (1: Düşük, 2: Orta, 3: Yüksek): ");
    return SayiOku();
}

static bool KritikMiOku()
{
    Console.Write("Kritik hata mı? (E/H): ");
    string cevap = (Console.ReadLine() ?? "").Trim().ToUpper();
    if (cevap == "E") return true;
    if (cevap == "H") return false;
    throw new GecersizIslemException("Lütfen sadece E veya H giriniz.");
}

static string KonuOku()
{
    Console.Write("Araştırma Konusu: ");
    return Console.ReadLine() ?? "";
}

static void OrnekVerileriYukle(Proje proje)
{
    var c1 = new Calisan("Ahmet Yılmaz", "Backend Geliştirici");
    var c2 = new Calisan("Zeynep Kaya", "Frontend Geliştirici");
    var c3 = new Calisan("Mehmet Demir", "Test Uzmanı");

    proje.CalisanEkle(c1);
    proje.CalisanEkle(c2);
    proje.CalisanEkle(c3);

    var g1 = new Gorev("Giriş Ekranı Tasarımı", "Kullanıcı giriş arayüzü yapılacak", 2);
    var g2 = new Gorev("Veritabanı Şeması", "Tablo ilişkileri kurulacak", 3, DateTime.Now.AddDays(-6));
    var h1 = new HataKaydi("Ödeme Hatası", "Sepet onayında çökme oluyor", true, DateTime.Now.AddDays(-3));
    var a1 = new Arastirma("Bulut Sunucu Analizi", "Maliyet karşılaştırması", "AWS vs Azure", DateTime.Now.AddDays(-20));

    proje.IsKalemiEkle(g1);
    proje.IsKalemiEkle(g2);
    proje.IsKalemiEkle(h1);
    proje.IsKalemiEkle(a1);

    proje.Ata(g2.Id, c1.Id);
    proje.Ata(h1.Id, c3.Id);
}