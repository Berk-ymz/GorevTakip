using GorevTakip.Arayuzler;
using GorevTakip.Hatalar;
using GorevTakip.Modeller;

namespace GorevTakip.Servisler;

public class Proje
{
    private string _ad = string.Empty;
    private readonly List<Calisan> _calisanlar = new();
    private readonly List<IsKalemi> _isKalemleri = new();

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new GecersizIslemException("Proje adı boş olamaz.");
            _ad = value.Trim();
        }
    }

    public IReadOnlyList<Calisan> Calisanlar => _calisanlar.AsReadOnly();
    public IReadOnlyList<IsKalemi> IsKalemleri => _isKalemleri.AsReadOnly();

    public Proje(string ad)
    {
        Ad = ad;
    }

    public void CalisanEkle(Calisan calisan)
    {
        if (calisan == null)
            throw new GecersizIslemException("Geçersiz çalışan bilgisi.");
        _calisanlar.Add(calisan);
    }

    public void IsKalemiEkle(IsKalemi isKalemi)
    {
        if (isKalemi == null)
            throw new GecersizIslemException("Geçersiz iş kalemi bilgisi.");
        _isKalemleri.Add(isKalemi);
    }

    public List<IAranabilir> Ara(string metin)
    {
        var sonuclar = new List<IAranabilir>();
        if (string.IsNullOrWhiteSpace(metin)) return sonuclar;

        sonuclar.AddRange(_calisanlar.Where(c => c.Eslesir(metin)));
        sonuclar.AddRange(_isKalemleri.Where(i => i.Eslesir(metin)));
        return sonuclar;
    }

    public void Ata(int isId, int calisanId)
    {
        var isKalemi = _isKalemleri.FirstOrDefault(x => x.Id == isId)
            ?? throw new GecersizIslemException($"#{isId} numaralı iş kalemi bulunamadı.");

        var calisan = _calisanlar.FirstOrDefault(x => x.Id == calisanId)
            ?? throw new GecersizIslemException($"#{calisanId} numaralı çalışan bulunamadı.");

        if (isKalemi.Durum == IsDurumu.Tamamlandi)
            throw new GecersizIslemException("Tamamlanmış bir iş yeniden atanamaz.");

        int aktifIsSayisi = calisan.AtananIsler.Count(x => x.Durum != IsDurumu.Tamamlandi);
        if (aktifIsSayisi >= 5)
            throw new GecersizIslemException($"{calisan.AdSoyad} zaten maksimum sınır olan 5 tamamlanmamış işe sahip.");

        if (isKalemi.AtananCalisan != null)
            isKalemi.AtananCalisan.IsCikar(isKalemi);

        isKalemi.AtananCalisan = calisan;
        isKalemi.Durum = IsDurumu.DevamEdiyor;
        calisan.IsEkle(isKalemi);
    }

    public void Tamamla(int isId)
    {
        var isKalemi = _isKalemleri.FirstOrDefault(x => x.Id == isId)
            ?? throw new GecersizIslemException($"#{isId} numaralı iş kalemi bulunamadı.");

        if (isKalemi.AtananCalisan == null)
            throw new GecersizIslemException("Henüz bir çalışana atanmamış iş tamamlanamaz.");

        if (isKalemi.Durum == IsDurumu.Tamamlandi)
            throw new GecersizIslemException("Bu iş zaten tamamlanmış durumda.");

        isKalemi.Durum = IsDurumu.Tamamlandi;
    }

    public List<IsKalemi> GecikenleriGetir()
    {
        return _isKalemleri.Where(x => x.GeciktiMi()).ToList();
    }
}