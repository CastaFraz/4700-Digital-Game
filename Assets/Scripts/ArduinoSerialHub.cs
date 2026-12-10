using System;
using System.Collections.Concurrent;
using System.IO.Ports;
using System.Threading;
using UnityEngine;

public class ArduinoSerialHub : MonoBehaviour
{
    public enum Device { RFID, Effects }

    [Header("Ports (see Windows Device Manager)")]
    public string rfidPort = "COM3";
    public string effectsPort = "COM4";
    public int baudRate = 115200;

    public event Action<Device, string> LineReceived;

    private sealed class Connection
    {
        public readonly Device device;
        public readonly string portName;
        public readonly ConcurrentQueue<string> incoming = new ConcurrentQueue<string>();
        public SerialPort port;
        public Thread readerThread;
        public volatile bool running;

        public Connection(Device device, string portName)
        {
            this.device = device;
            this.portName = portName;
        }
    }

    private Connection rfid;
    private Connection effects;

    private void Awake()
    {
        rfid = Open(Device.RFID, rfidPort);
        effects = Open(Device.Effects, effectsPort);
    }

    private Connection Open(Device device, string portName)
    {
        var connection = new Connection(device, portName);
        try
        {
            connection.port = new SerialPort(portName, baudRate)
            {
                NewLine = "\n",
                ReadTimeout = 100,
                WriteTimeout = 250,
                DtrEnable = true
            };
            connection.port.Open();
            connection.running = true;
            connection.readerThread = new Thread(() => ReadLoop(connection))
            {
                IsBackground = true,
                Name = "Arduino-" + device
            };
            connection.readerThread.Start();
            Debug.Log($"[Arduino] Opened {device} on {portName}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[Arduino] Cannot open {device} on {portName}: {ex.Message}");
            connection.running = false;
            if (connection.port != null) connection.port.Dispose();
            connection.port = null;
        }
        return connection;
    }

    private static void ReadLoop(Connection connection)
    {
        while (connection.running)
        {
            try
            {
                string message = connection.port.ReadLine().Trim();
                if (message.Length > 0) connection.incoming.Enqueue(message);
            }
            catch (TimeoutException) { }
            catch (Exception ex)
            {
                if (connection.running)
                    connection.incoming.Enqueue("CONNECTION_ERROR," + ex.Message);
                connection.running = false;
                break;
            }
        }
    }

    public void Send(Device device, string command)
    {
        var connection = device == Device.RFID ? rfid : effects;
        if (connection == null || connection.port == null || !connection.port.IsOpen)
        {
            Debug.LogWarning($"[Arduino] {device} disconnected; command not sent: {command}");
            return;
        }

        try
        {
            connection.port.WriteLine(command);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[Arduino] Write failure ({device}): {ex.Message}");
        }
    }

    private void Update()
    {
        Pump(rfid);
        Pump(effects);
    }

    private void Pump(Connection connection)
    {
        if (connection == null) return;
        int processed = 0;
        while (processed++ < 64 && connection.incoming.TryDequeue(out string line))
        {
            Debug.Log($"[{connection.device}] {line}");
            LineReceived?.Invoke(connection.device, line);
        }
    }

    private static void Close(Connection connection)
    {
        if (connection == null) return;
        connection.running = false;
        try { connection.port?.Close(); } catch { }
        if (connection.readerThread != null && connection.readerThread.IsAlive)
            connection.readerThread.Join(300);
        try { connection.port?.Dispose(); } catch { }
    }

    private void OnDestroy()
    {
        Close(rfid);
        Close(effects);
    }
}
