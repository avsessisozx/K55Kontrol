using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace K55Kontrol
{
    // Klavye hafızası sayfası: uygulama kapalıyken klavyenin göstereceği aydınlatmayı ayarlar ve klavyeye yazar.
    public partial class AnaPencere
    {
        private static readonly DonanimEfekti[] DonanimEfektleri =
        {
            DonanimEfekti.Sabit, DonanimEfekti.GokkusagiDalgasi, DonanimEfekti.RenkKaymasi, DonanimEfekti.RenkNabzi,
            DonanimEfekti.RenkDalgasi, DonanimEfekti.Vizor, DonanimEfekti.TusaTepki, DonanimEfekti.Suluboya
        };

        private DonanimAydinlatmasi Hafiza => Ayar.Hafiza;

        private void HafizaSayfasiniKur()
        {
            foreach (DonanimEfekti e in DonanimEfektleri)
                HafizaEfektKutusu.Items.Add(new ComboBoxItem { Content = DonanimAydinlatmasi.Ad(e), Tag = e });

            HafizaOtomatikAnahtari.Click += delegate
            {
                Ayar.HafizaOtomatik = HafizaOtomatikAnahtari.IsChecked == true;
                Ana.Degisti();
                HafizaSayfasiniYukle();
            };
            HafizaEfektKutusu.SelectionChanged += delegate
            {
                if (yukleniyor || !(HafizaEfektKutusu.SelectedItem is ComboBoxItem oge)) return;
                Hafiza.Efekt = (DonanimEfekti)oge.Tag;
                HafizaDegisti();
            };

            HafizaSecimiBagla(HafizaRastgele, () => Hafiza.RastgeleRenkler = true);
            HafizaSecimiBagla(HafizaSecili, () => Hafiza.RastgeleRenkler = false);
            HafizaSecimiBagla(HafizaYavas, () => Hafiza.Hiz = DonanimHizi.Yavas);
            HafizaSecimiBagla(HafizaOrta, () => Hafiza.Hiz = DonanimHizi.Orta);
            HafizaSecimiBagla(HafizaHizli, () => Hafiza.Hiz = DonanimHizi.Hizli);
            HafizaSecimiBagla(HafizaSol, () => Hafiza.Yon = DonanimYonu.Sol);
            HafizaSecimiBagla(HafizaSag, () => Hafiza.Yon = DonanimYonu.Sag);
            HafizaSecimiBagla(HafizaYukari, () => Hafiza.Yon = DonanimYonu.Yukari);
            HafizaSecimiBagla(HafizaAsagi, () => Hafiza.Yon = DonanimYonu.Asagi);
            HafizaRenk1Secimi.Checked += delegate { if (!yukleniyor) HafizaSayfasiniYukle(); };
            HafizaRenk2Secimi.Checked += delegate { if (!yukleniyor) HafizaSayfasiniYukle(); };

            HafizaParlaklikCubugu.ValueChanged += delegate
            {
                HafizaParlaklikDegeri.Text = L.Yuzde((int)HafizaParlaklikCubugu.Value);
                if (yukleniyor) return;
                Hafiza.Parlaklik = (int)Math.Round(HafizaParlaklikCubugu.Value);
                Ana.Degisti();
            };
            HafizaRenkSecici.RenkDegisti += c =>
            {
                if (HafizaRenk2Secimi.IsChecked == true && HafizaRenkHedefi.Visibility == Visibility.Visible) Hafiza.Renk2 = c;
                else Hafiza.Renk1 = c;
                Ana.Degisti();
            };

            HafizaProfildenDugmesi.Click += delegate
            {
                DonanimAydinlatmasi d = DonanimAydinlatmasi.ProfildenOlustur(Ana.EtkinProfil);
                if (d == null)
                {
                    HafizaDurumuYaz(L.T("Etkin profil “Klavyenin kendi modu” kullanıyor; doldurulacak bir ayar yok.", "The active profile uses “Keyboard's own mode”; there is nothing to copy."), "IkincilMetin");
                    return;
                }
                Ayar.Hafiza = d;
                Ana.Degisti();
                HafizaSayfasiniYukle();
            };

            HafizaKaydetDugmesi.Click += delegate
            {
                DonanimAydinlatmasi d = Ayar.HafizaOtomatik ? DonanimAydinlatmasi.ProfildenOlustur(Ayar.SeciliProfil) : Hafiza;
                if (d == null)
                {
                    HafizaDurumuYaz(L.T("Seçili profil “Klavyenin kendi modu” kullanıyor; hafıza olduğu gibi bırakıldı.", "The selected profile uses “Keyboard's own mode”; memory was left unchanged."), "IkincilMetin");
                    return;
                }
                HafizaKaydetDugmesi.IsEnabled = false;
                HafizaDurumuYaz(L.T("Klavyeye yazılıyor…", "Writing to keyboard…"), "IkincilMetin");
                Ana.HafizayaYaz(d, true);
            };
            HafizaGosterDugmesi.Click += delegate
            {
                Ana.Motor.DonanimOnizle(TimeSpan.FromSeconds(5));
                HafizaDurumuYaz(L.T("Klavye 5 saniye boyunca hafızadaki aydınlatmayı gösteriyor.", "The keyboard shows its stored lighting for 5 seconds."), "IkincilMetin");
            };

            Ana.HafizaYazildi += hata =>
            {
                HafizaKaydetDugmesi.IsEnabled = true;
                if (hata == null) HafizaDurumuYaz(L.T("✓ Klavyeye kaydedildi (", "✓ Saved to keyboard (") + DateTime.Now.ToString("HH:mm") + ").", "Basari");
                else HafizaDurumuYaz(L.T("Kaydedilemedi: ", "Could not save: ") + hata, "Tehlike");
                if (SayfaHafiza.IsVisible) HafizaOzetiniYaz();
            };
        }

        private void HafizaSecimiBagla(RadioButton r, Action uygula)
        {
            r.Checked += delegate
            {
                if (yukleniyor) return;
                uygula();
                HafizaDegisti();
            };
        }

        private void HafizaDegisti()
        {
            Ana.Degisti();
            HafizaSayfasiniYukle();
        }

        private void HafizaDurumuYaz(string metin, string renk)
        {
            HafizaDurumu.Text = metin;
            HafizaDurumu.Foreground = (Brush)FindResource(renk);
        }

        private void HafizaOzetiniYaz()
        {
            if (Ayar.HafizaOtomatik)
            {
                Profil p = Ayar.SeciliProfil;
                DonanimAydinlatmasi d = DonanimAydinlatmasi.ProfildenOlustur(p);
                HafizaOtomatikOzet.Text = d == null
                    ? L.T("Seçili profil “", "Selected profile “") + p.Ad + L.T("” klavyenin kendi modunu kullanıyor; hafıza değiştirilmez.", "” uses the keyboard's own mode; memory is not changed.")
                    : L.T("Kaydedilecek: “", "Will save: “") + p.Ad + L.T("” profili → ", "” profile → ") + d.Ozet();
            }
            else
            {
                HafizaOtomatikOzet.Text = L.T("Otomatik kayıt kapalı. Kaydedilecek ayar: ", "Auto-save is off. Setting to save: ") + Hafiza.Ozet();
            }
        }

        private void HafizaSayfasiniYukle()
        {
            yukleniyor = true;
            try
            {
                DonanimAydinlatmasi d = Hafiza;
                HafizaOtomatikAnahtari.IsChecked = Ayar.HafizaOtomatik;
                HafizaOzetiniYaz();

                bool elle = !Ayar.HafizaOtomatik;
                HafizaElleKart.Opacity = elle ? 1 : 0.55;
                HafizaElleNotu.Visibility = elle ? Visibility.Collapsed : Visibility.Visible;
                foreach (UIElement e in new UIElement[] { HafizaEfektKutusu, HafizaRenkTuruAlani, HafizaRenkHedefi, HafizaHizAlani,
                                                          HafizaYonAlani, HafizaParlaklikCubugu, HafizaProfildenDugmesi, HafizaRenkAlani })
                    e.IsEnabled = elle;

                HafizaEfektKutusu.SelectedItem = HafizaEfektKutusu.Items.OfType<ComboBoxItem>().First(o => (DonanimEfekti)o.Tag == d.Efekt);

                bool renkSecimli = DonanimAydinlatmasi.RenkSecimliMi(d.Efekt);
                bool tekRenk = d.Efekt == DonanimEfekti.Sabit || d.Efekt == DonanimEfekti.Suluboya;
                bool ikiRenk = renkSecimli && !d.RastgeleRenkler;
                HafizaRenkTuruAlani.Visibility = renkSecimli ? Visibility.Visible : Visibility.Collapsed;
                HafizaRastgele.IsChecked = d.RastgeleRenkler;
                HafizaSecili.IsChecked = !d.RastgeleRenkler;
                HafizaRenkHedefi.Visibility = ikiRenk ? Visibility.Visible : Visibility.Collapsed;
                HafizaRenkAlani.Visibility = tekRenk || ikiRenk ? Visibility.Visible : Visibility.Collapsed;
                bool ikinci = ikiRenk && HafizaRenk2Secimi.IsChecked == true;
                HafizaRenkBasligi.Text = d.Efekt == DonanimEfekti.Suluboya ? L.T("ARKA PLAN RENGİ", "BACKGROUND COLOR") : ikiRenk ? (ikinci ? L.T("2. RENK", "COLOR 2") : L.T("1. RENK", "COLOR 1")) : L.T("RENK", "COLOR");
                HafizaRenkSecici.Renk = ikinci ? d.Renk2 : d.Renk1;

                HafizaHizAlani.Visibility = DonanimAydinlatmasi.HiziVar(d.Efekt) ? Visibility.Visible : Visibility.Collapsed;
                HafizaYavas.IsChecked = d.Hiz == DonanimHizi.Yavas;
                HafizaOrta.IsChecked = d.Hiz == DonanimHizi.Orta;
                HafizaHizli.IsChecked = d.Hiz == DonanimHizi.Hizli;

                HafizaYonAlani.Visibility = DonanimAydinlatmasi.YonuVar(d.Efekt) ? Visibility.Visible : Visibility.Collapsed;
                HafizaSol.IsChecked = d.Yon == DonanimYonu.Sol;
                HafizaSag.IsChecked = d.Yon == DonanimYonu.Sag;
                HafizaYukari.IsChecked = d.Yon == DonanimYonu.Yukari;
                HafizaAsagi.IsChecked = d.Yon == DonanimYonu.Asagi;

                HafizaParlaklikCubugu.Value = d.Parlaklik;
                HafizaParlaklikDegeri.Text = L.Yuzde(d.Parlaklik);
            }
            finally { yukleniyor = false; }
        }
    }
}
