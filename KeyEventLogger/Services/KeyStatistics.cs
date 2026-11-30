using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Bir tuşun kaç kez basıldığını tutan küçük veri sınıfı.
/// </summary>
public record KeyUsage(string KeyName, int Count);

/// <summary>
/// Kayıtlar üzerinden basit istatistikler hesaplar.
/// Yalnızca KeyDown olayları "tuş basımı" olarak sayılır; KeyUp aynı basımın bırakılmasıdır.
/// </summary>
public static class KeyStatistics
{
    public static int CountKeyPresses(IEnumerable<KeyLogEntry> entries)
    {
        return entries.Count(e => e.EventType == KeyEventType.KeyDown);
    }

    /// <summary>En çok basılan <paramref name="count"/> tuşu, çoktan aza sıralı döndürür.</summary>
    public static List<KeyUsage> GetMostUsedKeys(IEnumerable<KeyLogEntry> entries, int count)
    {
        return entries
            .Where(e => e.EventType == KeyEventType.KeyDown)
            .GroupBy(e => e.KeyName)
            .Select(group => new KeyUsage(group.Key, group.Count()))
            .OrderByDescending(usage => usage.Count)
            .ThenBy(usage => usage.KeyName)
            .Take(count)
            .ToList();
    }
}
