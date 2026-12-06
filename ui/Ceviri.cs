using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace K55Kontrol
{
    // XAML'de yazili Turkce metinleri, Turkce olmayan Windows'ta Ingilizceye cevirir.
    internal static partial class L
    {
        private static readonly Dictionary<string, string> Sozluk = new Dictionary<string, string>
        {
            { "1. renk", "Color 1" },
            { "2. renk", "Color 2" },
            { "Ayar klasörünü aç", "Open settings folder" },
            { "Ayarlar", "Settings" },
            { "Aydınlatma", "Lighting" },
            { "Aydınlatmasını düzenle", "Edit its lighting" },
            { "Bu profili kullan", "Use this profile" },
            { "Ekle", "Add" },
            { "Etkin profilden doldur", "Fill from active profile" },
            { "Gözat…", "Browse…" },
            { "Hafızadakini klavyede göster (5 sn)", "Show stored lighting on keyboard (5 s)" },
            { "Hızlı", "Fast" },
            { "Işıkları aç", "Lights on" },
            { "Kaydı başlat", "Start recording" },
            { "Klavye hafızası", "Keyboard memory" },
            { "Klavyeye kaydet", "Save to keyboard" },
            { "Kısayollar", "Shortcuts" },
            { "Makrolar (G1–G6)", "Macros (G1–G6)" },
            { "Orta", "Medium" },
            { "Profiller", "Profiles" },
            { "Rastgele", "Random" },
            { "Sağa →", "Right →" },
            { "Seçtiğim renkler", "My colors" },
            { "Sil", "Delete" },
            { "Taban rengi", "Base color" },
            { "Temizle", "Clear" },
            { "Tepki rengi", "Reaction color" },
            { "Varsayılanlara dön", "Reset to defaults" },
            { "Yavaş", "Slow" },
            { "Yenile", "Refresh" },
            { "Zamanlama", "Schedule" },
            { "iCUE'yu kapat", "Close iCUE" },
            { "iCUE'yu şimdi kapat", "Close iCUE now" },
            { "Çoğalt", "Duplicate" },
            { "← Sola", "← Left" },
            { "↑ Yukarı", "↑ Up" },
            { "↓ Aşağı", "↓ Down" },
            { "Atamaların geçerli olduğu yer", "Where the assignments apply" },
            { "Aşağıdaki programlardan biri açıldığında bu profil otomatik olarak etkinleşir; program kapanınca seçili profilinize geri dönülür.", "When one of the programs below opens, this profile turns on automatically; when it closes, your selected profile returns." },
            { "Bekleme sürelerini kaydet", "Record delays" },
            { "Bekleme süresi", "Idle time" },
            { "Belirli saatlerde profil değiştirin, kullanmadığınızda ışıkları kendiliğinden kapatın.", "Change profiles at set times and turn the lights off when you're away." },
            { "Belirtilen saatler arasında seçilen profil devreye girer; süre bitince seçili profilinize dönülür. Profile bağlı bir program açıksa o öncelikli olur.", "Between the given times the chosen profile is used; afterwards your selected profile returns. A profile linked to an open program takes priority." },
            { "Bilgisayar açıldığında sistem tepsisinde sessizce başlar.", "Starts quietly in the system tray when the PC starts." },
            { "Bilgisayar boşta kalınca", "When the PC is idle" },
            { "Bir profil seçin, efektini ve renklerini ayarlayın. Değişiklikler anında klavyeye uygulanır.", "Pick a profile and set its effect and colors. Changes apply to the keyboard instantly." },
            { "BÖLGE", "ZONE" },
            { "Corsair K55 RGB PRO için hafif, Türkçe aydınlatma uygulaması.", "Lightweight lighting app for the Corsair K55 RGB PRO, without iCUE." },
            { "DÜZENLENEN RENK", "COLOR BEING EDITED" },
            { "EFEKT HIZI", "EFFECT SPEED" },
            { "EFEKT", "EFFECT" },
            { "ELLE AYARLA", "SET MANUALLY" },
            { "EYLEM", "ACTION" },
            { "Efektlerin sürmesi için uygulamanın arka planda açık kalması gerekir.", "The app must keep running in the background for effects to continue." },
            { "Eklemek için bir programa tıklayın.", "Click a program to add it." },
            { "Ekran kilitlenince", "When the screen locks" },
            { "Farklı durumlar için ayrı aydınlatma ayarları saklayın. Bir profile program bağlarsanız o program açılınca profil kendiliğinden devreye girer.", "Keep separate lighting for different situations. Link a program to a profile and the profile turns on when that program opens." },
            { "G tuşları yalnızca K55 Kontrol açıkken ve klavye onun kontrolündeyken çalışır. Yönetici olarak çalışan programlara tuş gönderilemez.", "G keys work only while K55 Kontrol is running and controls the keyboard. Keys cannot be sent to programs running as administrator." },
            { "G tuşuna basınca bu metin, imlecin olduğu yere yazılır. Satır sonları Enter olarak gönderilir.", "Pressing the G key types this text at the cursor. Line breaks are sent as Enter." },
            { "GENEL", "GENERAL" },
            { "Gökkuşağı renkleri", "Rainbow colors" },
            { "HAKKINDA", "ABOUT" },
            { "HIZ", "SPEED" },
            { "Hafızada tek bir efekt saklanır; bölge bölge farklı renkler saklanamaz. Hafıza yalnızca kayıt içeriği değiştiğinde yazılır.", "Memory holds a single effect; per-zone colors cannot be stored. Memory is written only when the content changes." },
            { "Henüz program eklenmedi.", "No programs added yet." },
            { "Henüz zamanlama eklenmedi.", "No schedules added yet." },
            { "IŞIKLARI OTOMATİK KAPAT", "TURN LIGHTS OFF AUTOMATICALLY" },
            { "K55 KONTROL EYLEMİ", "K55 KONTROL ACTION" },
            { "KAYDEDİLMİŞ MAKRO", "RECORDED MACRO" },
            { "KAYNAK", "SOURCE" },
            { "KLAVYE", "KEYBOARD" },
            { "Kapalıysa tuşlar arka arkaya, hızlıca gönderilir.", "If off, keys are sent quickly one after another." },
            { "Kapalıysa tüm bölgeler seçtiğiniz renkte yanar.", "If off, all zones use the color you picked." },
            { "Kapatınca sistem tepsisinde çalışmaya devam et", "Keep running in the system tray when closed" },
            { "Kayıt sırasında bastığınız tuşlar, aralarındaki sürelerle birlikte sırayla kaydedilir. İsterseniz kaydı başlatıp başka bir pencerede de tuşlara basabilirsiniz.", "Keys you press while recording are saved in order, with the delays between them. You can start recording and press keys in another window too." },
            { "Klavye aranıyor…", "Looking for keyboard…" },
            { "Klavye ve fare belirli bir süre kullanılmazsa ışıklar söner, bir tuşa basınca geri gelir.", "If keyboard and mouse are unused for a while the lights go off; press a key to bring them back." },
            { "Klavyenin kendi hafızasına bir aydınlatma kaydedin. K55 Kontrol kapalıyken, bilgisayar açılırken ya da klavye başka bir bilgisayara takıldığında bu aydınlatma görünür.", "Save a lighting to the keyboard's own memory. It shows when K55 Kontrol is closed, while the PC boots, or on another computer." },
            { "Klavyenin solundaki G1–G6 tuşlarına eylem atayın. Bir G tuşuna bastığınızda o tuşun kartı burada kısa süre yanar.", "Assign actions to the G1–G6 keys on the left of the keyboard. When you press a G key its card lights up here briefly." },
            { "Klavyeyi aynı anda kontrol ettikleri için renkler çakışabilir.", "Both control the keyboard at the same time, so colors may clash." },
            { "Kırmızı", "Red" },
            { "Kısayola basınca ekranın altında kısa bir bildirim görünür.", "A short notification appears at the bottom of the screen when you use a shortcut." },
            { "Kısayolları etkinleştir", "Enable shortcuts" },
            { "MEDYA TUŞU", "MEDIA KEY" },
            { "Makrolar", "Macros" },
            { "Monitör kapanınca", "When the monitor turns off" },
            { "OTOMATİK GEÇİŞ", "AUTOMATIC SWITCHING" },
            { "Otomatik kayıt açıkken buradaki ayar kullanılmaz. Kendi seçiminizi kaydetmek için yukarıdaki anahtarı kapatın.", "While auto-save is on this setting is not used. Turn off the switch above to save your own choice." },
            { "Oyun sırasında Windows tuşuna yanlışlıkla basmayı önler; Alt+Tab gibi kısayollar çalışmaya devam eder. Uygulama kapanınca kilit kendiliğinden kalkar.", "Prevents accidental Windows key presses while gaming; shortcuts like Alt+Tab still work. The lock is released when the app closes." },
            { "PARLAKLIK", "BRIGHTNESS" },
            { "PROFİL ADI", "PROFILE NAME" },
            { "PROGRAM, DOSYA YA DA WEB ADRESİ", "PROGRAM, FILE OR WEB ADDRESS" },
            { "Pencere kapalıyken bile, hangi programda olursanız olun çalışan tuş kombinasyonları.", "Key combinations that work in any program, even when the window is closed." },
            { "Profili değiştirdiğinizde birkaç saniye sonra ve uygulamadan çıkarken, seçili profilin hafızada saklanabilen en yakın karşılığı yazılır. Müzik, ekran rengi gibi canlı efektler hafızada saklanamaz; yerine benzer bir efekt yazılır.", "A few seconds after you change profile, and when you exit, the closest storable version of the selected profile is written. Live effects like music or screen color cannot be stored; a similar effect is written instead." },
            { "Profillere bağlı programlar açılınca ilgili profile geçilir.", "When a program linked to a profile opens, that profile is used." },
            { "Program adı, örn. cs2.exe", "Program name, e.g. cs2.exe" },
            { "Programa göre otomatik profil geçişi", "Automatic profile switching by program" },
            { "RENK", "COLOR" },
            { "RENKLER", "COLORS" },
            { "Seçili profili otomatik olarak kaydet", "Save the selected profile automatically" },
            { "TUŞ ATAMALARI", "KEY ASSIGNMENTS" },
            { "TUŞ KOMBİNASYONU", "KEY COMBINATION" },
            { "Tıklayıp göndermek istediğiniz tuşlara basın (ör. Ctrl + Shift + Esc). Esc vazgeçer.", "Click, then press the keys to send (e.g. Ctrl + Shift + Esc). Esc cancels." },
            { "Değiştirmek için bir kutuya tıklayıp yeni tuş kombinasyonuna basın. En az bir Ctrl, Alt veya Windows tuşu içermelidir. Esc vazgeçer, Delete kısayolu kaldırır.", "To change, click a box and press the new key combination. It must include Ctrl, Alt or Windows. Esc cancels, Delete removes the shortcut." },
            { "Windows + L ile kilitlediğinizde ışıklar söner, kilidi açınca geri gelir.", "Lights go off when you lock with Windows + L and return when you unlock." },
            { "Windows açılınca başlat", "Start with Windows" },
            { "Windows ekranı kapattığında (güç ayarlarındaki süre dolunca) ışıklar da söner.", "When Windows turns the display off (power settings timeout), the lights go off too." },
            { "Windows tuşunu kilitle", "Lock the Windows key" },
            { "YAZILACAK METİN", "TEXT TO TYPE" },
            { "Yeni profil", "New profile" },
            { "Yeşil", "Green" },
            { "YÖN", "DIRECTION" },
            { "ZAMANLANMIŞ PROFİLLER", "SCHEDULED PROFILES" },
            { "Zamanlama ekle", "Add schedule" },
            { "iCUE açık", "iCUE is running" },
            { "iCUE ve K55 Kontrol aynı anda çalışırsa ikisi de klavyeye yazar ve renkler çakışır. iCUE'yu kalıcı olarak devre dışı bırakmak için Görev Yöneticisi → Başlangıç sekmesini kullanabilirsiniz.", "If iCUE and K55 Kontrol run together, both write to the keyboard and colors clash. To disable iCUE permanently, use Task Manager → Startup." },
            { "Önizlemede bir bölgeye tıklayarak da seçebilirsiniz.", "You can also pick a zone by clicking it in the preview." },
            { "Örnek: C:\\Program Files\\...\\program.exe ya da https://www.youtube.com", "Example: C:\\Program Files\\...\\program.exe or https://www.youtube.com" },
            { "ŞU AN AÇIK PROGRAMLAR", "PROGRAMS OPEN NOW" },
            { "Ekranı kapla", "Maximize" },
            { "Kapat", "Close" },
            { "Simge durumuna küçült", "Minimize" },
        };

        private static string Cevir(string s)
        {
            string en;
            return s != null && Sozluk.TryGetValue(s, out en) ? en : s;
        }

        public static void Cevir(DependencyObject kok)
        {
            if (TR || kok == null) return;
            var w = kok as Window; if (w != null) w.Title = Cevir(w.Title);
            var tb = kok as TextBlock;
            if (tb != null)
            {
                if (tb.Inlines.Count > 0) foreach (var i in new List<Inline>(tb.Inlines)) { var r = i as Run; if (r != null) r.Text = Cevir(r.Text); }
                else tb.Text = Cevir(tb.Text);
            }
            var cc = kok as ContentControl; if (cc != null && cc.Content is string) cc.Content = Cevir((string)cc.Content);
            var hc = kok as HeaderedContentControl; if (hc != null && hc.Header is string) hc.Header = Cevir((string)hc.Header);
            var hi = kok as HeaderedItemsControl; if (hi != null && hi.Header is string) hi.Header = Cevir((string)hi.Header);
            var fe = kok as FrameworkElement; if (fe != null && fe.ToolTip is string) fe.ToolTip = Cevir((string)fe.ToolTip);
            var ic = kok as ItemsControl;
            if (ic != null && ic.ItemsSource == null)
                for (int n = 0; n < ic.Items.Count; n++) if (ic.Items[n] is string) ic.Items[n] = Cevir((string)ic.Items[n]);
            var cocuklar = new List<object>(); foreach (object c in LogicalTreeHelper.GetChildren(kok)) cocuklar.Add(c);
            foreach (object c in cocuklar)
            {
                var d = c as DependencyObject; if (d != null) Cevir(d);
            }
        }
    }
}
