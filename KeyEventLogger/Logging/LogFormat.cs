using System;
using System.Globalization;

namespace KeyEventLogger.Logging
{
    /// <summary>
    /// Kayıt dosyasında ve dosya adında kullanılan zaman biçimleri.
    /// Her zaman <see cref="CultureInfo.InvariantCulture"/> ile biçimlenir: aksi halde
    /// "HH:mm" içindeki ':' sistemin saat ayırıcısına (fi-FI, da-DK: '.') dönüşür ve
    /// "yyyy" sistemin takvimini kullanır (th-TH: 2569, ar-SA: 1448, fa-IR: 1405).
    /// Böylece aynı kayıt her bilgisayarda aynı satırı üretir.
    /// </summary>
    public static class LogFormat
    {
        public const string TimestampPattern = "yyyy-MM-dd HH:mm:ss.fff";
        public const string HeaderTimePattern = "yyyy-MM-dd HH:mm:ss";
        public const string FileNameTimePattern = "yyyyMMdd-HHmmss";

        /// <summary>Kayıt satırındaki zaman: 2026-11-26 16:19:24.310</summary>
        public static string Timestamp(DateTime time)
        {
            return time.ToString(TimestampPattern, CultureInfo.InvariantCulture);
        }

        /// <summary>Dosya başlığındaki zaman: 2026-11-26 16:19:30</summary>
        public static string HeaderTime(DateTime time)
        {
            return time.ToString(HeaderTimePattern, CultureInfo.InvariantCulture);
        }

        /// <summary>Önerilen dosya adı: key-events-20261126-161930.txt</summary>
        public static string SuggestedFileName(DateTime time)
        {
            return "key-events-" + time.ToString(FileNameTimePattern, CultureInfo.InvariantCulture) + ".txt";
        }
    }
}
