using System;

namespace W2Devices;

class Program
{
    static void Main(string[] args)
    {
        Device plc = new Device();
        plc.Name = "PLC-01";
        plc.Address = "192.168.1.10";

        Device meter = new Device
        {
            Name = "电表-01",
            Address = "192.168.1.20"
        };

        Console.WriteLine("--- 初始状态 ---");
        plc.ShowInfo();
        meter.ShowInfo();

        Console.WriteLine("--- PLC连接和重复连接 ---");
        plc.Connect();
        plc.Connect();
        plc.ShowInfo();

        Console.WriteLine("--- PLC断开和重复断开 ---");
        plc.Disconnect();
        plc.Disconnect();
        plc.ShowInfo();

        Console.WriteLine("--- 电表状态 ---");
        meter.ShowInfo();
        meter.Disconnect();
        meter.ShowInfo();
    }
}