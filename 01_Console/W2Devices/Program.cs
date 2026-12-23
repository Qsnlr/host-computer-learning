using System;

namespace W2Devices;

class Program
{
    static void Main(string[] args)
    {

        PlcDevice plc = new PlcDevice("PLC-01", "192.168.1.10","S7-1200");
        ModbusDevice meter = new ModbusDevice("电表-01", "192.168.1.20",1);
        Device[] devices = { plc, meter }; // PlcDevice 和 ModbusDevice 都是 Device，所以都能放进这个数组


        Console.WriteLine("--- 统一展示设备信息 ---");
       foreach (Device device in devices)
        {
            // 多态：这里不是看 device 变量的声明类型，
            // 而是看它实际指向的是 PlcDevice 还是 ModbusDevice
            device.ShowInfo();
        }
        Console.WriteLine("--- 统一连接并查看状态 ---");
        foreach (Device device in devices)
        {
            device.Connect();
            device.ShowInfo();
        }
        Console.WriteLine("--- 具体设备专属功能 ---");
        plc.ReadInputs();
        meter.ReadHoldingRegister(40001);

        Console.WriteLine("--- 统一断开 ---");
        foreach (Device device in devices)
        {
            device.Disconnect();
   
        }
    }
}