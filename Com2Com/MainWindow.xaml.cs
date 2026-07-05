using Com2Com.Models;
using Com2Com.ViewModels;
using System.Windows;
using System.Windows.Input;

namespace Com2Com;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var vm = new MainViewModel();
        vm.ScrollLogToEnd = () =>
        {
            if (LogListView.Items.Count > 0)
                LogListView.ScrollIntoView(LogListView.Items[^1]);
        };
        DataContext = vm;

        LogListView.KeyDown += LogListView_KeyDown;
    }

    private void LogListView_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.C && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
        {
            var selected = LogListView.SelectedItems;
            if (selected.Count == 0) return;

            var sb = new System.Text.StringBuilder();
            foreach (LogEntry entry in selected)
            {
                sb.AppendLine($"{entry.Timestamp:yyyy-MM-dd HH:mm:ss.fff}\t{entry.Direction}\t{entry.DataHex}");
            }

            try
            {
                Clipboard.SetText(sb.ToString());
            }
            catch
            {
                // Clipboard may be busy
            }

            e.Handled = true;
        }
    }
}
