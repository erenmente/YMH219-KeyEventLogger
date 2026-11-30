using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Kayıt durumunu (başladı/durdu) ve yakalanan klavye olaylarının listesini yönetir.
/// Arayüzden bağımsızdır; form yalnızca bu sınıfın metotlarını çağırır ve olaylarını dinler.
/// </summary>
public class KeyEventRecorder
{
    private readonly List<KeyLogEntry> _entries = new();

    /// <summary>Şu anda kayıt yapılıyor mu?</summary>
    public bool IsRecording { get; private set; }

    /// <summary>Son kaydın başlatıldığı zaman (hiç başlatılmadıysa null).</summary>
    public DateTime? StartedAt { get; private set; }

    /// <summary>Kayıtların dışarıdan değiştirilemeyen (salt okunur) görünümü.</summary>
    public IReadOnlyList<KeyLogEntry> Entries => _entries;

    public int Count => _entries.Count;

    /// <summary>Yeni bir kayıt eklendiğinde tetiklenir.</summary>
    public event EventHandler<KeyLogEntry>? EntryAdded;

    /// <summary>Kayıt başlatıldığında veya durdurulduğunda tetiklenir.</summary>
    public event EventHandler? RecordingStateChanged;

    public void Start()
    {
        if (IsRecording)
        {
            return;
        }

        IsRecording = true;
        StartedAt = DateTime.Now;
        RecordingStateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Stop()
    {
        if (!IsRecording)
        {
            return;
        }

        IsRecording = false;
        RecordingStateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Kayıt açıksa yeni bir olay kaydı oluşturur ve listeye ekler.
    /// Kayıt kapalıysa hiçbir şey yapmaz ve null döner.
    /// </summary>
    public KeyLogEntry? Record(Keys keyCode, Keys modifiers, KeyEventType eventType)
    {
        if (!IsRecording)
        {
            return null;
        }

        var entry = new KeyLogEntry(DateTime.Now, keyCode, modifiers, eventType);
        _entries.Add(entry);
        EntryAdded?.Invoke(this, entry);
        return entry;
    }

    /// <summary>Tüm kayıtları siler (kayıt durumu değişmez).</summary>
    public void Clear()
    {
        _entries.Clear();
    }
}
