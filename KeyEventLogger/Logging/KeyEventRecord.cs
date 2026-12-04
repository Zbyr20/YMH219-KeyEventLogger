using System;
using System.Windows.Forms;

namespace KeyEventLogger.Logging
{
    public enum KeyEventKind
    {
        KeyDown,
        KeyUp,
        KeyPress
    }

    /// <summary>
    /// Tek bir klavye olayının kaydı. Değişmez (immutable) bir nesnedir:
    /// oluşturulduktan sonra alanları değiştirilemez.
    /// </summary>
    public class KeyEventRecord
    {
        public DateTime Time { get; private set; }
        public KeyEventKind Kind { get; private set; }
        public string KeyName { get; private set; }
        public Keys Modifiers { get; private set; }

        public KeyEventRecord(DateTime time, KeyEventKind kind, string keyName, Keys modifiers)
        {
            if (string.IsNullOrEmpty(keyName))
                throw new ArgumentException("Tuş adı boş olamaz.", "keyName");

            Time = time;
            Kind = kind;
            KeyName = keyName;
            Modifiers = modifiers;
        }

        /// <summary>KeyDown / KeyUp olayından kayıt oluşturur.</summary>
        public static KeyEventRecord FromKeyEvent(KeyEventKind kind, KeyEventArgs e)
        {
            return new KeyEventRecord(DateTime.Now, kind, e.KeyCode.ToString(), e.Modifiers);
        }

        /// <summary>KeyPress olayından kayıt oluşturur (basılan karakter).</summary>
        public static KeyEventRecord FromKeyPress(KeyPressEventArgs e)
        {
            return new KeyEventRecord(DateTime.Now, KeyEventKind.KeyPress, DescribeChar(e.KeyChar), Control.ModifierKeys);
        }

        private static string DescribeChar(char c)
        {
            switch (c)
            {
                case ' ': return "'␣' (Boşluk)";
                case '\r': return "'↵' (Enter)";
                case '\b': return "'⌫' (Backspace)";
                case '\t': return "'⇥' (Tab)";
                case (char)27: return "(Esc)";
            }
            if (char.IsControl(c)) return "(Kontrol #" + (int)c + ")";
            return "'" + c + "'";
        }

        public string ModifiersText
        {
            get { return Modifiers == Keys.None ? "" : Modifiers.ToString().Replace(", ", "+"); }
        }

        /// <summary>Listede ve dosyada kullanılan ortak satır biçimi.</summary>
        public string ToLogLine()
        {
            string mods = ModifiersText.Length > 0 ? "  [" + ModifiersText + "]" : "";
            // Zaman her sistemde aynı biçimde yazılsın diye LogFormat kullanılır
            // (sistem diline göre ':' → '.' veya 2026 → 2569 olmasın).
            return string.Format("{0}  {1,-8}  {2}{3}",
                LogFormat.Timestamp(Time), Kind, KeyName, mods);
        }

        public override string ToString()
        {
            return ToLogLine();
        }
    }
}
