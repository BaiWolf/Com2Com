using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using System.Windows.Threading;
using Com2Com.Models;
using Com2Com.Services;

namespace Com2Com.ViewModels;

public class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;
    private readonly Func<object?, bool>? _canExecute;

    public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
    public void Execute(object? parameter) => _execute(parameter);
}

public class MainViewModel : INotifyPropertyChanged
{
    private readonly SerialPortManager _port1Manager = new();
    private readonly SerialPortManager _port2Manager = new();
    private readonly SerialPortManager _port3Manager = new();

    // Data buffering for merging rapid fragments into one log line
    private readonly List<byte> _port1Buffer = new();
    private readonly List<byte> _port2Buffer = new();
    private readonly List<byte> _port3Buffer = new();
    private readonly DispatcherTimer _port1BufferTimer;
    private readonly DispatcherTimer _port2BufferTimer;
    private readonly DispatcherTimer _port3BufferTimer;
    private string _port1Direction = string.Empty;
    private string _port2Direction = string.Empty;
    private string _port3Direction = string.Empty;

    public Action? ScrollLogToEnd { get; set; }

    public SerialPortConfig Port1Config { get; set; } = new();
    public SerialPortConfig Port2Config { get; set; } = new();
    public SerialPortConfig Port3Config { get; set; } = new();

    public ObservableCollection<string> AvailablePorts { get; } = new();
    public ObservableCollection<int> BaudRates { get; } = new()
    {
        300, 600, 1200, 2400, 4800, 9600, 19200, 38400, 57600, 115200
    };
    public ObservableCollection<int> DataBitsOptions { get; } = new() { 5, 6, 7, 8 };
    public ObservableCollection<string> ParityOptions { get; } = new() { "None", "Odd", "Even", "Mark", "Space" };
    public ObservableCollection<string> StopBitsOptions { get; } = new() { "One", "Two", "OnePointFive" };
    public ObservableCollection<LogEntry> LogEntries { get; } = new();

    private bool _isPort1Connected;
    public bool IsPort1Connected
    {
        get => _isPort1Connected;
        set { _isPort1Connected = value; OnPropertyChanged(); }
    }

    private bool _isPort2Connected;
    public bool IsPort2Connected
    {
        get => _isPort2Connected;
        set { _isPort2Connected = value; OnPropertyChanged(); }
    }

    private bool _isPort3Connected;
    public bool IsPort3Connected
    {
        get => _isPort3Connected;
        set { _isPort3Connected = value; OnPropertyChanged(); }
    }

    private long _bytesSent1;
    public long BytesSent1
    {
        get => _bytesSent1;
        set { _bytesSent1 = value; OnPropertyChanged(); }
    }

    private long _bytesReceived1;
    public long BytesReceived1
    {
        get => _bytesReceived1;
        set { _bytesReceived1 = value; OnPropertyChanged(); }
    }

    private long _bytesSent2;
    public long BytesSent2
    {
        get => _bytesSent2;
        set { _bytesSent2 = value; OnPropertyChanged(); }
    }

    private long _bytesReceived2;
    public long BytesReceived2
    {
        get => _bytesReceived2;
        set { _bytesReceived2 = value; OnPropertyChanged(); }
    }

    private long _bytesSent3;
    public long BytesSent3
    {
        get => _bytesSent3;
        set { _bytesSent3 = value; OnPropertyChanged(); }
    }

    private long _bytesReceived3;
    public long BytesReceived3
    {
        get => _bytesReceived3;
        set { _bytesReceived3 = value; OnPropertyChanged(); }
    }

    public string Port1Parity
    {
        get => Port1Config.Parity.ToString();
        set
        {
            if (Enum.TryParse<Parity>(value, out var p))
                Port1Config.Parity = p;
            OnPropertyChanged();
        }
    }

    public string Port1StopBits
    {
        get => Port1Config.StopBits.ToString();
        set
        {
            if (Enum.TryParse<StopBits>(value, out var s))
                Port1Config.StopBits = s;
            OnPropertyChanged();
        }
    }

    public string Port2Parity
    {
        get => Port2Config.Parity.ToString();
        set
        {
            if (Enum.TryParse<Parity>(value, out var p))
                Port2Config.Parity = p;
            OnPropertyChanged();
        }
    }

    public string Port2StopBits
    {
        get => Port2Config.StopBits.ToString();
        set
        {
            if (Enum.TryParse<StopBits>(value, out var s))
                Port2Config.StopBits = s;
            OnPropertyChanged();
        }
    }

    public string Port3Parity
    {
        get => Port3Config.Parity.ToString();
        set
        {
            if (Enum.TryParse<Parity>(value, out var p))
                Port3Config.Parity = p;
            OnPropertyChanged();
        }
    }

    public string Port3StopBits
    {
        get => Port3Config.StopBits.ToString();
        set
        {
            if (Enum.TryParse<StopBits>(value, out var s))
                Port3Config.StopBits = s;
            OnPropertyChanged();
        }
    }

    public ICommand OpenPort1Command { get; }
    public ICommand ClosePort1Command { get; }
    public ICommand OpenPort2Command { get; }
    public ICommand ClosePort2Command { get; }
    public ICommand OpenPort3Command { get; }
    public ICommand ClosePort3Command { get; }
    public ICommand RefreshPortsCommand { get; }
    public ICommand ClearLogCommand { get; }
    public ICommand SaveLogCommand { get; }

    public MainViewModel()
    {
        _port1BufferTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
        _port1BufferTimer.Tick += (_, _) =>
        {
            _port1BufferTimer.Stop();
            FlushBuffer(_port1Buffer, _port1Direction);
        };

        _port2BufferTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
        _port2BufferTimer.Tick += (_, _) =>
        {
            _port2BufferTimer.Stop();
            FlushBuffer(_port2Buffer, _port2Direction);
        };

        _port3BufferTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
        _port3BufferTimer.Tick += (_, _) =>
        {
            _port3BufferTimer.Stop();
            FlushBuffer(_port3Buffer, _port3Direction);
        };

        OpenPort1Command = new RelayCommand(_ => OpenPort1(), _ => !IsPort1Connected);
        ClosePort1Command = new RelayCommand(_ => ClosePort1(), _ => IsPort1Connected);
        OpenPort2Command = new RelayCommand(_ => OpenPort2(), _ => !IsPort2Connected);
        ClosePort2Command = new RelayCommand(_ => ClosePort2(), _ => IsPort2Connected);
        OpenPort3Command = new RelayCommand(_ => OpenPort3(), _ => !IsPort3Connected);
        ClosePort3Command = new RelayCommand(_ => ClosePort3(), _ => IsPort3Connected);
        RefreshPortsCommand = new RelayCommand(_ => RefreshPorts());
        ClearLogCommand = new RelayCommand(_ => LogEntries.Clear());
        SaveLogCommand = new RelayCommand(_ => SaveLog(), _ => LogEntries.Count > 0);

        _port1Manager.DataReceived += OnPort1DataReceived;
        _port1Manager.StatusChanged += (_, _) => IsPort1Connected = _port1Manager.IsConnected;

        _port2Manager.DataReceived += OnPort2DataReceived;
        _port2Manager.StatusChanged += (_, _) => IsPort2Connected = _port2Manager.IsConnected;

        _port3Manager.DataReceived += OnPort3DataReceived;
        _port3Manager.StatusChanged += (_, _) => IsPort3Connected = _port3Manager.IsConnected;

        RefreshPorts();

        if (AvailablePorts.Count > 0)
            Port1Config.PortName = AvailablePorts[0];
        if (AvailablePorts.Count > 1)
            Port2Config.PortName = AvailablePorts[1];
        if (AvailablePorts.Count > 2)
            Port3Config.PortName = AvailablePorts[2];
    }

    private void RefreshPorts()
    {
        AvailablePorts.Clear();
        foreach (var port in SerialPort.GetPortNames())
        {
            AvailablePorts.Add(port);
        }
    }

    private void SaveLog()
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = Strings.SaveLogFilter,
            DefaultExt = ".txt",
            FileName = $"Com2Com_{DateTime.Now:yyyyMMdd_HHmmss}"
        };

        if (dialog.ShowDialog() != true) return;

        try
        {
            var lines = new List<string> { Strings.LogHeaderLine + "\tASCII 数据" };
            foreach (var entry in LogEntries)
            {
                lines.Add($"{entry.Timestamp:yyyy-MM-dd HH:mm:ss.fff}\t{entry.Direction}\t{entry.DataHex}");
            }
            File.WriteAllLines(dialog.FileName, lines, System.Text.Encoding.UTF8);
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"{Strings.SaveLogError}: {ex.Message}", Strings.ErrorTitle,
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }

    private void OpenPort1()
    {
        try
        {
            _port1Manager.Open(Port1Config);
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"{Strings.OpenPortError}: {ex.Message}", Strings.ErrorTitle,
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }

    private void ClosePort1()
    {
        _port1Manager.Close();
    }

    private void OpenPort2()
    {
        try
        {
            _port2Manager.Open(Port2Config);
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"{Strings.OpenPortError}: {ex.Message}", Strings.ErrorTitle,
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }

    private void ClosePort2()
    {
        _port2Manager.Close();
    }

    private void OpenPort3()
    {
        try
        {
            _port3Manager.Open(Port3Config);
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"{Strings.OpenPortError}: {ex.Message}", Strings.ErrorTitle,
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }

    private void ClosePort3()
    {
        _port3Manager.Close();
    }

    private void OnPort1DataReceived(object? sender, DataReceivedEventArgs e)
    {
        BytesReceived1 += e.Data.Length;

        if (_port2Manager.IsConnected)
        {
            _port2Manager.Send(e.Data);
            BytesSent2 += e.Data.Length;
        }

        if (_port3Manager.IsConnected)
        {
            _port3Manager.Send(e.Data);
            BytesSent3 += e.Data.Length;
        }

        lock (_port1Buffer)
        {
            var targets = new List<string> { Port2Config.PortName };
            if (_port3Manager.IsConnected) targets.Add(Port3Config.PortName);
            _port1Direction = $"{Port1Config.PortName}→{string.Join(",", targets)}";
            _port1Buffer.AddRange(e.Data);
            _port1BufferTimer.Stop();
            _port1BufferTimer.Start();
        }
    }

    private void OnPort2DataReceived(object? sender, DataReceivedEventArgs e)
    {
        BytesReceived2 += e.Data.Length;

        if (_port1Manager.IsConnected)
        {
            _port1Manager.Send(e.Data);
            BytesSent1 += e.Data.Length;
        }

        lock (_port2Buffer)
        {
            _port2Direction = $"{Port2Config.PortName}→{Port1Config.PortName}";
            _port2Buffer.AddRange(e.Data);
            _port2BufferTimer.Stop();
            _port2BufferTimer.Start();
        }
    }

    private void OnPort3DataReceived(object? sender, DataReceivedEventArgs e)
    {
        BytesReceived3 += e.Data.Length;

        if (_port1Manager.IsConnected)
        {
            _port1Manager.Send(e.Data);
            BytesSent1 += e.Data.Length;
        }

        lock (_port3Buffer)
        {
            _port3Direction = $"{Port3Config.PortName}→{Port1Config.PortName}";
            _port3Buffer.AddRange(e.Data);
            _port3BufferTimer.Stop();
            _port3BufferTimer.Start();
        }
    }

    private void FlushBuffer(List<byte> buffer, string direction)
    {
        byte[] data;
        lock (buffer)
        {
            if (buffer.Count == 0) return;
            data = buffer.ToArray();
            buffer.Clear();
        }

        var entry = new LogEntry
        {
            Timestamp = DateTime.Now,
            Direction = direction,
            DataHex = BitConverter.ToString(data).Replace("-", " "),
            DataAscii = System.Text.Encoding.ASCII.GetString(data)
        };

        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            if (LogEntries.Count > 1000)
            {
                LogEntries.RemoveAt(0);
            }
            LogEntries.Add(entry);
        });

        System.Windows.Application.Current.Dispatcher.BeginInvoke(
            ScrollLogToEnd, DispatcherPriority.Background);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
