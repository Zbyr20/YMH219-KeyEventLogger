using System;
using System.Collections.Generic;
using System.Linq;

namespace KeyEventLogger.Logging
{
    /// <summary>Bir tuşun kaç kez basıldığını tutan küçük istatistik satırı.</summary>
    public class KeyStat
    {
        public string KeyName { get; private set; }
        public int Count { get; private set; }

        public KeyStat(string keyName, int count)
        {
            KeyName = keyName;
            Count = count;
        }

        public override string ToString()
        {
            return string.Format("{0,-14} {1,5} kez", KeyName, Count);
        }
    }

    /// <summary>
    /// Kayıtları bellekte tutan sınıf. Kayıt durumunu (aktif/pasif) da yönetir:
    /// kayıt kapalıyken Add() çağrılsa bile hiçbir şey eklenmez.
    /// </summary>
    public class KeyEventLog
    {
        private readonly List<KeyEventRecord> _records = new List<KeyEventRecord>();

        public bool IsRecording { get; private set; }
        public DateTime? RecordingStartedAt { get; private set; }

        public int Count { get { return _records.Count; } }
        public IReadOnlyList<KeyEventRecord> Records { get { return _records; } }

        /// <summary>Yeni bir kayıt eklendiğinde tetiklenir.</summary>
        public event EventHandler<KeyEventRecord> RecordAdded;
        /// <summary>Kayıt başlatıldığında/durdurulduğunda tetiklenir.</summary>
        public event EventHandler RecordingStateChanged;
        /// <summary>Kayıtlar temizlendiğinde tetiklenir.</summary>
        public event EventHandler Cleared;

        public void Start()
        {
            if (IsRecording) return;
            IsRecording = true;
            RecordingStartedAt = DateTime.Now;
            OnStateChanged();
        }

        public void Stop()
        {
            if (!IsRecording) return;
            IsRecording = false;
            OnStateChanged();
        }

        /// <summary>Kayıt aktifse kaydı ekler ve true döner.</summary>
        public bool Add(KeyEventRecord record)
        {
            if (record == null) throw new ArgumentNullException("record");
            if (!IsRecording) return false;

            _records.Add(record);
            EventHandler<KeyEventRecord> handler = RecordAdded;
            if (handler != null) handler(this, record);
            return true;
        }

        public void Clear()
        {
            _records.Clear();
            EventHandler handler = Cleared;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        /// <summary>
        /// Verilen zaman aralığındaki kayıtları döner. Aralık saniye hassasiyetindedir
        /// ve iki uç dahildir: bitiş 16:19:24 ise 16:19:24.999'daki kayıt da gelir
        /// (filtre kutuları milisaniye göstermez; bkz. <see cref="SecondRange"/>).
        /// </summary>
        public List<KeyEventRecord> Filter(DateTime from, DateTime to)
        {
            SecondRange range = new SecondRange(from, to);
            return _records.Where(r => range.Contains(r.Time)).ToList();
        }

        /// <summary>
        /// En sık basılan tuşlar. Yalnızca KeyDown olayları sayılır;
        /// aksi halde her tuş KeyDown+KeyUp ile iki kez sayılırdı.
        /// </summary>
        public List<KeyStat> TopKeys(int count)
        {
            return _records
                .Where(r => r.Kind == KeyEventKind.KeyDown)
                .GroupBy(r => r.KeyName)
                .Select(g => new KeyStat(g.Key, g.Count()))
                .OrderByDescending(s => s.Count)
                .ThenBy(s => s.KeyName)
                .Take(count)
                .ToList();
        }

        public int CountOf(KeyEventKind kind)
        {
            return _records.Count(r => r.Kind == kind);
        }

        private void OnStateChanged()
        {
            EventHandler handler = RecordingStateChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }
    }
}
