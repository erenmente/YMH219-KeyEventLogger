using System.Text;
using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Tuş kayıtlarını yerel bir .txt dosyasına yazar.
/// Dosya hatalarını (izin yok, disk dolu vb.) yakalamaz; çağıran taraf (form) kullanıcıya bildirir.
/// </summary>
public class LogFileService
{
    /// <summary>Kaydetme penceresinde önerilecek varsayılan dosya adı.</summary>
    public string CreateDefaultFileName()
    {
        return $"tus_kayitlari_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
    }

    /// <summary>
    /// Kayıtları başlık satırlarıyla birlikte UTF-8 olarak dosyaya yazar.
    /// Aynı isimde dosya varsa üzerine yazılır.
    /// </summary>
    public void Save(string filePath, IReadOnlyCollection<KeyLogEntry> entries)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Dosya yolu boş olamaz.", nameof(filePath));
        }

        using var writer = new StreamWriter(filePath, append: false, Encoding.UTF8);

        writer.WriteLine("# Key Event Logger - Eğitsel Tuş Olayı Kayıtları");
        writer.WriteLine($"# Oluşturulma zamanı : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        writer.WriteLine($"# Kayıt sayısı       : {entries.Count}");
        writer.WriteLine("# Zaman                   | Olay    | Tuş          | Değiştirici");
        writer.WriteLine(new string('-', 70));

        foreach (KeyLogEntry entry in entries)
        {
            writer.WriteLine(entry.ToLogLine());
        }
    }
}
