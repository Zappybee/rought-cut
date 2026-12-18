using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace RoughCutNotes;

public partial class MainWindow : Window
{
    private bool isReady;

    private static readonly string NoteDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Rough Cut Notes");

    private static readonly string NotePath = Path.Combine(NoteDirectory, "note.txt");

    public MainWindow()
    {
        InitializeComponent();
        LoadNote();
        isReady = true;
    }

    private void LoadNote()
    {
        try
        {
            if (File.Exists(NotePath))
            {
                NoteEditor.Text = File.ReadAllText(NotePath, Encoding.UTF8);
                SaveStatus.Text = "Loaded your last note.";
            }
        }
        catch (IOException)
        {
            SaveStatus.Text = "Couldn't open your saved note.";
        }
        catch (UnauthorizedAccessException)
        {
            SaveStatus.Text = "Couldn't open your saved note.";
        }
    }

    private void NoteEditor_TextChanged(object sender, TextChangedEventArgs e)
    {
        EditorHint.Visibility = string.IsNullOrEmpty(NoteEditor.Text)
            ? Visibility.Visible
            : Visibility.Collapsed;

        if (isReady)
        {
            SaveStatus.Text = "Unsaved changes.";
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var temporaryPath = Path.Combine(NoteDirectory, $".note-{Guid.NewGuid():N}.tmp");

        try
        {
            Directory.CreateDirectory(NoteDirectory);
            File.WriteAllText(temporaryPath, NoteEditor.Text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            File.Move(temporaryPath, NotePath, overwrite: true);
            var savedTime = DateTime.Now.ToString("h:mm tt", System.Globalization.CultureInfo.CurrentCulture);
            SaveStatus.Text = $"Saved at {savedTime}.";
        }
        catch (IOException)
        {
            TryDelete(temporaryPath);
            SaveStatus.Text = "Couldn't save your note. Try again.";
        }
        catch (UnauthorizedAccessException)
        {
            TryDelete(temporaryPath);
            SaveStatus.Text = "Couldn't save your note. Check folder access.";
        }
    }

    private static void TryDelete(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (IOException)
        {
            // Keep the original save error visible if cleanup also fails.
        }
        catch (UnauthorizedAccessException)
        {
            // Keep the original save error visible if cleanup also fails.
        }
    }
}
