using System.IO.Ports;
using Com2Com.Models;

namespace Com2Com.Services;

public class DataReceivedEventArgs : EventArgs
{
    public byte[] Data { get; }

    public DataReceivedEventArgs(byte[] data)
    {
        Data = data;
    }
}

public class SerialPortManager : IDisposable
{
    private SerialPort? _serialPort;

    public event EventHandler<DataReceivedEventArgs>? DataReceived;
    public event EventHandler? StatusChanged;

    public bool IsConnected => _serialPort?.IsOpen ?? false;

    public void Open(SerialPortConfig config)
    {
        if (_serialPort?.IsOpen == true)
        {
            Close();
        }

        _serialPort = new SerialPort
        {
            PortName = config.PortName,
            BaudRate = config.BaudRate,
            DataBits = config.DataBits,
            Parity = config.Parity,
            StopBits = config.StopBits,
            ReadTimeout = 500,
            WriteTimeout = 500
        };

        _serialPort.DataReceived += OnDataReceived;
        _serialPort.Open();
        StatusChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Close()
    {
        if (_serialPort != null)
        {
            _serialPort.DataReceived -= OnDataReceived;
            if (_serialPort.IsOpen)
            {
                _serialPort.Close();
            }
            _serialPort.Dispose();
            _serialPort = null;
        }
        StatusChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Send(byte[] data)
    {
        if (_serialPort?.IsOpen == true)
        {
            _serialPort.Write(data, 0, data.Length);
        }
    }

    private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        if (_serialPort == null || !_serialPort.IsOpen) return;

        try
        {
            int bytesToRead = _serialPort.BytesToRead;
            if (bytesToRead > 0)
            {
                byte[] buffer = new byte[bytesToRead];
                _serialPort.Read(buffer, 0, bytesToRead);
                DataReceived?.Invoke(this, new DataReceivedEventArgs(buffer));
            }
        }
        catch
        {
            // Port may have been closed during read
        }
    }

    public void Dispose()
    {
        Close();
    }
}
