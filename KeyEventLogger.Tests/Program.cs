using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using KeyEventLogger.Logging;

namespace KeyEventLogger.Tests
{
    /// <summary>
    /// Mini test çalıştırıcı: her test bir metot; hata fırlatırsa FAILED sayılır.
    /// Çıkış kodu: tüm testler geçerse 0, aksi halde 1 (CI için).
    /// </summary>
    internal static class Program
    {
        private static int _passed, _failed;

        // README'deki örnek kayıt zamanı
        private static readonly DateTime Sample = new DateTime(2026, 11, 26, 16, 19, 24, 310);

        // Saat ayırıcısı ':' olmayan veya Gregoryen olmayan takvim kullanan kültürler + Türkçe
        private static readonly string[] Cultures = { "tr-TR", "fi-FI", "da-DK", "th-TH", "ar-SA", "fa-IR" };

        private static int Main()
        {
            // --- Filtre: saniye hassasiyetinde, uçlar dahil
            Run("Bitiş 16:19:24 seçilince 16:19:24.310'daki kayıt gelir", Filter_EndSecond_IsFullyIncluded);
            Run("Bitişte görünmeyen milisaniye (.200) .310'daki kaydı dışlamaz", Filter_HiddenMillisecondsOnEnd_DoNotExclude);
            Run("Başlangıçta görünmeyen milisaniye (.512) .100'deki kaydı dışlamaz", Filter_HiddenMillisecondsOnStart_DoNotExclude);
            Run("Bitişten sonraki saniye (16:19:25.000) gelmez", Filter_NextSecond_IsExcluded);
            Run("Başlangıçtan önceki an (16:19:19.999) gelmez", Filter_PreviousSecond_IsExcluded);
            Run("Başlangıç = bitiş: o saniyenin tamamı gelir", Filter_SameSecond_ReturnsWholeSecond);
            Run("Ters aralık (bitiş < başlangıç) yer değiştirir", Filter_ReversedRange_IsSwapped);
            Run("Filtre sırayı korur ve aralık dışını almaz", Filter_KeepsOrder);
            Run("ESKİ filtre .310'daki kaydı dışlıyordu (hatanın kanıtı)", OldFilter_ExcludesRecordInEndSecond);
            Run("DateTime.MaxValue bitişte taşma hatası vermez", SecondRange_MaxValue_DoesNotOverflow);
            Run("TruncateToSecond milisaniyeyi atar, Kind'ı korur", TruncateToSecond_KeepsKind);

            // --- Kayıt satırı / dosya: sistem dilinden bağımsız biçim
            foreach (string c in Cultures)
            {
                string culture = c;
                Run(culture + ": kayıt satırı 2026-11-26 16:19:24.310 ile başlar", () => LogLine_IsInvariant(culture));
                Run(culture + ": önerilen dosya adı key-events-20261126-161924.txt", () => FileName_IsInvariant(culture));
            }
            Run("ESKİ biçim en az bir kültürde farklı satır üretirdi (hatanın kanıtı)", OldFormat_DependsOnCulture);
            Run("th-TH: kaydedilen dosyanın başlığı ve satırları Gregoryen yıl kullanır", SavedFile_UnderThaiCulture_IsGregorian);
            Run("Dosya UTF-8 (BOM'lu) yazılır, Türkçe karakter korunur", SavedFile_IsUtf8WithBom);

            // --- KeyEventLog davranışı (değişmedi, koruma testleri)
            Run("Kayıt kapalıyken Add hiçbir şey eklemez", Add_WhenStopped_DoesNothing);
            Run("Start sonrası Add kaydı ekler ve RecordAdded tetiklenir", Add_WhenRecording_AddsAndRaises);
            Run("TopKeys yalnızca KeyDown sayar", TopKeys_CountsOnlyKeyDown);
            Run("Clear kayıtları siler ve Cleared tetiklenir", Clear_RemovesAndRaises);
            Run("Değiştiriciler 'Shift+Control' olarak yazılır", ModifiersText_JoinsWithPlus);
            Run("KeyPress boşluk karakteri okunur biçimde yazılır", KeyPress_Space_IsDescribed);

            Console.WriteLine();
            Console.WriteLine(_passed + " passed, " + _failed + " failed");
            return _failed == 0 ? 0 : 1;
        }

        // ================================================================ Filtre

        private static KeyEventRecord Rec(DateTime time, KeyEventKind kind = KeyEventKind.KeyDown, string key = "A")
        {
            return new KeyEventRecord(time, kind, key, Keys.None);
        }

        private static KeyEventLog LogWith(params DateTime[] times)
        {
            var log = new KeyEventLog();
            log.Start();
            foreach (DateTime t in times) log.Add(Rec(t));
            return log;
        }

        private static DateTime At(int second, int ms)
        {
            return new DateTime(2026, 11, 26, 16, 19, second, ms);
        }

        private static void Filter_EndSecond_IsFullyIncluded()
        {
            var log = LogWith(At(24, 310));
            Equal(1, log.Filter(At(20, 0), At(24, 0)).Count);
        }

        private static void Filter_HiddenMillisecondsOnEnd_DoNotExclude()
        {
            var log = LogWith(At(24, 310), At(24, 999));
            Equal(2, log.Filter(At(20, 0), At(24, 200)).Count);
        }

        private static void Filter_HiddenMillisecondsOnStart_DoNotExclude()
        {
            var log = LogWith(At(20, 100));
            Equal(1, log.Filter(At(20, 512), At(30, 0)).Count);
        }

        private static void Filter_NextSecond_IsExcluded()
        {
            var log = LogWith(At(25, 0));
            Equal(0, log.Filter(At(20, 0), At(24, 999)).Count);
        }

        private static void Filter_PreviousSecond_IsExcluded()
        {
            var log = LogWith(At(19, 999));
            Equal(0, log.Filter(At(20, 0), At(30, 0)).Count);
        }

        private static void Filter_SameSecond_ReturnsWholeSecond()
        {
            var log = LogWith(At(23, 999), At(24, 0), At(24, 500), At(24, 999), At(25, 0));
            Equal(3, log.Filter(At(24, 0), At(24, 0)).Count);
        }

        private static void Filter_ReversedRange_IsSwapped()
        {
            var log = LogWith(At(22, 0), At(24, 310));
            Equal(2, log.Filter(At(24, 0), At(22, 0)).Count);
        }

        private static void Filter_KeepsOrder()
        {
            var log = LogWith(At(10, 0), At(21, 1), At(22, 2), At(23, 3), At(40, 0));
            List<KeyEventRecord> result = log.Filter(At(21, 0), At(23, 0));
            Equal(3, result.Count);
            Equal(At(21, 1), result[0].Time);
            Equal(At(23, 3), result[2].Time);
        }

        /// <summary>Değişiklikten önceki Filter gövdesinin birebir kopyası.</summary>
        private static List<KeyEventRecord> OldFilter(IEnumerable<KeyEventRecord> records, DateTime from, DateTime to)
        {
            if (from > to)
            {
                DateTime tmp = from; from = to; to = tmp;
            }
            return records.Where(r => r.Time >= from && r.Time <= to).ToList();
        }

        private static void OldFilter_ExcludesRecordInEndSecond()
        {
            var log = LogWith(At(24, 310));
            Equal(0, OldFilter(log.Records, At(20, 0), At(24, 0)).Count);   // eski: kayıt kayboluyordu
            Equal(1, log.Filter(At(20, 0), At(24, 0)).Count);               // yeni: geliyor
        }

        private static void SecondRange_MaxValue_DoesNotOverflow()
        {
            var range = new SecondRange(DateTime.MinValue, DateTime.MaxValue);
            True(range.Contains(DateTime.MaxValue), "MaxValue aralıkta olmalı");
            True(range.Contains(Sample), "örnek zaman aralıkta olmalı");
        }

        private static void TruncateToSecond_KeepsKind()
        {
            DateTime t = new DateTime(2026, 11, 26, 16, 19, 24, 987, DateTimeKind.Local);
            DateTime r = SecondRange.TruncateToSecond(t);
            Equal(new DateTime(2026, 11, 26, 16, 19, 24), r);
            Equal(DateTimeKind.Local, r.Kind);
        }

        // ================================================================ Biçim

        private static void WithCulture(string name, Action action)
        {
            CultureInfo oldCulture = CultureInfo.CurrentCulture;
            CultureInfo oldUi = CultureInfo.CurrentUICulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo(name);
                CultureInfo.CurrentUICulture = new CultureInfo(name);
                action();
            }
            finally
            {
                CultureInfo.CurrentCulture = oldCulture;
                CultureInfo.CurrentUICulture = oldUi;
            }
        }

        private static void LogLine_IsInvariant(string culture)
        {
            WithCulture(culture, () =>
            {
                string line = new KeyEventRecord(Sample, KeyEventKind.KeyDown, "M", Keys.Shift).ToLogLine();
                Equal("2026-11-26 16:19:24.310  KeyDown   M  [Shift]", line);
            });
        }

        private static void FileName_IsInvariant(string culture)
        {
            WithCulture(culture, () => Equal("key-events-20261126-161924.txt", LogFormat.SuggestedFileName(Sample)));
        }

        private static void OldFormat_DependsOnCulture()
        {
            var different = new List<string>();
            foreach (string c in Cultures)
            {
                WithCulture(c, () =>
                {
                    string old = string.Format("{0:yyyy-MM-dd HH:mm:ss.fff}", Sample);   // eski kod
                    if (old != "2026-11-26 16:19:24.310") different.Add(c + " → " + old);
                });
            }
            True(different.Count > 0, "eski biçim her kültürde aynı çıktı (beklenmiyordu)");
            Console.WriteLine("         eski biçim: " + string.Join(" | ", different));
        }

        private static string TempFile()
        {
            return Path.Combine(Path.GetTempPath(), "kel-test-" + Guid.NewGuid().ToString("N") + ".txt");
        }

        private static void SavedFile_UnderThaiCulture_IsGregorian()
        {
            string path = TempFile();
            try
            {
                WithCulture("th-TH", () =>
                    LogFileWriter.Save(path, new[] { new KeyEventRecord(Sample, KeyEventKind.KeyDown, "E", Keys.None) }));

                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                string header = lines.First(l => l.StartsWith("# Oluşturulma: "));
                string year = header.Substring("# Oluşturulma: ".Length, 4);
                Equal(DateTime.Now.Year.ToString(CultureInfo.InvariantCulture), year);
                True(lines.Contains("2026-11-26 16:19:24.310  KeyDown   E"), "kayıt satırı Gregoryen olmalı");
                True(lines.Contains("# Toplam kayıt: 1"), "toplam satırı olmalı");
            }
            finally
            {
                File.Delete(path);
            }
        }

        private static void SavedFile_IsUtf8WithBom()
        {
            string path = TempFile();
            try
            {
                LogFileWriter.Save(path, new[] { new KeyEventRecord(Sample, KeyEventKind.KeyPress, "'ş'", Keys.None) });
                byte[] bytes = File.ReadAllBytes(path);
                True(bytes.Length > 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF, "UTF-8 BOM olmalı");
                True(File.ReadAllText(path, Encoding.UTF8).Contains("KeyPress  'ş'"), "Türkçe karakter korunmalı");
            }
            finally
            {
                File.Delete(path);
            }
        }

        // ================================================================ KeyEventLog

        private static void Add_WhenStopped_DoesNothing()
        {
            var log = new KeyEventLog();
            True(!log.Add(Rec(Sample)), "Add false dönmeli");
            Equal(0, log.Count);
        }

        private static void Add_WhenRecording_AddsAndRaises()
        {
            var log = new KeyEventLog();
            int raised = 0;
            log.RecordAdded += (s, r) => raised++;
            log.Start();
            True(log.Add(Rec(Sample)), "Add true dönmeli");
            Equal(1, log.Count);
            Equal(1, raised);
        }

        private static void TopKeys_CountsOnlyKeyDown()
        {
            var log = new KeyEventLog();
            log.Start();
            log.Add(Rec(Sample, KeyEventKind.KeyDown, "A"));
            log.Add(Rec(Sample, KeyEventKind.KeyUp, "A"));
            log.Add(Rec(Sample, KeyEventKind.KeyDown, "A"));
            log.Add(Rec(Sample, KeyEventKind.KeyDown, "E"));
            List<KeyStat> top = log.TopKeys(8);
            Equal(2, top.Count);
            Equal("A", top[0].KeyName);
            Equal(2, top[0].Count);
        }

        private static void Clear_RemovesAndRaises()
        {
            var log = LogWith(Sample, Sample);
            int raised = 0;
            log.Cleared += (s, e) => raised++;
            log.Clear();
            Equal(0, log.Count);
            Equal(1, raised);
        }

        private static void ModifiersText_JoinsWithPlus()
        {
            var r = KeyEventRecord.FromKeyEvent(KeyEventKind.KeyDown, new KeyEventArgs(Keys.A | Keys.Shift | Keys.Control));
            Equal("A", r.KeyName);
            Equal("Shift+Control", r.ModifiersText);
        }

        private static void KeyPress_Space_IsDescribed()
        {
            Equal("'␣' (Boşluk)", KeyEventRecord.FromKeyPress(new KeyPressEventArgs(' ')).KeyName);
        }

        // ================================================================ mini çerçeve

        private static void Run(string name, Action test)
        {
            try
            {
                test();
                _passed++;
                Console.WriteLine("  PASS  " + name);
            }
            catch (Exception ex)
            {
                _failed++;
                Console.WriteLine("  FAIL  " + name + "\n         " + ex.Message);
            }
        }

        private static void Equal<T>(T expected, T actual)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                throw new Exception("Beklenen: " + expected + " | Gelen: " + actual);
        }

        private static void True(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }
    }
}
