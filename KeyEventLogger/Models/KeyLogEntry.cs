namespace KeyEventLogger.Models;

/// <summary>
/// Tek bir klavye olayının kaydı: hangi tuş, ne zaman, hangi olay türü ve
/// o anda basılı olan değiştirici tuşlar (Shift, Ctrl, Alt).
/// </summary>
public class KeyLogEntry
{
    public DateTime Timestamp { get; }
    public Keys KeyCode { get; }
    public Keys Modifiers { get; }
    public KeyEventType EventType { get; }

    /// <summary>Tuşun ekranda gösterilecek okunabilir adı (ör. "A", "Enter", "Space").</summary>
    public string KeyName { get; }

    public KeyLogEntry(DateTime timestamp, Keys keyCode, Keys modifiers, KeyEventType eventType)
    {
        Timestamp = timestamp;
        KeyCode = keyCode;
        Modifiers = modifiers;
        EventType = eventType;
        KeyName = GetFriendlyKeyName(keyCode);
    }

    /// <summary>Değiştirici tuşların metin hâli; yoksa "-".</summary>
    public string ModifiersText => Modifiers == Keys.None ? "-" : Modifiers.ToString().Replace(", ", "+");

    /// <summary>
    /// Kaydı hem ListBox'ta hem de .txt dosyasında kullanılan tek satırlık biçime çevirir.
    /// Örnek: 2026-11-30 17:05:12.348 | KeyDown | A            | Shift
    /// </summary>
    public string ToLogLine()
    {
        return $"{Timestamp:yyyy-MM-dd HH:mm:ss.fff} | {EventType,-7} | {KeyName,-12} | {ModifiersText}";
    }

    /// <summary>ListBox, öğeleri ToString() ile gösterdiği için kayıt satırını döndürür.</summary>
    public override string ToString() => ToLogLine();

    /// <summary>
    /// Keys enum adlarının bazıları kullanıcı için anlaşılır değildir (ör. "D5", "Return", "Oemcomma").
    /// Bu metot yaygın tuşlar için daha okunabilir isimler üretir.
    /// </summary>
    private static string GetFriendlyKeyName(Keys keyCode)
    {
        // Rakam tuşları: D0..D9 -> "0".."9", NumPad0..NumPad9 -> "Num 0".."Num 9"
        if (keyCode >= Keys.D0 && keyCode <= Keys.D9)
        {
            return ((int)(keyCode - Keys.D0)).ToString();
        }

        if (keyCode >= Keys.NumPad0 && keyCode <= Keys.NumPad9)
        {
            return "Num " + (int)(keyCode - Keys.NumPad0);
        }

        return keyCode switch
        {
            Keys.Enter => "Enter",
            Keys.Back => "Backspace",
            Keys.Capital => "CapsLock",
            Keys.Escape => "Esc",
            Keys.Next => "PageDown",
            Keys.Prior => "PageUp",
            Keys.ShiftKey or Keys.LShiftKey or Keys.RShiftKey => "Shift",
            Keys.ControlKey or Keys.LControlKey or Keys.RControlKey => "Ctrl",
            Keys.Menu or Keys.LMenu or Keys.RMenu => "Alt",
            Keys.LWin or Keys.RWin => "Windows",
            // Noktalama/OEM tuşları klavye düzenine göre (Türkçe Q'da ş, ğ, ü, ö, ç ...) farklı
            // karakter üretir; bu yüzden onlar için Windows'un sanal tuş adı (ör. "Oemcomma") kullanılır.
            _ => keyCode.ToString()
        };
    }
}
