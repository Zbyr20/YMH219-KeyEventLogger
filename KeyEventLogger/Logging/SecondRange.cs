using System;

namespace KeyEventLogger.Logging
{
    /// <summary>
    /// Saniye hassasiyetinde, iki ucu dahil zaman aralığı.
    ///
    /// Neden gerekli? Filtredeki DateTimePicker'lar "dd.MM.yyyy HH:mm:ss" gösterir,
    /// ama Value içinde ekranda görünmeyen milisaniye bulunabilir (ör. Load'da
    /// DateTime.Now ile atanan değer). Kayıtlar ise milisaniyeli tutulur. Doğrudan
    /// "r.Time &lt;= to" karşılaştırması yapılırsa bitiş olarak 16:19:24 seçildiğinde
    /// 16:19:24.310'daki kayıt dışarıda kalabilir; kullanıcı ise o saniyenin
    /// tamamını aralıkta sanır. Bu sınıf iki ucu saniyeye yuvarlar ve bitiş
    /// saniyesini sonuna kadar (dahil) kabul eder.
    /// </summary>
    public struct SecondRange
    {
        private readonly DateTime _start;        // dahil
        private readonly DateTime _endExclusive; // hariç (bitiş saniyesinin bir sonraki saniyesi)
        private readonly bool _endIsMax;

        public SecondRange(DateTime from, DateTime to)
        {
            if (from > to)
            {
                DateTime tmp = from; from = to; to = tmp;
            }

            _start = TruncateToSecond(from);
            DateTime endSecond = TruncateToSecond(to);
            _endIsMax = endSecond.Ticks > DateTime.MaxValue.Ticks - TimeSpan.TicksPerSecond;
            _endExclusive = _endIsMax ? DateTime.MaxValue : endSecond.AddSeconds(1);
        }

        /// <summary>Aralığın başlangıcı (saniyeye yuvarlanmış).</summary>
        public DateTime Start { get { return _start; } }

        public bool Contains(DateTime time)
        {
            if (time < _start) return false;
            return _endIsMax ? time <= _endExclusive : time < _endExclusive;
        }

        /// <summary>Milisaniye ve daha küçük kısmı atar (16:19:24.987 → 16:19:24.000).</summary>
        public static DateTime TruncateToSecond(DateTime time)
        {
            return new DateTime(time.Ticks - time.Ticks % TimeSpan.TicksPerSecond, time.Kind);
        }
    }
}
