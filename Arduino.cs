using UnityEngine;
using System.IO.Ports;
using System;

public class Arduino : MonoBehaviour
{
    [SerializeField] private string portName = "COM3";
    [SerializeField] private int baudRate = 115200;

    private SerialPort stream;
    private bool isSerialActive = false;
    private byte[] buffer = new byte[1] { 1 };

    void Start() => OpenSerialPort();

    public void OpenSerialPort()
    {
        try
        {
            if (stream != null)
            {
                if (stream.IsOpen) stream.Close();
                stream.Dispose();
            }

            stream = new SerialPort(portName, baudRate);
            stream.DtrEnable = true;
            stream.RtsEnable = true;
            stream.WriteTimeout = 100;
            stream.ReadTimeout = 10;
            stream.Open();
            isSerialActive = true;
            Debug.Log($"Serial Port {portName} Opened.");
        }
        catch (Exception e)
        {
            Debug.LogError($"ArduinoÚ‘±Ž¸”s: {e.Message}");
            isSerialActive = false;
        }
    }

    public void SendTrigger()
    {
        if (isSerialActive && stream != null && stream.IsOpen)
        {
            try
            {
                stream.Write(buffer, 0, 1);
                stream.BaseStream.Flush();
            }
            catch (Exception)
            {
                isSerialActive = false;
            }
        }
    }

    private void OnDisable() => ClosePort();
    private void OnApplicationQuit() => ClosePort();

    private void ClosePort()
    {
        if (stream != null)
        {
            try
            {
                if (stream.IsOpen) stream.Close();
                stream.Dispose();
                Debug.Log("Serial Port Closed.");
            }
            catch (Exception e) { Debug.LogWarning($"Close Error: {e.Message}"); }
            finally { stream = null; isSerialActive = false; }
        }
    }
}