// Testler Windows Forms olmadan çalışsın diye, KeyEventRecord'un kullandığı
// birkaç türün KÜÇÜK bir taklidi (test double). Yalnızca test projesinde derlenir;
// uygulama gerçek System.Windows.Forms'u kullanır.
// Keys değerleri gerçek enum ile aynıdır, bu yüzden ToString() de aynı sonucu verir
// (ör. Shift | Control → "Shift, Control").
using System;

namespace System.Windows.Forms
{
    [Flags]
    public enum Keys
    {
        None = 0,
        Back = 8,
        Tab = 9,
        Enter = 13,
        ShiftKey = 16,
        ControlKey = 17,
        Space = 32,
        A = 65,
        E = 69,
        M = 77,
        KeyCode = 0x0000FFFF,
        Shift = 0x00010000,
        Control = 0x00020000,
        Alt = 0x00040000,
        Modifiers = unchecked((int)0xFFFF0000)
    }

    public class KeyEventArgs : EventArgs
    {
        public KeyEventArgs(Keys keyData) { KeyData = keyData; }
        public Keys KeyData { get; private set; }
        public Keys KeyCode { get { return KeyData & Keys.KeyCode; } }
        public Keys Modifiers { get { return KeyData & Keys.Modifiers; } }
    }

    public class KeyPressEventArgs : EventArgs
    {
        public KeyPressEventArgs(char keyChar) { KeyChar = keyChar; }
        public char KeyChar { get; private set; }
    }

    public class Control
    {
        public static Keys ModifierKeys { get { return Keys.None; } }
    }
}
