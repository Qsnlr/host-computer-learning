using System;
using System.Collections.Generic;
namespace W2Devices;

public class DeviceManager 
{

    private readonly List<IDevice> _devices = new List<IDevice>();

    public void Add(IDevice device)
    {
        _devices.Add(device);
        Console.WriteLine($"[{device.Name}]已加入设备列表。");
    }
    public void ShowAll()
    {
        if(_devices.Count == 0)
        {
            Console.WriteLine("设备列表为空");
            return;
        }
        Console.WriteLine($"=====共{_devices.Count}台设备=====");

        foreach (IDevice device in _devices)
        {
            device.ShowInfo();
        }
    }

    public void ConnectAll()
    {
        if (_devices.Count == 0)
        {
            Console.WriteLine("设备列表为空。");
            return;

        }
        foreach (IDevice device in _devices)
        {
            device.Connect();

        }
    }

    public void DisconnectAll()
    {
        if (_devices.Count == 0)
        {
            Console.WriteLine("设备列表为空");
            return;
        }
        foreach (IDevice device in _devices)
        {
            device.Disconnect();
        }
    }
    public void ReadAll()
    {
        if (_devices.Count == 0)
        {
            Console.WriteLine("设备列表为空。");
            return;
        }
        foreach (IDevice device in _devices)
        {
            if (device is PlcDevice plc)
            {
                plc.ReadInputs();
            }
            else if (device is ModbusDevice modbus)
            {
                modbus.ReadHoldingRegister(40001);
            }
            else
            {
                Console.WriteLine($"[{device.Name}]该类型没有模拟读取功能。");
            }
        }
    }
}
