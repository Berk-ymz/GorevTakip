using GorevTakip.Arayuzler;
using GorevTakip.Hatalar;

namespace GorevTakip.Modeller;

public abstract class IsKalemi : IAranabilir
{
    private static int _sayac = 1;
    private string _baslik = string.Empty;
    private string _aciklama = string.Empty;

    public int Id { get; }

    public string Baslik
    {
        get => _baslik;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizIslemException("İş başlığı boş olamaz.");
            _baslik = value.Trim();
        }
    }

    public string Aciklama
    {
        get => _aciklama;
        set => _aciklama = value?.Trim() ?? string.Empty;
    }

    public DateTime OlusturmaTarihi { get; }
    public IsDurumu Durum { get; internal set; }
    public Calisan? AtananCalisan { get; internal set; }

    protected IsKalemi(string baslik, string aciklama, DateTime? olusturmaTarihi = null)
    {
        Id = _sayac++;
        Baslik = baslik;
        Aciklama = aciklama;
        OlusturmaTarihi = olusturmaTarihi ?? DateTime.Now;
        Durum = IsDurumu.Yapilacak;
    }

    public abstract int TeslimSuresiGun();

    public DateTime SonTarih => OlusturmaTarihi.AddDays(TeslimSuresiGun());

    public bool GeciktiMi() => Durum != IsDurumu.Tamamlandi && DateTime.Now > SonTarih;

    public bool Eslesir(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin)) return false;
        return Baslik.Contains(metin, StringComparison.OrdinalIgnoreCase) ||
               Aciklama.Contains(metin, StringComparison.OrdinalIgnoreCase);
    }

    public override string ToString()
    {
        string calisanBilgisi = AtananCalisan != null ? AtananCalisan.AdSoyad : "Atanmadı";
        string gecikmeBilgisi = GeciktiMi() ? " [GECİKTİ]" : "";
        return $"[#{Id} - {GetType().Name}] {Baslik} | Durum: {Durum} | Son Tarih: {SonTarih:dd.MM.yyyy} | Atanan: {calisanBilgisi}{gecikmeBilgisi}";
    }
}