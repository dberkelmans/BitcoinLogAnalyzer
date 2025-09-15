using System.Reflection;

namespace BitcoinLogAnalyzer
{
  public partial class MainForm : Form
  {
    protected BitcoinDebugLog BitcoinDebugLog { get; } = new BitcoinDebugLog();
    public MainForm()
    {
      InitializeComponent();
    }

    private void loadFileToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (openFileDialog1.ShowDialog() == DialogResult.OK)
      {
        string filePath = openFileDialog1.FileName;
        try
        {
          Cursor.Current = Cursors.WaitCursor;
          BitcoinDebugLog.Lines = File.ReadAllLines(filePath);
          textBox1.Lines = BitcoinDebugLog.GetInitialization();
        }
        catch (Exception ex)
        {
          MessageBox.Show($"Error reading file: {ex.Message}");
        }
        finally
        {
          Cursor.Current = Cursors.Default;
        }
      }
    }

    private void saveSyncTimesToolStripMenuItem_Click(object sender, EventArgs e)
    {
      saveFileDialog1.FileName = $"SyncTimes-{DateTime.Now:yyyyMMdd-HHmmss}.csv";
      if (saveFileDialog1.ShowDialog() == DialogResult.OK)
      {
        string filePath = saveFileDialog1.FileName;
        try
        {
          Cursor.Current = Cursors.WaitCursor;
          File.WriteAllLines(filePath, BitcoinDebugLog.GetSyncTimes());
        }
        catch (Exception ex)
        {
          MessageBox.Show($"Error saving file: {ex.Message}");
        }
        finally
        {
          Cursor.Current = Cursors.Default;
        }
      }
    }
  }
}
