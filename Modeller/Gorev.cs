using GorevTakip.Hatalar;

namespace GorevTakip.Modeller;

public class Gorev : IsKalemi
{
    private int _oncelik;

    public int Oncelik
    {
        get => _oncelik;
        set
        {
            if (value < 1 || value > 3)
                throw new GecersizIslemException("Öncelik 1 (Düşük), 2 (Orta) veya 3 (Yüksek) olmalıdır.");
            _oncelik = value;
        }
    }

    public Gorev(string baslik, string aciklama, int oncelik, DateTime? olusturmaTarihi = null)
        : base(baslik, aciklama, olusturmaTarihi)
    {
        Oncelik = oncelik;
    }

    public override int TeslimSuresiGun() => Oncelik switch
    {
        3 => 3,
        2 => 7,
        _ => 14
    };

    public override string ToString() => $"{base.ToString()} | Öncelik: {Oncelik}";
}