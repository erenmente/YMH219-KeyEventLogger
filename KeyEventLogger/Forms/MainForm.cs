using KeyEventLogger.Models;
using KeyEventLogger.Services;

namespace KeyEventLogger.Forms;

/// <summary>
/// Ana pencere. Klavye olaylarını yakalayıp KeyEventRecorder'a iletir ve sonuçları gösterir.
/// Kayıt mantığı formda değil, Services klasöründeki sınıflardadır.
/// </summary>
public partial class MainForm : Form
{
    private readonly KeyEventRecorder _recorder = new();
    private readonly LogFileService _logFileService = new();

    /// <summary>İstatistik panelinde gösterilecek en sık tuş sayısı.</summary>
    private const int MostUsedKeyCount = 5;

    public MainForm()
    {
        InitializeComponent();

        _recorder.EntryAdded += Recorder_EntryAdded;
        _recorder.RecordingStateChanged += Recorder_RecordingStateChanged;

        // Tab, ok tuşları ve Enter normalde "gezinme tuşu" sayılır ve KeyDown olayına ulaşmaz.
        // Tüm kontrollerin PreviewKeyDown olayını dinleyerek kayıt sırasında bunları da yakalarız.
        AttachPreviewKeyDownHandler(this);

        UpdateRecordingStatus();
        UpdateStatistics();
    }

    #region Klavye olayları

    /// <summary>
    /// KeyPreview = true olduğu için hangi kontrol odakta olursa olsun tuş önce forma gelir.
    /// </summary>
    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (!_recorder.IsRecording)
        {
            return;
        }

        _recorder.Record(e.KeyCode, e.Modifiers, KeyEventType.KeyDown);

        // Kayıt sırasında tuş başka kontrole iletilmesin (ör. Space ile odaktaki buton tıklanmasın).
        e.Handled = true;
        e.SuppressKeyPress = true;
    }

    private void MainForm_KeyUp(object? sender, KeyEventArgs e)
    {
        if (!_recorder.IsRecording)
        {
            return;
        }

        if (chkIncludeKeyUp.Checked)
        {
            _recorder.Record(e.KeyCode, e.Modifiers, KeyEventType.KeyUp);
        }

        e.Handled = true;
    }

    /// <summary>Formdaki tüm kontrollere (iç içe olanlar dahil) PreviewKeyDown olayını bağlar.</summary>
    private void AttachPreviewKeyDownHandler(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            control.PreviewKeyDown += Control_PreviewKeyDown;
            AttachPreviewKeyDownHandler(control); // GroupBox içindeki kontroller için özyineleme
        }
    }

    private void Control_PreviewKeyDown(object? sender, PreviewKeyDownEventArgs e)
    {
        if (_recorder.IsRecording)
        {
            e.IsInputKey = true;
        }
    }

    #endregion

    #region Pencere odak olayları

    /// <summary>
    /// Pencere arka plana geçtiğinde tuşlar artık bu uygulamaya gelmez (global hook yoktur).
    /// Kullanıcıyı bu konuda açıkça uyarırız.
    /// </summary>
    private void MainForm_Deactivate(object? sender, EventArgs e)
    {
        if (!_recorder.IsRecording)
        {
            return;
        }

        pnlStatusLight.BackColor = Color.Orange;
        lblStatus.ForeColor = Color.DarkOrange;
        lblStatus.Text = "⏸ Pencere aktif değil";
        tsslMessage.Text = "Pencere arka planda: tuşlar yakalanmıyor.";
    }

    private void MainForm_Activated(object? sender, EventArgs e)
    {
        UpdateRecordingStatus();
    }

    #endregion

    #region Recorder olayları

    private void Recorder_EntryAdded(object? sender, KeyLogEntry entry)
    {
        lstLog.Items.Add(entry);
        lstLog.TopIndex = lstLog.Items.Count - 1; // listeyi en son kayda kaydır
        tsslEntryCount.Text = $"Kayıt sayısı: {_recorder.Count}";
        UpdateStatistics();
    }

    private void Recorder_RecordingStateChanged(object? sender, EventArgs e)
    {
        UpdateRecordingStatus();
    }

    #endregion

    #region Buton olayları

    private void btnStart_Click(object? sender, EventArgs e)
    {
        _recorder.Start();

        // Odağı listeye taşı; böylece klavyede odakta bir buton kalmaz.
        lstLog.Focus();
    }

    private void btnStop_Click(object? sender, EventArgs e)
    {
        _recorder.Stop();
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        if (_recorder.Count == 0)
        {
            tsslMessage.Text = "Temizlenecek kayıt yok.";
            return;
        }

        DialogResult answer = MessageBox.Show(
            $"{_recorder.Count} kayıt silinecek. Emin misiniz?",
            "Kayıtları Temizle",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (answer != DialogResult.Yes)
        {
            return;
        }

        _recorder.Clear();
        lstLog.Items.Clear();
        tsslEntryCount.Text = "Kayıt sayısı: 0";
        tsslMessage.Text = "Kayıtlar temizlendi.";
        UpdateStatistics();
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (_recorder.Count == 0)
        {
            MessageBox.Show("Kaydedilecek kayıt yok. Önce kayıt başlatıp birkaç tuşa basın.",
                "Kaydet", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Kayıtları .txt dosyasına kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = _logFileService.CreateDefaultFileName()
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _logFileService.Save(dialog.FileName, _recorder.Entries);
            tsslMessage.Text = $"Kaydedildi: {Path.GetFileName(dialog.FileName)}";
            MessageBox.Show($"{_recorder.Count} kayıt dosyaya yazıldı:\n{dialog.FileName}",
                "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (UnauthorizedAccessException)
        {
            ShowSaveError("Bu konuma yazma izniniz yok. Lütfen farklı bir klasör seçin.");
        }
        catch (IOException ex)
        {
            ShowSaveError($"Dosya yazılamadı (dosya başka bir programda açık olabilir).\n\nAyrıntı: {ex.Message}");
        }
    }

    private void ShowSaveError(string message)
    {
        tsslMessage.Text = "Kaydetme başarısız.";
        MessageBox.Show(message, "Kaydetme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    #endregion

    /// <summary>Toplam tuş basımını ve en sık kullanılan tuşları yeniden hesaplayıp gösterir.</summary>
    private void UpdateStatistics()
    {
        lblTotalKeys.Text = $"Toplam tuş basımı: {KeyStatistics.CountKeyPresses(_recorder.Entries)}";

        lstMostUsed.BeginUpdate();
        lstMostUsed.Items.Clear();

        List<KeyUsage> mostUsed = KeyStatistics.GetMostUsedKeys(_recorder.Entries, MostUsedKeyCount);
        for (int i = 0; i < mostUsed.Count; i++)
        {
            lstMostUsed.Items.Add($"{i + 1}. {mostUsed[i].KeyName,-12} {mostUsed[i].Count,4} kez");
        }

        lstMostUsed.EndUpdate();
    }

    /// <summary>Butonları, renkli göstergeyi ve pencere başlığını kayıt durumuna göre günceller.</summary>
    private void UpdateRecordingStatus()
    {
        bool recording = _recorder.IsRecording;

        btnStart.Enabled = !recording;
        btnStop.Enabled = recording;

        pnlStatusLight.BackColor = recording ? Color.Red : Color.Gray;
        lblStatus.ForeColor = recording ? Color.Red : SystemColors.ControlText;
        lblStatus.Text = recording ? "● KAYIT YAPILIYOR" : "Kayıt durduruldu";
        Text = recording ? "Key Event Logger (Eğitsel) - [KAYITTA]" : "Key Event Logger (Eğitsel)";
        tsslMessage.Text = recording
            ? $"Kayıt başladı: {_recorder.StartedAt:HH:mm:ss}"
            : "Kayıt durduruldu.";
    }
}
